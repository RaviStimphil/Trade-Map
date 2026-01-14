using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemNumPair
{
    public Item thing;
    public int amount;

    public ItemNumPair(Item thing, int amount){
        this.thing = thing;
        this.amount = amount;
    }

    public bool SameItem(Item item){
        if(item == thing){
            return true;
        }else{
            return false;
        }
    }
    public void AddItemStack(ItemNumPair item){
        amount += item.amount; 
    }
    public int TotalPrice(int price){
        return price * amount;
    }
    public int TotalWeight(){
        return thing.weight * amount;
    }
}
