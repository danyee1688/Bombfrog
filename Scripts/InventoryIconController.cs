using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryIconController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Image icon;

    private Item parentItem;
    private int inventorySlotIndex = -1;

    public Item ParentItem
    {
        get
        {
            return parentItem;
        }
        set
        {
            parentItem = value;
        }
    }

    public int InventorySlotIndex
    {
        get
        {
            return inventorySlotIndex;
        }
    }

    public void Instantiate(Item item, int slotIndex)
    {
        ParentItem = item;
        inventorySlotIndex = slotIndex;
        icon.sprite = item.GetSprite();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIHelper.Instance.InstantiateInfoText(transform.position + new Vector3(0.325f, -0.3f, 0), parentItem.itemName, parentItem.description);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIHelper.Instance.ClearInfoPanels();
    }
}
