using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopBuyButton : MonoBehaviour
{
    public TMP_Text totalPriceText;
    public Item item;
    public PricingPackage itemPrices;
    public bool sellMode;
    public int amount = 1;

    void OnEnable(){
        SharedEvents.sendItemBuying += UpdateItem;
        SharedEvents.sendCategoryPrices += UpdatePrices;
        SharedEvents.toggleSell += UpdateSellMode;
    }
    void OnDisable(){
        SharedEvents.sendItemBuying -= UpdateItem;
        SharedEvents.sendCategoryPrices -= UpdatePrices;
        SharedEvents.toggleSell += UpdateSellMode;
    }
    public void UpdateItem(ItemNumPair thing){
        item = thing.thing;
        amount = thing.amount;
        DisplayChange();
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
        DisplayChange();
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
        DisplayChange();
    }
    public void DisplayChange(){
        if(item != null){
            if(sellMode){
                int totalPrice = itemPrices.SellPrice(item) * amount;
                totalPriceText.text = "Costs: $" + totalPrice.ToString();
            }
            else{
                int totalPrice = itemPrices.RealPrice(item) * amount;
                totalPriceText.text = "Costs: $" + totalPrice.ToString();
            }
            
        }
    }
    public void BuyItems(){
        SharedEvents.SelectedBuySend();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
