using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AmountShopButton : MonoBehaviour
{
    private InventoryPackage inventory;
    public PricingPackage itemPrices;
    private Item item;
    public int currentAmount = 1; 
    public int incrementAmount;
    private int fakeIncrementAmount;
    public bool useFake;
    public bool sellMode;
    public TMP_Text amountText;

    void OnEnable(){
        SharedEvents.selectedItem += UpdateItem;
        SharedEvents.selectedAmount += UpdateAmount;
        SharedEvents.itemStockingDisplay += UpdateInventory;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.sendCategoryPrices += UpdatePrices;

    }
    void OnDisable(){
        SharedEvents.selectedItem -= UpdateItem;
        SharedEvents.selectedAmount -= UpdateAmount;
        SharedEvents.itemStockingDisplay -= UpdateInventory;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.sendCategoryPrices -= UpdatePrices;
    }

    // Start is called before the first frame update
    void Start()
    {
        amountText.text = "+" + incrementAmount.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
    }
    public void UpdateInventory(InventoryPackage pack){
        inventory = pack;
        DisplayChange();
    }
    public void UpdateItem(Item thing){
        item = thing;
        DisplayChange();
    }
    public void UpdateAmount(int amount){
        currentAmount = amount;
        DisplayChange();
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
        DisplayChange();
    }
    public void AddAmount(){
        if(useFake){
            currentAmount += fakeIncrementAmount;
        }else{
            currentAmount += incrementAmount;
        }
        if(currentAmount < 1){
            currentAmount = 1;
        }
        DisplayChange();
        SharedEvents.SelectedAmountSend(currentAmount);
    }
    public void DisplayChange(){
        if(!sellMode){
            if(item != null && inventory != null){
                if(inventory.gold < itemPrices.RealPrice(item) * (incrementAmount + currentAmount)){
                    useFake = true;
                    fakeIncrementAmount = (int) Mathf.Floor(inventory.gold / itemPrices.RealPrice(item)) - currentAmount;
                    //amountText.text = "+" + fakeIncrementAmount.ToString();
                }else{
                    useFake = false;
                    //amountText.text = "+" + incrementAmount.ToString();
                }
            }
        }
        else{
            if(item != null && inventory != null){
                if(inventory.AmountOfCertainItem(item) <= (incrementAmount + currentAmount)){
                    useFake = true;
                    fakeIncrementAmount = inventory.AmountOfCertainItem(item) - currentAmount;
                    //amountText.text = "+" + fakeIncrementAmount.ToString();
                }else{
                    useFake = false;
                    //amountText.text = "+" + incrementAmount.ToString();
                }
            }
        }
    }

}
