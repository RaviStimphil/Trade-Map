using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Town", menuName = "ScriptableObjects/TownNode")]
public class TownNode : ScriptableObject
{
    public string townName;
    [TextArea]
    public string description;
    public List<TownDistPair> adjacentTowns;
    public ItemStockInventory itemsAvailable;
    public PriceManager costController;
    public CartListUpgrade cartsAvailable;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public PricingPackage TownPrices(){
        return costController.PricePackage(this);
    }
    public ItemStockInventory TownStocks(){
        ItemStockInventory newStock = new ItemStockInventory(itemsAvailable);
        newStock.originTown = this;
        return newStock;
    }
    public CartListUpgrade TownCarts(){
        CartListUpgrade newCart = new CartListUpgrade(cartsAvailable);
        newCart.originTown = this;
        return newCart;
    }
    public bool IsAdjacent(TownNode otherTown){
        foreach(TownDistPair townPair in adjacentTowns){
            if(townPair.location == otherTown){
                return true;
            }
        }
        return false;
    } 

    public TownDistPair TownOwnership(TownNode town){
        foreach(TownDistPair townPair in adjacentTowns){
            if(townPair.location == town){
                return townPair;
            }
        }
        return null;
    }
    /*public void ReleaseTownStuff(){
        SharedEvents.DeliverCategoryPrices(costController.PricePackage(this));
        SharedEvents.DeliverItemStock(itemsAvailable);
        Debug.Log("TownNode Sent things");
    }*/
}
