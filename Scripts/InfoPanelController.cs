using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InfoPanelController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField]
    private TextMeshProUGUI bodyText;

    public void Instantiate(string title, string body)
    {
        titleText.text = title;
        bodyText.text = body;
    }
}
