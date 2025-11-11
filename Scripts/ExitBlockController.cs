using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitBlockController : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        UIHelper.Instance.SetLeaveMinesPanel(true);
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        UIHelper.Instance.SetLeaveMinesPanel(false);
    }
}
