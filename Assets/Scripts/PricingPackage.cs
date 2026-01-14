using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PricingPackage
{
    public List<CategoryPricing> categoryPrices;
    public TownNode originTown;
    public PricingPackage(){

    }
    
    public PricingPackage(PricingPackage prices){
        originTown = prices.originTown;
        AssignPrices(prices.categoryPrices);
    }
    public PricingPackage(List<CategoryPricing> prices){
        categoryPrices = prices;
    }
    public void AssignPrices(List<CategoryPricing> prices){
        categoryPrices = new List<CategoryPricing>();
        foreach(CategoryPricing price in prices){
            CategoryPricing newPrice = new CategoryPricing(price);
            categoryPrices.Add(newPrice);
        }
    }
    public int RealPrice(Item item){
        if(item != null){
            int realCost = item.originalPrice;
            int multipler = 0;
            foreach(CategoryPricing pricing in categoryPrices){
                if(item.itemType == pricing.category){
                    multipler = pricing.price;
                    break;
                }
            }
            realCost = MulitplerMath(multipler, realCost);
            if(item.itemType == ItemCategory.War){
                Debug.Log("It's war");
            }
            return realCost;
        }
        return 0;
        
        
    }
    public int SellPrice(Item item){
        int realCost = (int) Mathf.Round(0.8f * RealPrice(item));
        
        return realCost;
    }

    public int RealLumberPrice(int item){
        int realCost = item;
        int multipler = 0;
        foreach(CategoryPricing pricing in categoryPrices){
            if(ItemCategory.Lumber == pricing.category){
                multipler = pricing.price;
                break;
            }
        }
        realCost = MulitplerMath(multipler, realCost);
        return realCost;

    }
    public int RealFoodPrice(int item){
        int realCost = item;
        int multipler = 0;
        foreach(CategoryPricing pricing in categoryPrices){
            if(ItemCategory.Food == pricing.category){
                multipler = pricing.price;
                break;
            }
        }
        realCost = MulitplerMath(multipler, realCost);
        return realCost;

    }
    public int MulitplerMath(int multipler, int thing){
        if(multipler >= 0){
            return (int) Mathf.Round(thing * (100 + multipler) / 100);
        }else{
            return (int) Mathf.Round(thing * 100 / (100 - multipler));
        }
    }
    public void DailyChange(){
        foreach(CategoryPricing pricing in categoryPrices){
            pricing.DailyChange();
        }
    }
}
