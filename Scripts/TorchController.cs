using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TorchController : MonoBehaviour
{
    [SerializeField]
    private SizeTransition sizeTransition;

    private bool hovered = false;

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

            InventoryController.Instance.AddItem(ItemDB.itemList[5]);

            UIHelper.Instance.SetPickupText(false);

            Destroy(gameObject);
        }
    }
}
