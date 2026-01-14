using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryPackage
{
    public List<ItemNumPair> items;
    public int gold;
    public int weight;
    public int supplies;

    public int capacity;
    public int consumption;

    public List<CartUpgrade> upgrades;

    public int AmountOfCertainItem(Item thing){
        foreach(ItemNumPair item in items){
            if(item.thing == thing){
                //Debug.Log("Items name: " + item.thing.itemName + " vs. " + thing.itemName);
                return item.amount;
            }
        }
        return 0;
    }

    public int TotalWeight(){
        int mass = 0;
        foreach(ItemNumPair item in items){
            mass += item.TotalWeight();
        }
        return mass;
    }
}
