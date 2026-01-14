using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemCategory{
    War,
    Food,
    Lumber,
    Garment,
    Metal
}
public class SharedEvents : MonoBehaviour
{
    public static event Action<ItemNumPair> itemStocking;
    public static event Action<InventoryPackage> itemStockingDisplay;
    public static event Action<CartListUpgrade> cartPackageDelivery;
    public static event Action<int> moneyStocking;
    public static event Action<int> supplyStocking;
    public static event Action askForInventory;
    //public static event Action askForCart;
    public static event Action<string> playerWarning;
    

    public static void MoneySend(int gold){
        moneyStocking?.Invoke(gold);
    }
    public static void SupplySend(int supply){
        supplyStocking?.Invoke(supply);
    }
    public static void ItemSend(ItemNumPair item){
        itemStocking?.Invoke(item);
    }
    public static void ItemShareDisplay(InventoryPackage items){
        itemStockingDisplay?.Invoke(items);
    }
    public static void AskInventory(){
        askForInventory?.Invoke();
    }
    public static void CartShareDisplay(CartListUpgrade cart){
        cartPackageDelivery?.Invoke(cart);
    }
    
    /*public static void AskCart(){
        askForCart?.Invoke();
    }*/
    public static void WarnPlayer(string message){
        playerWarning?.Invoke(message);
    }
    //Shopping Events
    public static event Action<Item> selectedItem;
    public static event Action<int> selectedAmount;
    public static event Action selectedBuy;
    public static event Action<bool> toggleSell;
    public static event Action<bool> toggleShop;
    public static event Action<bool> toggleCart;
    public static event Action<ItemNumPair> sendItemBuying;
    public static event Action<CartUpgrade> sendCartUpgrade;
    public static event Action<CartUpgrade> sendCartUpgradeAgain;
    
    //public static event Action<CartUpgrade>

    public static void SelectedItemSend(Item thing){
        selectedItem?.Invoke(thing);
    }
    public static void SelectedAmountSend(int thing){
        selectedAmount?.Invoke(thing);
    }
    public static void SelectedBuySend(){
        selectedBuy?.Invoke();
    }
    public static void ToggleSellBuy(bool sellOn){
        toggleSell?.Invoke(sellOn);
    }
    public static void ToggleShopping(bool shop){
        toggleShop?.Invoke(shop);
    }
    public static void ToggleCarpenter(bool cart){
        toggleCart?.Invoke(cart);
    }
    public static void RevealItemBuying(ItemNumPair item){
        sendItemBuying?.Invoke(item);
    }
    public static void DeliverCartUpgrade(CartUpgrade cart){
        sendCartUpgrade?.Invoke(cart);
    }
    public static void DeliverCartUpgradeAgain(CartUpgrade cart){
        sendCartUpgradeAgain?.Invoke(cart);
    }

    //Location and Time Events
    public static event Action<int> dayPassed;
    public static event Action<ItemStockInventory> sendItemStock;
    public static event Action<PricingPackage> sendCategoryPrices;
    public static event Action<TownNode> sendLocation;
    public static event Action<TownNode> checkOutLocation;
    public static event Action<PricingPackage, ItemStockInventory> sendOtherTownStuff;
    public static event Action<TownDistPair> travelNewTown;
    public static event Action<bool> toggleMap;

    public static void ToggleMapping(bool map){
        toggleMap?.Invoke(map);
    }
    public static void DayProceed(int totalDays){
        dayPassed?.Invoke(totalDays);
    }
    public static void DeliverItemStock(ItemStockInventory stock){
        sendItemStock?.Invoke(stock);
    }
    public static void DeliverCategoryPrices(PricingPackage prices){
        sendCategoryPrices?.Invoke(prices);
    }
    public static void DeliverLocation(TownNode town){
        sendLocation?.Invoke(town);
    }
    public static void CheckingLocation(TownNode town){
        checkOutLocation?.Invoke(town);
    }
    public static void DeliverOtherTownStuff(PricingPackage prices, ItemStockInventory stock){
        sendOtherTownStuff?.Invoke(prices, stock);
    }
    public static void TravelingToNewPlace(TownDistPair path){
        travelNewTown?.Invoke(path);
    }
    public ItemNumPair thing;
    


    // Start is called before the first frame update
    void Start()
    {
        //StartCoroutine(TestingInventory());
        
    }
    public IEnumerator TestingInventory(){
        ItemSend(thing);
        ItemSend(thing);
        ItemSend(thing);
        yield return new WaitForSeconds(0.1f);
        ItemSend(thing);
        yield return new WaitForSeconds(0.1f);
        ItemSend(thing);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
