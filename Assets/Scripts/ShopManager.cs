using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public ItemNumPair itemsBuy;
    public InventoryPackage inventory;
    public bool sellMode;
    public PricingPackage itemPrices;
    public ItemStockInventory shopStock;
    void OnEnable(){
        SharedEvents.selectedAmount += AdjustAmount;
        SharedEvents.selectedItem += AdjustItem;
        SharedEvents.selectedBuy += BuyOrSell;
        SharedEvents.itemStockingDisplay += UpdateInventory;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.sendItemStock += UpdateStock;
        SharedEvents.sendCategoryPrices += UpdatePrices;
    }
    void OnDisable(){
        SharedEvents.selectedAmount -= AdjustAmount;
        SharedEvents.selectedItem -= AdjustItem;
        SharedEvents.selectedBuy -= BuyOrSell;
        SharedEvents.itemStockingDisplay -= UpdateInventory;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.sendItemStock -= UpdateStock;
        SharedEvents.sendCategoryPrices -= UpdatePrices;
    }
    // Start is called before the first frame update
    void Start()
    {
        SharedEvents.ToggleSellBuy(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateStock(ItemStockInventory stock){
        shopStock = stock;
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
    }
    public void UpdateInventory(InventoryPackage pack){
        inventory = pack;
    }
    public void AdjustItem(Item thing){
        itemsBuy.thing = thing; 
        SharedEvents.RevealItemBuying(itemsBuy);
        //Debug.Log("AdjustItem from ShopMan");
    }
    public void AdjustAmount(int amount){
        itemsBuy.amount = amount;
        itemsBuy.amount = AmountTuning(itemsBuy.amount);
        SharedEvents.RevealItemBuying(itemsBuy);
        //Debug.Log("AdjustAmount from ShopMan");
    }
    public int AmountTuning(int num){
        if(sellMode){
            if(inventory != null){
                if(inventory.AmountOfCertainItem(itemsBuy.thing) <= num){
                    return inventory.AmountOfCertainItem(itemsBuy.thing);
                }else{
                    return num;
                }
            }
        }else{
            if(inventory != null){
                if(inventory.gold < itemPrices.RealPrice(itemsBuy.thing) * num){
                    return (int) Mathf.Floor(inventory.gold / itemPrices.RealPrice(itemsBuy.thing));
                }else{
                    return num;
                }
            }
        }
        return num;
    }
    public void CheckInventory(){
        SharedEvents.AskInventory();
        //Debug.Log("Check Inventory from ShopMan");
    }
    public void BuyOrSell(){
        if(itemsBuy.thing != null && sellMode){
            SellItems();
        }else if(itemsBuy.thing){
            BuyItems();
        }
    }
    public void BuyItems(){
        CheckInventory();
        if(inventory.gold >= itemsBuy.TotalPrice(itemPrices.RealPrice(itemsBuy.thing))){
            if(itemsBuy.thing != null && itemsBuy.amount > 0){
                SharedEvents.ItemSend(itemsBuy);
                SharedEvents.MoneySend(-itemsBuy.TotalPrice(itemPrices.RealPrice(itemsBuy.thing)));
                Debug.Log(itemsBuy.TotalPrice(itemPrices.RealPrice(itemsBuy.thing)));
                SharedEvents.SelectedItemSend(null);
                SharedEvents.SelectedAmountSend(1);
                Debug.Log("You brought something");
            }
        }else{
            Debug.Log("Not enough money");
        }
        
    }
    public void SellItems(){
        CheckInventory();
        if(inventory.AmountOfCertainItem(itemsBuy.thing) >= itemsBuy.amount){
            if(itemsBuy.thing != null && itemsBuy.amount > 0){
                itemsBuy.amount = itemsBuy.amount * -1;
                SharedEvents.ItemSend(itemsBuy);
                SharedEvents.MoneySend(-itemsBuy.TotalPrice(itemPrices.SellPrice(itemsBuy.thing)));
                SharedEvents.SelectedItemSend(null);
                SharedEvents.SelectedAmountSend(1);
                Debug.Log("You sold something");
            }
        }else{
            Debug.Log("Not enough money");
        }
        
    }
    
    
}
