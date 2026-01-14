using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CategoryPricing
{
    //[HideInInspector]
    public ItemCategory category;
    public int price;
    //public int basePrice; 
    public int maxPrice;
    public int minPrice;
    public int priceIncrement;
    public int priceDirect; //1 is up, 0 is stable, -1 is down;
    public int directChance; //1 is 0.1%, the chance to stablize is twice, and 
    //the chance to rise or fall depends on how low or high the price is

    public CategoryPricing(CategoryPricing thing){
        category = thing.category;
        price = thing.price;
        maxPrice = thing.maxPrice;
        minPrice = thing.minPrice;
        priceIncrement = thing.priceIncrement;
        priceDirect = thing.priceDirect; 
        directChance = thing.directChance; 
        
    }
    public void DailyChange(){
        if(priceIncrement == 0){
            priceIncrement = (int) Mathf.Round(1 + (0.05f * Mathf.Abs(maxPrice - minPrice)));
        }
        
        int ranNum = UnityEngine.Random.Range(0, 1000);
        if(ranNum < directChance){
            if(priceDirect == 0){
                ranNum = UnityEngine.Random.Range(minPrice, maxPrice);
                if(ranNum < price){
                    priceDirect = -1;
                }else{
                    priceDirect = 1;
                }
            }else{
                priceDirect = 0;
            }
        }
        if(priceDirect == -1){
            price -= priceIncrement;
            PriceBounds();
        }else if(priceDirect == 1){
            price += priceIncrement;
            PriceBounds();
        }else{
            ranNum = UnityEngine.Random.Range(0, 4);
            if(ranNum == 0){
                price -= priceIncrement;
                PriceBounds();
            }else if(ranNum == 1){
                price += priceIncrement;
                PriceBounds();
            }else{
                PriceBounds();
            }
        }
    }
    public void PriceBounds(){
        if(price < minPrice){
            price = minPrice;
        }
        if(price > maxPrice){
            price = maxPrice;
        }
    }
}
