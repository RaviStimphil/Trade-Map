using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TownInfoDisplay : MonoBehaviour
{
    public TownNode playerTown;
    public TownNode targetTown;
    
    public TMP_Text townName;
    public TMP_Text townDescription;
    public TMP_Text metalText;
    public TMP_Text lumberText;
    public TMP_Text garmentText;
    public TMP_Text warText;
    public TMP_Text foodText;

    public GameObject scrollView;
    public GameObject storePanel;
    public GameObject townItem;

    public GameObject travelButton;

    void OnEnable(){
        SharedEvents.checkOutLocation += UpdateTown;
        SharedEvents.sendOtherTownStuff += UpdateStuff;
        SharedEvents.sendLocation += UpdatePlayerTown;
        SharedEvents.toggleMap += MapOn;
    }
    void OnDisable(){
        SharedEvents.checkOutLocation -= UpdateTown;
        SharedEvents.sendOtherTownStuff -= UpdateStuff;
        SharedEvents.sendLocation -= UpdatePlayerTown;
        SharedEvents.toggleMap -= MapOn;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void MapOn(bool shopOn){
        if(shopOn == true){
            
        }
    }
    public void UpdatePlayerTown(TownNode town){
        playerTown = town;
        if(targetTown == null){
            UpdateTown(town);
        }
        UpdateTravel();
    }
    public void UpdateTown(TownNode town){
        targetTown = town;
        townName.text = targetTown.townName;
        townDescription.text = targetTown.description;
        UpdateTravel();
    }
    public void UpdateStuff(PricingPackage prices, ItemStockInventory stock){
        foreach(CategoryPricing price in prices.categoryPrices){
            string message = "";
            switch(price.category){
                case ItemCategory.Metal:
                    message += "Metal: ";
                    message += ToPercent(price.price).ToString() + "% ";
                    message += ToModifer(price.priceDirect);
                    metalText.text = message;
                    break;
                case ItemCategory.Lumber:
                    message += "Lumber: ";
                    message += ToPercent(price.price).ToString() + "% ";
                    message += ToModifer(price.priceDirect);
                    lumberText.text = message;
                    break;
                case ItemCategory.Garment:
                    message += "Garment: ";
                    message += ToPercent(price.price).ToString() + "% ";
                    message += ToModifer(price.priceDirect);
                    garmentText.text = message;
                    break;
                case ItemCategory.War:
                    message += "War: ";
                    message += ToPercent(price.price).ToString() + "% ";
                    message += ToModifer(price.priceDirect);
                    warText.text = message;
                    break;
                case ItemCategory.Food:
                    message += "Food: ";
                    message += ToPercent(price.price).ToString() + "% ";
                    message += ToModifer(price.priceDirect);
                    foodText.text = message;
                    break;
                default:
                    message += "Metal: ";
                    break;
            }
            
        }
        foreach (Transform child in storePanel.transform)
        {
            Destroy(child.gameObject);
        }
        foreach(ItemStock item in stock.ItemsForShop(true)){
            GameObject stockDisplay = Instantiate(townItem, storePanel.transform);
            stockDisplay.GetComponent<ItemTownDisplay>().AssignText(item, prices.RealPrice(item.item));
        }
        foreach(ItemStock item in stock.ItemsForShop(false)){
            GameObject stockDisplay = Instantiate(townItem, storePanel.transform);
            stockDisplay.GetComponent<ItemTownDisplay>().AssignText(item, prices.RealPrice(item.item));
        }
        UpdateTravel();

    }
    public void UpdateTravel(){
        if(playerTown.IsAdjacent(targetTown)){
            travelButton.SetActive(true);
            TownDistPair pathData = playerTown.TownOwnership(targetTown);
            travelButton.GetComponent<TravelButton>().targetTown = pathData;
            travelButton.GetComponent<TravelButton>().travelText.text = "Travel\n" + pathData.distance.ToString() + " days";
        }else{
            travelButton.SetActive(false);
        }
    }
    public void ToggleStorePanel(){
        if(scrollView.activeSelf){
            scrollView.SetActive(false);
        }else{
            scrollView.SetActive(true);
        }
    }
    public int ToPercent(int num){
        int percent = 0;
        if(num < 0){
            percent = (int) Mathf.Round((100f / (100f - num)) * 100f);
        }else{
            percent = (int) Mathf.Round((100f + num) / 100f * 100f);
        }
        return percent;
    }
    public string ToModifer(int num){
        if(num > 0){
            return "^";
        }else if(num < 0){
            return "v";
        }else{
            return "-";
        }
    }
}
