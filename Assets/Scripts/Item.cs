using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item : ScriptableObject
{
    public string itemName;
    [TextArea]
    public string description;
    public int originalPrice;
    public int weight;
    public bool isSupply;
    public ItemCategory itemType;
    public Sprite itemImage;

    public string CategoryString(){
        string message = "";
        switch(itemType){
            case ItemCategory.Metal:
                message = "Metal";
                break;
            case ItemCategory.Lumber:
                message = "Lumber";
                break;
            case ItemCategory.Garment:
                message = "Garment";
                break;
            case ItemCategory.War:
                message = "War";
                break;
            case ItemCategory.Food:
                message = "Food";
                break;
            default:
                message = "";
                break;
        }
        return message;
    }
}
