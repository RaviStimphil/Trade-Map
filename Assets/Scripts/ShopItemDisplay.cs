using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemDisplay : MonoBehaviour
{
    public GameObject itemPage;
    public GameObject itemButton;
    public InventoryPackage inventory;
    public bool sellMode;
    public PricingPackage itemPrices;
    public ItemStockInventory shopStock;

    public TMP_Text chosenName;
    public TMP_Text chosenDescription;
    public TMP_Text chosenCategory;
    public TMP_Text chosenAmount;
    public TMP_Text chosenWeight;

    void OnEnable(){
        //SharedEvents.selectedAmount += AdjustAmount;
        //SharedEvents.selectedItem += AdjustItem;
        SharedEvents.itemStockingDisplay += UpdateInventory;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.sendItemStock += UpdateStock;
        SharedEvents.sendCategoryPrices += UpdatePrices;
        SharedEvents.sendItemBuying += UpdateSelectedText;
    }
    void OnDisable(){
        //SharedEvents.selectedAmount -= AdjustAmount;
        //SharedEvents.selectedItem -= AdjustItem;
        SharedEvents.itemStockingDisplay -= UpdateInventory;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.sendItemStock -= UpdateStock;
        SharedEvents.sendCategoryPrices -= UpdatePrices;
        SharedEvents.sendItemBuying -= UpdateSelectedText;
    }

    public void UpdateStock(ItemStockInventory stock){
        Debug.Log("Filled up Stock");
        shopStock = stock;
        if(!sellMode){
            ItemsDisplay();
        }
        
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
        ItemsDisplay();
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
        ItemsDisplay();
    }
    public void UpdateInventory(InventoryPackage pack){
        inventory = pack;
        if(sellMode){
            ItemsDisplay();
        }
    }
    public void UpdateSelectedText(ItemNumPair item){
        if(item.thing != null){
            chosenName.text = item.thing.itemName + ":";
            chosenDescription.text = item.thing.description;
            chosenCategory.text = "Category: " + item.thing.CategoryString();
            chosenAmount.text = "Quantity: " + item.amount.ToString();
            chosenWeight.text = "Weight: " + item.TotalWeight();
            int itemWeight = item.TotalWeight();
            WeightWarning(itemWeight);
        }
        
    }
    public void WeightWarning(int weight){
        if(weight + inventory.TotalWeight() > inventory.capacity){
            SharedEvents.WarnPlayer("Overloaded! Won't be able to travel!");
        }
    }
    public void ItemsDisplay(){
        foreach (Transform child in itemPage.transform)
        {
            Destroy(child.gameObject);
        }
        if(sellMode){
            if(inventory != null){
                foreach(ItemNumPair itemPair in inventory.items){
                    GameObject selectButton = Instantiate(itemButton, itemPage.transform);
                    selectButton.GetComponent<ItemSlotShopDisplay>().assignedItem = itemPair.thing;
                    selectButton.GetComponent<ItemSlotShopDisplay>().UpdatePriceText(itemPrices.SellPrice(itemPair.thing));
                }
                Debug.Log("Sell Buttons done");
            }
            
        }else{
            if(shopStock != null){
                foreach(ItemStock itemPair in shopStock.ItemsForShop(true)){
                    GameObject selectButton = Instantiate(itemButton, itemPage.transform);
                    selectButton.GetComponent<ItemSlotShopDisplay>().assignedItem = itemPair.item;
                    selectButton.GetComponent<ItemSlotShopDisplay>().UpdatePriceText(itemPrices.RealPrice(itemPair.item));
                }
                Debug.Log("Buy Buttons done");
            }
            
        }
    }
}
