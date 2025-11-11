using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GemController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private Destructable destructable;
    [SerializeField]
    private SizeTransition sizeTransition;

    private bool hovered = false;
    private Item parentItem;
    public string gemType;

    public bool Hovered
    {
        get
        {
            return hovered;
        }
        set
        {
            hovered = value;

            if (hovered)
            {
                sizeTransition.StartTransition(SizeTransition.TransitionDirection.startToEnd);

                UIHelper.Instance.SetPickupText(true);
            }
            else
            {
                sizeTransition.StartTransition(SizeTransition.TransitionDirection.endToStart);

                UIHelper.Instance.SetPickupText(false);
            }
        }
    }

    private void Start()
    {
        StartCoroutine(CheckForHover());
        StartCoroutine(CheckForPickup());
    }

    public void Instantiate(Item item, string gemType)
    {
        this.gemType = gemType;
        parentItem = item;
        SetDestructable();

        spriteRenderer.sprite = item.GetSprite();
    }

    private void SetDestructable()
    {
        switch (gemType)
        {
            case "Ruby":
                destructable.hardness = 1;
                break;
            case "Topaz":
                destructable.hardness = 3;
                break;
            case "Sapphire":
                destructable.hardness = 2;
                break;
        }

        destructable.destructableType = DestructableType.Gem;
    }

    private IEnumerator CheckForHover()
    {
        yield return new WaitForSeconds(0.01f);

        Hover();

        StartCoroutine(CheckForHover());
    }

    private IEnumerator CheckForPickup()
    {
        yield return new WaitForSeconds(0.01f);

        Pickup();

        StartCoroutine(CheckForPickup());
    }

    private void Hover()
    {
        Vector3 playerPos = GameManager.Instance.GetPlayerPosition();

        if (Vector3.Distance(transform.position, playerPos) <= 0.15f)
        {
            if (!Hovered)
            {
                Hovered = true;
            }  
        }
        else
        {
            if (Hovered)
            {
                Hovered = false;
            }
        }
    }

    private void Pickup()
    {
        if (Input.GetKeyDown(KeyCode.E) && Hovered)
        {
            AudioManager.Instance.Play(1);

            InventoryController.Instance.AddItem(parentItem);

            UIHelper.Instance.SetPickupText(false);

            Destroy(gameObject);
        }
    }
}


