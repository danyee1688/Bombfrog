using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotController : MonoBehaviour
{
    [SerializeField]
    private Image image;

    private Color32 defaultColor = new Color32(150, 150, 150, 200);
    private Color32 selectedColor = new Color32(255, 255, 255, 200);
    public int slotIndex = -1;
    private bool selected = false;
    private bool slotEmpty = true;
    private int stackSize = 0;

    public bool Selected
    {
        get
        {
            return selected;
        }
        set
        {
            selected = value;

            if (selected)
            {
                image.color = selectedColor;
            }
            else
            {
                image.color = defaultColor;
            }
        }
    }

    public bool SlotEmpty
    {
        get
        {
            return slotEmpty;
        }
        set
        {
            slotEmpty = value;
        }
    }

    public int StackSize
    {
        get
        {
            return stackSize;
        }
        set
        {
            if (value > 0)
            {
                stackSize = value;

                InventoryController.Instance.SetStackText(slotIndex, value);
            }
            else
            {
                stackSize = 0;

                InventoryController.Instance.SetStackText(slotIndex, 0);
                InventoryController.Instance.RemoveItemAt(slotIndex);
            }
        }
    }
}
