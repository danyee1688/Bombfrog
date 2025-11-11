using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private ItemType itemType;
    private Item parentItem;
    private float moveSpeed = 1.25f;
    private float rotationSpeed = 0.01f;

    private void Start()
    {
        rotationSpeed = Random.Range(-0.025f, 0.025f);
    }

    private void FixedUpdate()
    {
        MoveToPlayer();
    }

    public void Instantiate(Item item)
    {
        parentItem = item;
        this.itemType = item.itemType;

        if (itemType.Equals(ItemType.Explosive))
        {
            spriteRenderer.sprite = SpriteDB.Instance.explosivePickup;
        }
        else
        {
            switch (parentItem.itemID)
            {
                case 2:
                    spriteRenderer.sprite = SpriteDB.Instance.sapphirePickup;
                    break;
                case 3:
                    spriteRenderer.sprite = SpriteDB.Instance.rubyPickup;
                    break;
                case 4:
                    spriteRenderer.sprite = SpriteDB.Instance.topazPickup;
                    break;
                case 6:
                    spriteRenderer.sprite = SpriteDB.Instance.diamondPickup;
                    break;
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (parentItem.itemID.Equals(6))
        {
            StatManager.Instance.diamondsCollected++;
        }
        else if (parentItem.itemID.Equals(2))
        {
            StatManager.Instance.sapphireCollected++;
        }
        else if (parentItem.itemID.Equals(3))
        {
            StatManager.Instance.rubyCollected++;
        }
        else if (parentItem.itemID.Equals(4))
        {
            StatManager.Instance.topazCollected++;
        }

        if (itemType.Equals(ItemType.Gem))
        {
            AudioManager.Instance.Play(1);
        }
        else
        {
            AudioManager.Instance.Play(2);
        }

        InventoryController.Instance.AddItem(parentItem);

        UIHelper.Instance.InstantiateInfoText("Obtained 1x " + parentItem.itemName + "!");

        Destroy(gameObject);
    }

    void MoveToPlayer()
    {
        Vector3 playerPos = GameManager.Instance.GetPlayerPosition();

        if (Vector3.Distance(transform.position, playerPos) < 0.5f)
        {
            Vector2 lookDir = (Vector3)GameManager.Instance.GetPlayerPosition() - transform.position;
            float lookAngle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, lookAngle);

            transform.position = Vector3.MoveTowards(transform.position, playerPos, Time.deltaTime * moveSpeed);
        }
        else
        {
            transform.rotation *= Quaternion.Euler(0, 0, rotationSpeed);
        }
    }
}
