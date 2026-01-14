using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemTownDisplay : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text categoryText;
    public TMP_Text statusText;
    public TMP_Text priceText;

    public void AssignText(ItemStock item, int price){
        nameText.text = item.item.itemName;
        categoryText.text = item.item.CategoryString();
        statusText.text = StockFeedback(item.available, item.switching);
        priceText.text = "$" + price.ToString();

    }
    public string StockFeedback(bool first, bool second){
        if(first && second){
            return "Running Low on Stock";
        }else if(first && !second){
            return "In Stock";
        }else if(second){
            return "Returning in Stock";
        }else{
            return "Out of Stock";
        }
    }
}
