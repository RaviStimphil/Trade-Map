using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlotShopDisplay : MonoBehaviour
{
    public Image itemImage;
    public TMP_Text priceText;
    public Item assignedItem;

    public void UpdatePriceText(int price){
        priceText.text = price.ToString() + "G";
    }

    public void ChooseItem(){
        SharedEvents.SelectedItemSend(assignedItem);
        SharedEvents.SelectedAmountSend(1);
        Debug.Log("Choose Item");
    }


}
