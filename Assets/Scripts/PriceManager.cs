using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PriceManager
{
    public CategoryPricing metalPrice;
    public CategoryPricing lumberPrice;
    public CategoryPricing garmentPrice;
    public CategoryPricing warPrice;
    public CategoryPricing foodPrice;

    // Start is called before the first frame update
    void Start()
    {
        AssignCategory();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public PriceManager(PriceManager origin){
        metalPrice.price = origin.metalPrice.price;
        lumberPrice.price = origin.lumberPrice.price;
        garmentPrice.price = origin.garmentPrice.price;
        warPrice.price = origin.warPrice.price;
        foodPrice.price = origin.foodPrice.price;
    }
    public void AssignCategory(){
        metalPrice.category = ItemCategory.Metal;
        lumberPrice.category = ItemCategory.Lumber;
        garmentPrice.category = ItemCategory.Garment;
        warPrice.category = ItemCategory.War;
        foodPrice.category = ItemCategory.Food;
    }
    public PricingPackage PricePackage(TownNode town){
        AssignCategory();
        List<CategoryPricing> prices = new List<CategoryPricing>();
        prices.Add(metalPrice);
        prices.Add(lumberPrice);
        prices.Add(garmentPrice);
        prices.Add(warPrice);
        prices.Add(foodPrice);
        PricingPackage pricePack = new PricingPackage();
        pricePack.originTown = town;
        pricePack.AssignPrices(prices);
        return pricePack;
    }
}
