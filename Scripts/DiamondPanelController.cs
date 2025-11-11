using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiamondPanelController : MonoBehaviour
{
    [Header("Image")]
    [SerializeField]
    private Image image;

    [Header("Text")]
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField]
    private TextMeshProUGUI shapeText;
    [SerializeField]
    private TextMeshProUGUI caratText;
    [SerializeField]
    private TextMeshProUGUI colorText;
    [SerializeField]
    private TextMeshProUGUI clarityText;
    [SerializeField]
    private TextMeshProUGUI certText;
    [SerializeField]
    private TextMeshProUGUI dateAcquiredText;

    private Diamond parentDiamond;

    public void Instantiate(Diamond diamond)
    {
        parentDiamond = diamond;
        titleText.text = diamond.diamondShape + " diamond";
        shapeText.text = "Shape: "  + diamond.diamondShape;
        caratText.text = "Carat: " + diamond.caratWeight;
        colorText.text = "Color: " + diamond.color;
        clarityText.text = "Clarity: " + diamond.clarity;
        dateAcquiredText.text = diamond.dateAcquired;
        certText.text = "IGI#" + diamond.certNumber.ToString();
        image.sprite = diamond.GetSprite();
    }
}
