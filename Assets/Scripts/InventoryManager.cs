using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public PricingPackage itemPrices;
    public List<ItemNumPair> inventory;
    public bool sellMode;
    public int moneyAmount;
    public int weightAmount;
    public int supplyAmount;

    //Cart Stuff
    public int baseCapacity;
    public int baseConsumption;

    public List<CartUpgrade> upgrades;

    void OnEnable(){
        SharedEvents.sendCategoryPrices += UpdatePrices;
        SharedEvents.itemStocking += ItemAdd;
        SharedEvents.moneyStocking += MoneyAdd;
        SharedEvents.supplyStocking += SupplyAdd;
        SharedEvents.askForInventory += UpdatingDisplay;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.sendCartUpgrade += BuyOrRemove;
        
    }
    void Disable(){
        SharedEvents.sendCategoryPrices -= UpdatePrices;
        SharedEvents.itemStocking -= ItemAdd;
        SharedEvents.moneyStocking -= MoneyAdd;
        SharedEvents.supplyStocking -= SupplyAdd;
        SharedEvents.askForInventory -= UpdatingDisplay;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.sendCartUpgrade -= BuyOrRemove;
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdatingDisplay();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
    }
    public void BuyOrRemove(CartUpgrade upgrade){
        if(sellMode){
            upgrades.Remove(upgrade);
            UpdatingDisplay();
            SharedEvents.DeliverCartUpgradeAgain(upgrade);
        }else{
            if(moneyAmount >= itemPrices.RealLumberPrice(upgrade.originalPrice)){
                upgrades.Add(upgrade);
                MoneyAdd(-itemPrices.RealLumberPrice(upgrade.originalPrice));
                SharedEvents.DeliverCartUpgradeAgain(upgrade);
            }else{
                SharedEvents.WarnPlayer("Not enough Funds");
            }
        }
    }
    private void ItemAdd(ItemNumPair item){
        if(item.thing.isSupply){
            SupplyAdd(item.amount * 10);
        }else{
            bool itemThere = false;
            foreach(ItemNumPair thing in inventory){
                if(thing.SameItem(item.thing) /*&& !itemThere*/){
                    thing.AddItemStack(item);
                    itemThere = true;
                    if(thing.amount <= 0){
                        inventory.Remove(thing);
                        
                    }
                    break;
                }
            }
            if(!itemThere){
                ItemNumPair newItem = new ItemNumPair(item.thing, item.amount);
                inventory.Add(newItem);
            }
        }
        
        //Debug.Log("Item Add");
        UpdatingDisplay();
    }

    private void MoneyAdd(int amount){
        //Debug.Log("Money Add");
        moneyAmount += amount;
        UpdatingDisplay();
    }
    private void SupplyAdd(int amount){
        supplyAmount += amount;
        UpdatingDisplay();
    }
    private void UpdatingDisplay(){
        InventoryPackage pack = new InventoryPackage();
        pack.items = inventory;
        pack.gold = moneyAmount;
        pack.weight = weightAmount;
        pack.supplies = supplyAmount;
        pack.consumption = MaxConsumption();
        pack.capacity = MaxCapacity();
        pack.upgrades = upgrades;
        foreach(ItemNumPair pair in pack.items){
            Debug.Log("Items name: " + pair.thing.itemName);
        }
        SharedEvents.ItemShareDisplay(pack);
        //Debug.Log("Updating Display");
    }
    public int MaxCapacity(){
        int capa = baseCapacity;
        foreach(CartUpgrade up in upgrades){
            capa += up.capacity;
        }
        return capa;
    }

    public int MaxConsumption(){
        int cons = baseConsumption;
        foreach(CartUpgrade up in upgrades){
            cons += up.consumption;
        }
        return cons;
    }
    
    

}
