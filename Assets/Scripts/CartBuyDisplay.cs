using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CartBuyDisplay : MonoBehaviour
{
    public GameObject cartPanel;
    public GameObject upgradePrefab;

    public InventoryPackage inventory;
    public CartListUpgrade cartUpgrades;
    public CartUpButton buttonData;

    public PricingPackage itemPrices;

    public bool sellMode = true;

    void OnEnable(){
        SharedEvents.sendCategoryPrices += UpdatePrices;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.itemStockingDisplay += UpdateInventory;
        SharedEvents.cartPackageDelivery += UpdateCart;
    }
    void OnDisable(){
        SharedEvents.sendCategoryPrices -= UpdatePrices;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.itemStockingDisplay -= UpdateInventory;
        SharedEvents.cartPackageDelivery -= UpdateCart;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateCart(CartListUpgrade pack){
        cartUpgrades = pack;
        UpgradeDisplay();
    }
    public void UpdatePrices(PricingPackage prices){
        itemPrices = prices;
    }
    public void UpdateSellMode(bool mode){
        sellMode = mode;
        UpgradeDisplay();
    }
    public void UpdateInventory(InventoryPackage pack){
        inventory = pack;
    }
    public void UpgradeDisplay(){
        foreach (Transform child in cartPanel.transform)
        {
            Destroy(child.gameObject);
        }
        if(!sellMode){
            foreach(CartUpgrade grade in cartUpgrades.sellableUpgrades){
                GameObject selectButton = Instantiate(upgradePrefab, cartPanel.transform);
                selectButton.GetComponent<CartUpButton>().AssignUpgrade(grade, sellMode);
            }
        }else{
            foreach(CartUpgrade grade in inventory.upgrades){
                GameObject selectButton = Instantiate(upgradePrefab, cartPanel.transform);
                selectButton.GetComponent<CartUpButton>().AssignUpgrade(grade, sellMode);
            }
        }
        
    }

}
