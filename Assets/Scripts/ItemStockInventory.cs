using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemStockInventory
{
    public TownNode originTown;
    public List<ItemStock> AllItemsAvailable;

    public ItemStockInventory(ItemStockInventory stock){
        AllItemsAvailable = new List<ItemStock>();
        originTown = stock.originTown;
        foreach(ItemStock item in stock.AllItemsAvailable){
            ItemStock newStock = new ItemStock(item);
            AllItemsAvailable.Add(newStock);
        }
    }
    public void DailyChange(){
        foreach(ItemStock stock in AllItemsAvailable){
            stock.DailyChange();
        }
    }
    public List<ItemStock> ItemsForShop(bool availableOnes){
        List<ItemStock> goodItems = new List<ItemStock>();
        foreach(ItemStock item in AllItemsAvailable){
            if(item.available == availableOnes){
                goodItems.Add(item);
            }
        }
        return goodItems;
    }
    
}
