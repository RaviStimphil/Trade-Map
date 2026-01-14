using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CartUpButton : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text capacityText;
    public TMP_Text consumptionText;
    public TMP_Text priceText;

    public PricingPackage itemPrices;
    public CartUpgrade upgrade;
    public bool sellMode = true;

    void OnEnable(){
        SharedEvents.sendCategoryPrices += UpdatePrices;
    }
    void OnDisable(){
        SharedEvents.sendCategoryPrices -= UpdatePrices;
    }
    // Start is called before the first frame update
    void Start()
    {
        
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
    public void AssignUpgrade(CartUpgrade part, bool mode){
        upgrade = part;
        UpdateSellMode(mode);
        UpdateText();
    }
    public void SendUpgrade(){
        SharedEvents.DeliverCartUpgrade(upgrade);
    }
    public void UpdateText(){
        nameText.text = upgrade.nameCart;
        capacityText.text = "Capacity: " + upgrade.capacity.ToString();
        consumptionText.text = "Consumption: " + upgrade.consumption.ToString();
        if(!sellMode){
            if(itemPrices != null){
                priceText.text = "$" + itemPrices.RealLumberPrice(upgrade.originalPrice).ToString();
            }
        }
        else{
            priceText.text = "Remove";
        }

    }

}
