using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;

    [Header("Prefabs")]
    [SerializeField]
    private GameObject inventoryIconGO;

    [Header("Panels")]
    [SerializeField]
    private Transform inventoryLayoutPanel;

    [Header("Inventory Slots")]
    [SerializeField]
    private List<InventorySlotController> inventorySlotControllers;
    [SerializeField]
    private List<TextMeshProUGUI> inventorySlotText;

    private Dictionary<int, InventoryIconController> iconControllers = new Dictionary<int, InventoryIconController>();
    private List<Item> items = new List<Item>();

    private int indexSelected = 0;

    public int IndexSelected
    {
        get
        {
            return indexSelected;
        }
        set
        {
            if (value >= 0 && value <= 8)
            {
                indexSelected = value;

                SelectIndex(indexSelected);
            }
        }
    }

    public List<Item> Items
    {
        get
        {
            return items;
        }
        set
        {
            items = value;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        inventorySlotControllers[0].Selected = true;

        StartCoroutine(CheckForInputs());
    }

    public void SelectIndex(int index)
    {
        foreach (InventorySlotController controller in inventorySlotControllers)
        {
            controller.Selected = false;
        }

        inventorySlotControllers[index].Selected = true;
    }

    public IEnumerator CheckForInputs()
    {
        yield return new WaitForSeconds(0.01f);

        SelectItem();
        OnScroll();

        StartCoroutine(CheckForInputs());
    }

    public void SelectItem()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            OnSelectItem1();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            OnSelectItem2();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            OnSelectItem3();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            OnSelectItem4();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            OnSelectItem5();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            OnSelectItem6();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            OnSelectItem7();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            OnSelectItem8();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            OnSelectItem9();
        }
    }

    public void OnSelectItem1()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 0;
    }

    public void OnSelectItem2()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 1;
    }

    public void OnSelectItem3()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 2;
    }

    public void OnSelectItem4()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 3;
    }

    public void OnSelectItem5()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 4;
    }

    public void OnSelectItem6()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 5;
    }

    public void OnSelectItem7()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 6;
    }

    public void OnSelectItem8()
    {
        AudioManager.Instance.Play(3);

        indexSelected = 7;
    }

    public void OnSelectItem9()
    {
        AudioManager.Instance.Play(3);

        IndexSelected = 8;
    }

    public void OnScroll()
    {
        float scrollValue = Input.GetAxis("Mouse ScrollWheel");

        if (scrollValue < 0)
        {
            IndexSelected++;
        }
        else if (scrollValue > 0)
        {
            IndexSelected--;
        }
    }

    public void AddItem(Item item)
    {
        UIHelper.Instance.SetPickupText(false);

        // If diamond, add to collection
        if (item.itemID.Equals(6))
        {
            DiamondStorageManager.Instance.AddDiamond();
        }
        else
        {
            if (HasItem(item.itemID))
            {
                inventorySlotControllers[ReturnInventoryIcon(item.itemID).InventorySlotIndex].StackSize++;
            }
            else
            {
                int emptySlot = FindEmptySlot();

                if (emptySlot != -1)
                {
                    Items.Add(item);

                    GameObject inventoryIcon = Instantiate(inventoryIconGO, inventoryLayoutPanel);
                    inventoryIcon.transform.position = inventorySlotControllers[emptySlot].transform.position;
                    inventorySlotControllers[emptySlot].SlotEmpty = false;

                    InventoryIconController inventoryIconController = inventoryIcon.GetComponent<InventoryIconController>();
                    inventoryIconController.Instantiate(item, emptySlot);

                    iconControllers.Add(emptySlot, inventoryIconController);

                    inventorySlotControllers[emptySlot].StackSize = 1;
                }
            }
        }
    }

    public void RemoveItem(Item item)
    {
        InventoryIconController iconController = ReturnInventoryIcon(item.itemID);

        int slot = iconController.InventorySlotIndex;

        inventorySlotControllers[slot].SlotEmpty = true;
        iconControllers.Remove(slot);

        Items.Remove(item);

        Destroy(iconController.gameObject);
    }

    public void RemoveItemAt(int slot)
    {
        InventoryIconController iconController = iconControllers[slot];

        inventorySlotControllers[slot].SlotEmpty = true;
        iconControllers.Remove(slot);

        Item itemTemp = iconController.ParentItem;

        Items.Remove(itemTemp);

        Destroy(iconController.gameObject);
    }

    public bool HasItem(int itemID)
    {
        foreach (Item item in Items)
        {
            if (itemID == item.itemID)
            {
                return true;
            }
        }

        return false;
    }

    public Item ReturnItem(int itemID)
    {
        foreach (Item item in Items)
        {
            if (itemID == item.itemID)
            {
                return item;
            }
        }

        return null;
    }

    public InventoryIconController ReturnInventoryIcon(int itemID)
    {
        foreach (InventoryIconController inventoryIconController in iconControllers.Values)
        {
            if (inventoryIconController.ParentItem.itemID == itemID)
            {
                return inventoryIconController;
            }
        }

        return null;
    }

    public void TryUseItem(int slotIndex, Vector2 position)
    {
        bool success = false;

        Vector2 gridPos = FindNearestGridPos(position);

        if (!inventorySlotControllers[slotIndex].SlotEmpty && !UIHelper.Instance.PanelActive)
        {
            if (WorldManager.Instance.GridArray[(int)gridPos.x, (int)gridPos.y] == null)
            {
                success = true;
            }
        }

        if (success)
        {
            UseItem(iconControllers[slotIndex].ParentItem, position);
        }
    }

    private void UseItem(Item item, Vector2 position)
    {
        if (item.itemType.Equals(ItemType.Gem))
        {
            AudioManager.Instance.Play(7);
        }
        else
        {
            AudioManager.Instance.Play(6);
        }

        if (!GameManager.Instance.debugEnabled)
        {
            inventorySlotControllers[ReturnInventoryIcon(item.itemID).InventorySlotIndex].StackSize--;
        }

        ItemHelper.Instance.UseItem(item, position);
    }

    private int FindEmptySlot()
    {
        for (int i = 0; i < inventorySlotControllers.Count; i++)
        {
            if (inventorySlotControllers[i].SlotEmpty)
            {
                return i;
            }
        }

        return -1;
    }

    public void SetStackText(int slot, int value)
    {
        if (value <= 0)
        {
            inventorySlotText[slot].gameObject.SetActive(false);
        }
        else
        {
            inventorySlotText[slot].gameObject.SetActive(true);
            inventorySlotText[slot].text = value.ToString();
        }
    }

    private Vector2 FindNearestGridPos(Vector2 worldPos)
    {
        return new Vector2(Mathf.RoundToInt(worldPos.x / 0.32f + 20), Mathf.RoundToInt(worldPos.y / 0.32f + 15));
    }
}
