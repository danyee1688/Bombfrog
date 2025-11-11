using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ExplosiveController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private Destructable destructable;
    [SerializeField]
    private GameObject explosion;
    [SerializeField]
    private ColorTransition colorTransition;

    private Item parentItem;
    private Vector2 gridPosition;
    private float timer;
    private string explosiveType;
    private bool exploding = false;
    private float damage;
    private bool indicatorStarted = false;

    public Vector2 GridPosition
    {
        get
        {
            return gridPosition;
        }
        set
        {
            gridPosition = value;
        }
    }

    public void Instantiate(Item item, Vector2 gridPosition, float timer, string type)
    {
        parentItem = item;
        GridPosition = gridPosition;
        this.timer = timer;
        this.explosiveType = type;

        Sprite sprite = item.GetSprite();

        if (sprite != null )
        {
            spriteRenderer.sprite = sprite;
        }

        DetermineDamage();

        destructable.SetDestructable(0, DestructableType.Explosive);

        StartCoroutine(StartExplode());
    }

    private void DetermineDamage()
    {
        switch (parentItem.itemName)
        {
            case "Bomb":
                damage = 5;
                break;
            case "Dynamite":
                damage = 3;
                break;
            default:
                break;
        }
    }

    public IEnumerator StartExplode()
    {
        for (float i = 0; i < timer; i += Time.deltaTime)
        {
            if (timer - i <= 1 && !indicatorStarted)
            {
                indicatorStarted = true;

                StartCoroutine(StartExplodeIndicator(10));
            }

            if (timer - i <= 0.2f)
            {
                transform.localScale -= new Vector3(0.02f, 0.02f);
            }

            yield return null;
        }

        StartCoroutine(Explode());

        yield return new WaitUntil(() => exploding);
        
        Destroy(gameObject);
    }

    public IEnumerator Explode()
    {
        exploding = true;

        // Variables modified for whole explosion
        float maxDamageDoneInChain = damage;
        bool dropsEnabled = true;
        float lootingChance = 0;
        bool runicAllowed = false;

        List<GameObject> blacklist = new List<GameObject>()
        {
            gameObject
        };

        List<Vector2> destroyCoordinates = new List<Vector2>();
        List<Vector2> coordinatesAdded = new List<Vector2>();

        WorldManager.Instance.GridArray[(int)gridPosition.x, (int)gridPosition.y] = null;

        coordinatesAdded = ReturnExplosionCoordinates(destroyCoordinates);
        destroyCoordinates.AddRange(coordinatesAdded);

        // Recalculate for added radius

        List<ExplosiveController> explosiveControllers = new List<ExplosiveController>();
        List<GameObject> explosivesInChain = new List<GameObject>();

        explosiveControllers.Clear();
        explosiveControllers = DetectExplosives(coordinatesAdded, ref blacklist, ref maxDamageDoneInChain);

        while (explosiveControllers.Count > 0)
        {
            Debug.Log("Explosives in radius: " + explosiveControllers.Count);

            foreach (ExplosiveController explosiveController in explosiveControllers)
            {
                explosivesInChain.Add(explosiveController.gameObject);
                blacklist.Add(explosiveController.gameObject);
                coordinatesAdded = explosiveController.ReturnExplosionCoordinates(destroyCoordinates);
                destroyCoordinates.AddRange(coordinatesAdded);
            }

            explosiveControllers.Clear();
            explosiveControllers = DetectExplosives(coordinatesAdded, ref blacklist, ref maxDamageDoneInChain);
        }

        // Calculate gem changes
        List<GemController> gemControllers = DetectGems(destroyCoordinates);

        if (gemControllers.Count > 0)
        {
            CalculateGemChanges(gemControllers, ref maxDamageDoneInChain, ref lootingChance, ref runicAllowed, ref dropsEnabled);
        }

        Debug.Log("--FINAL EXPLOSION PROPERTIES--");
        Debug.Log("Damage Done: " + maxDamageDoneInChain);
        Debug.Log("Drops Enabled: " + dropsEnabled);
        Debug.Log("Looting Chance: " + lootingChance);
        Debug.Log("Runic Allowed: " + runicAllowed);

        // Explode at desired locations
        foreach (Vector2 destroyCoor in destroyCoordinates)
        {
            Instantiate(explosion, WorldManager.Instance.ConvertGridToWorldPos(destroyCoor), Quaternion.identity);

            WorldManager.Instance.DestroyAt(destroyCoor, dropsEnabled, maxDamageDoneInChain, runicAllowed, lootingChance);
        }

        foreach (GameObject explosiveTemp in explosivesInChain)
        {
            if (explosiveTemp != null)
            {
                Destroy(explosiveTemp);
            }
        }
        
        // Player take damage if in explosion
        if (destroyCoordinates.Contains(GameManager.Instance.GetPlayerGridPosition()))
        {
            GameManager.Instance.PlayerTakeDamage((int)maxDamageDoneInChain * 5);
        }

        int basePitch = 1;
        float variance = Random.Range(-0.1f, 0.1f);

        AudioManager.Instance.Play(0, basePitch + variance);

        yield return null;

        exploding = false;
    }

    private List<ExplosiveController> DetectExplosives(List<Vector2> destroyCoordinates, ref List<GameObject> blacklist, ref float maxDamage)
    {
        List<ExplosiveController> listTemp = new List<ExplosiveController>();

        foreach (Vector2 coor in destroyCoordinates)
        {
            if (WorldManager.Instance.GridArray[(int)coor.x, (int)coor.y] != null)
            {
                ExplosiveController controller = WorldManager.Instance.GridArray[(int)coor.x, (int)coor.y].GetComponent<ExplosiveController>();

                if (controller != null)
                {
                    Debug.Log("Detected another explosive: " + controller.explosiveType);

                    Vector2 gridPosition = controller.gridPosition;

                    WorldManager.Instance.GridArray[(int)gridPosition.x, (int)gridPosition.y] = null;

                    listTemp.Add(controller);
                    blacklist.Add(controller.gameObject);
                    controller.StopAllCoroutines();

                    if (controller.damage > maxDamage)
                    {
                        maxDamage = controller.damage;
                    }
                }
            }
        }

        return listTemp;
    }

    public List<Vector2> ReturnExplosionCoordinates(List<Vector2> currentDestroyCoordinates)
    {
        List<Vector2> destroyCoordinates = new List<Vector2>();
        int addedRadius = 0;

        switch (explosiveType)
        {
            case "Bomb":
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 1, 1, 100, true, damage, 0, currentDestroyCoordinates));

                break;
            case "Dynamite":
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 0, 3, 100, true, damage, 0, currentDestroyCoordinates));
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 3, 0, 100, true, damage, 0, currentDestroyCoordinates));

                break;
            default:
                break;
        }

        List<GemController> gemControllers = DetectGems(destroyCoordinates);

        if (gemControllers.Count > 0)
        {
            CalculateGemAddedRadius(gemControllers, ref addedRadius);
        }

        switch (explosiveType)
        {
            case "Bomb":
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 1, 1, 100, true, damage, addedRadius, destroyCoordinates));

                break;
            case "Dynamite":
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 0, 3, 100, true, damage, addedRadius, destroyCoordinates));
                destroyCoordinates.AddRange(WorldManager.Instance.ReturnDestroyCoordinatesInRadius(gridPosition, 3, 0, 100, true, damage, addedRadius, destroyCoordinates));

                break;
            default:
                break;
        }

        return destroyCoordinates;
    }

    public List<GemController> DetectGems(List<Vector2> destroyCoordinates)
    {
        List<GemController> gemControllers = new List<GemController>();

        foreach (Vector2 destroyCoor in destroyCoordinates)
        { 
            GameObject gameObjectTemp = WorldManager.Instance.GridArray[(int)destroyCoor.x, (int)destroyCoor.y];

            if (gameObjectTemp != null)
            {
                Destructable destructable = gameObjectTemp.GetComponent<Destructable>();

                if (destructable != null)
                {
                    if (destructable.destructableType.Equals(DestructableType.Gem))
                    {
                        gemControllers.Add(gameObjectTemp.GetComponent<GemController>());
                    }
                }
            }
        }

        return gemControllers;
    }

    private IEnumerator StartExplodeIndicator(float setSpeed)
    {
        colorTransition.SetTransitionSpeed(setSpeed);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.startToEnd);

        yield return new WaitUntil(() => colorTransition.transitionDone);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.endToStart);

        yield return new WaitUntil(() => colorTransition.transitionDone);

        StartCoroutine(StartExplodeIndicator(setSpeed * 1.5f));
    }

    private void CalculateGemChanges(List<GemController> gemControllers, ref float damage, ref float lootingChance, ref bool runicAllowed, ref bool dropEnabled)
    {
        int topazCount = 0;
        int sapphireCount = 0;
        int rubyCount = 0;

        foreach (GemController gemController in gemControllers)
        {
            switch (gemController.gemType)
            {
                case "Topaz":
                    topazCount++;

                    break;
                case "Sapphire":
                    sapphireCount++;

                    break;
                case "Ruby":
                    rubyCount++;

                    break;
                default:
                    break;
            }
        }

        Debug.Log("topaz: " + topazCount);
        Debug.Log("sapphire: " + sapphireCount);
        Debug.Log("ruby: " + rubyCount);

        if (topazCount == 1 && rubyCount == 1 && sapphireCount == 1)
        {
            damage += 1;
            lootingChance += 100;
            runicAllowed = true;
        }
        else
        {
            if (topazCount == 1 && sapphireCount == 1)
            {
                lootingChance += 10;
            }
            else if (rubyCount == 2 && sapphireCount == 1)
            {
                damage += 2;
            }
            else if (sapphireCount == 2 && rubyCount == 1)
            {
                runicAllowed = true;
                damage -= 1;
            }
            else
            {
                if (rubyCount == 1)
                {
                    damage += 1;
                }
                else if (rubyCount == 3)
                {
                    GameManager.Instance.PlayerTakeDamage(10);
                }
                if (rubyCount >= 4)
                {
                    damage += 4;
                }

                if (topazCount >= 3)
                {
                    dropEnabled = false;
                }
                else if (topazCount == 2)
                {
                    lootingChance += 80;
                }

                if (sapphireCount == 1)
                {
                    runicAllowed = true;
                }
            }
        }
        
    }

    private void CalculateGemAddedRadius(List<GemController> gemControllers, ref int addedRadius)
    {
        int topazCount = 0;
        int sapphireCount = 0;
        int rubyCount = 0;

        foreach (GemController gemController in gemControllers)
        {
            switch (gemController.gemType)
            {
                case "Topaz":
                    topazCount++;

                    break;
                case "Sapphire":
                    sapphireCount++;

                    break;
                case "Ruby":
                    rubyCount++;

                    break;
                default:
                    break;
            }
        }

        Debug.Log("topaz: " + topazCount);
        Debug.Log("sapphire: " + sapphireCount);
        Debug.Log("ruby: " + rubyCount);

        if (rubyCount == 2 && sapphireCount == 2)
        {
            addedRadius += 2;
        }
        else if (rubyCount == 2)
        {
            addedRadius = 1;
        }
    
    }
}


