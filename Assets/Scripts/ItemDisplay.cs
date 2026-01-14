using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDisplay : MonoBehaviour
{
    void OnEnable(){
        SharedEvents.itemStockingDisplay += UpdateDisplay;
        SharedEvents.toggleShop += EnableShop;
        SharedEvents.toggleMap += EnableMap;
        SharedEvents.toggleCart += EnableCart;
        SharedEvents.dayPassed += UpdateDate;

    }
    void OnDisable(){
        SharedEvents.itemStockingDisplay -= UpdateDisplay;
        SharedEvents.toggleShop -= EnableShop;
        SharedEvents.toggleCart -= EnableCart;
        SharedEvents.toggleMap -= EnableMap;
        SharedEvents.dayPassed -= UpdateDate;
    }
    public GameObject itemSlot;
    public GameObject itemArea;
    public GameObject shopArea;
    public GameObject mapArea;
    public GameObject cartArea;
    public TMP_Text moneyDisplay;
    public TMP_Text weightDisplay;
    public TMP_Text supplyDisplay;
    public TMP_Text dateDisplay;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void EnableShop(bool shopOn){
        if(shopOn){
            shopArea.SetActive(true);

            mapArea.SetActive(false);
            cartArea.SetActive(false);
        }else{
            shopArea.SetActive(false);
        }
    }
    public void EnableMap(bool mapOn){
        if(mapOn){
            mapArea.SetActive(true);

            shopArea.SetActive(false);
            cartArea.SetActive(false);
        }else{
            mapArea.SetActive(false);
        }
    }
    public void EnableCart(bool cartOn){
        if(cartOn){
            cartArea.SetActive(true);

            mapArea.SetActive(false);
            shopArea.SetActive(false);
        }else{
            cartArea.SetActive(false);
        }
    }
    public void UpdateDate(int date){
        dateDisplay.text = TimeManager.TimeDate(date);
    }
    public void UpdateDisplay(InventoryPackage inventory){
        foreach (Transform child in itemArea.transform)
        {
            Destroy(child.gameObject);
        }
        foreach(ItemNumPair item in inventory.items){
            GameObject itemButton =  Instantiate(itemSlot, itemArea.transform);
            itemButton.GetComponent<ItemSlotDisplay>().UpdateQuantityText(item.amount);
            itemButton.GetComponent<ItemSlotDisplay>().UpdateItemImage(item.thing.itemImage);
            
        }
        moneyDisplay.text = inventory.gold.ToString() + "G";
        supplyDisplay.text = "Supplies: " + inventory.supplies.ToString() + "\nTravel/Day: " + inventory.consumption.ToString();
        weightDisplay.text = inventory.TotalWeight().ToString() + "/" + inventory.capacity.ToString();
    }


}
