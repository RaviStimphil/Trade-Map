using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationManager : MonoBehaviour
{
    public TownNode playerLocation;
    public List<TownNode> towns;
    public List<PricingPackage> storePrices;
    public List<ItemStockInventory> storeStocks;
    public List<CartListUpgrade> storeCarts;
    public InventoryPackage inventory;
    public bool sellMode;

    void OnEnable(){
        SharedEvents.sendLocation += ReleaseTownStuff;
        SharedEvents.dayPassed += DailyMarketChanges;
        SharedEvents.checkOutLocation += ReleaseCertainTown;
        SharedEvents.travelNewTown += ChangeLocation;
        SharedEvents.toggleMap += UpdateForMap;
        SharedEvents.itemStockingDisplay += UpdateInventory;
        SharedEvents.toggleSell += UpdateSellMode;
        SharedEvents.sendCartUpgradeAgain += BuyOrRemove;
    }
    void OnDisable(){
        SharedEvents.sendLocation -= ReleaseTownStuff;
        SharedEvents.dayPassed -= DailyMarketChanges;
        SharedEvents.checkOutLocation -= ReleaseCertainTown;
        SharedEvents.travelNewTown -= ChangeLocation;
        SharedEvents.toggleMap -= UpdateForMap;
        SharedEvents.itemStockingDisplay -= UpdateInventory;
        SharedEvents.toggleSell -= UpdateSellMode;
        SharedEvents.sendCartUpgradeAgain -= BuyOrRemove;
    }
    // Start is called before the first frame update
    void Start()
    {
        playerLocation = towns[0];
        FillStoreStocks();
        FillStorePrices();
        FillStoreCarts();
        AnnounceLocation();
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
    }
    public void UpdateForMap(bool mapOn){
        if(mapOn == true){
            
        }
    }
    public void BuyOrRemove(CartUpgrade upgrade){
        if(sellMode){
            //Add to the current town things.
            foreach(CartListUpgrade cartSet in storeCarts){
                if(cartSet.originTown == playerLocation){
                    cartSet.AddTempUpgrade(upgrade);
                    SharedEvents.CartShareDisplay(cartSet);
                    break;
                }
            }
        }else{
            foreach(CartListUpgrade cartSet in storeCarts){
                if(cartSet.originTown == playerLocation){
                    cartSet.RemoveUpgrade(upgrade);
                    SharedEvents.CartShareDisplay(cartSet);
                    break;
                }
            }
        }
        
    }
    public void ChangeLocation(TownDistPair town){
        bool canGo = true;
        if(inventory.TotalWeight() > inventory.capacity){
            canGo = false;
            SharedEvents.WarnPlayer("Overloaded! You can not travel!");
        }
        if(town.SuppliesNeeded(inventory.consumption) > inventory.supplies){
            canGo = false;
            SharedEvents.WarnPlayer("You don't have the supples for the trip! Need " + (town.SuppliesNeeded(inventory.consumption) - inventory.supplies) + " more supplies");
        }
        if(canGo){
            Debug.Log(canGo);
            SharedEvents.SupplySend(-town.SuppliesNeeded(inventory.consumption));
            playerLocation = town.location;
            AnnounceLocation();
        }
        
    }
    public void FillStorePrices(){
        foreach(TownNode town in towns){
            PricingPackage newPrice = new PricingPackage(town.TownPrices());
            if(newPrice.originTown == null){
                newPrice.originTown = town;
            }
            storePrices.Add(newPrice);
        }
    }
    public void FillStoreStocks(){
        foreach(TownNode town in towns){
            ItemStockInventory newStock = new ItemStockInventory(town.TownStocks());
            if(newStock.originTown == null){
                newStock.originTown = town;
            }
            storeStocks.Add(newStock);
        }
    }
    public void FillStoreCarts(){
        foreach(TownNode town in towns){
            CartListUpgrade newCart = new CartListUpgrade(town.TownCarts());
            newCart.SetSellable();
            if(newCart.originTown == null){
                newCart.originTown = town;
            }
            storeCarts.Add(newCart);
        }
    }
    public void DailyMarketChanges(int whatever){
        foreach(PricingPackage pricePack in storePrices){
            pricePack.DailyChange();
        }
        foreach(ItemStockInventory stockPack in storeStocks){
            stockPack.DailyChange();
        }
        foreach(CartListUpgrade cartPack in storeCarts){
            cartPack.DailyChange();
        }
    }
    public void ReleaseTownStuff(TownNode town){
        foreach(PricingPackage pricePack in storePrices){
            if(town == pricePack.originTown){
                SharedEvents.DeliverCategoryPrices(pricePack);
                break;
            }
        }
        foreach(ItemStockInventory stockPack in storeStocks){
            if(town == stockPack.originTown){
                SharedEvents.DeliverItemStock(stockPack);
                break;
            }
        }
        foreach(CartListUpgrade cartPack in storeCarts){
            if(town == cartPack.originTown){
                SharedEvents.CartShareDisplay(cartPack);
                break;
            }
        }
    }
    public void ReleaseCertainTown(TownNode town){
        PricingPackage firstPack = new PricingPackage();
        foreach(PricingPackage pricePack in storePrices){
            if(town == pricePack.originTown){
                firstPack = pricePack;
                break;
            }
        }
        foreach(ItemStockInventory stockPack in storeStocks){
            if(town == stockPack.originTown){
                SharedEvents.DeliverOtherTownStuff(firstPack, stockPack);
                break;
            }
        }
        
    }
    public void AnnounceLocation(){
        ReleaseTownStuff(playerLocation);
        SharedEvents.DeliverLocation(playerLocation);
        Debug.Log("Sent out things");
    }
}
