using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlotDisplay : MonoBehaviour
{
    public GameObject itemImage;
    public TMP_Text quantityText; 

    public void UpdateQuantityText(int amount){
        quantityText.text = amount.ToString();
    }
    public void UpdateItemImage(Sprite pic){
        gameObject.GetComponent<Image>().sprite = pic;
    }
}
