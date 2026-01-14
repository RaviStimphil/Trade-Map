using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CartListUpgrade
{
    public List<CartUpgrade> availableUpgrades;
    public List<CartUpgrade> sellableUpgrades;
    public TownNode originTown;
    public int dayCounter;

    // Start is called before the first frame update
    void Start()
    {
        sellableUpgrades = FirstThreeUpgrades();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public CartListUpgrade(CartListUpgrade cart){
        originTown = cart.originTown;
        availableUpgrades = new List<CartUpgrade>();
        foreach(CartUpgrade item in cart.availableUpgrades){
            CartUpgrade newCart = new CartUpgrade(item);
            availableUpgrades.Add(newCart);
        }
    }
    public void SetSellable(){
        ReshuffledList();
        sellableUpgrades = FirstThreeUpgrades();
    }
    public void AddTempUpgrade(CartUpgrade cart){
        cart.originalPrice = 0;
        cart.temporary = true;
        sellableUpgrades.Add(cart);
    }
    public void RemoveUpgrade(CartUpgrade cart){
        sellableUpgrades ??= new List<CartUpgrade>();
        foreach(CartUpgrade thing in sellableUpgrades){
            if(thing.nameCart == cart.nameCart){
                sellableUpgrades.Remove(thing);
                break;
            }
        }
    }
    public List<CartUpgrade> FirstThreeUpgrades(){
        List<CartUpgrade> things = new List<CartUpgrade>();
        foreach(CartUpgrade grade in availableUpgrades){
            if(grade.guarantee && things.Count <= 3){
                things.Add(grade);
            }
        }
        foreach(CartUpgrade grade in availableUpgrades){
            if(things.Count <= 3 && !things.Contains(grade)){
                things.Add(grade);
            }
        }
        return things;
    }
    public List<CartUpgrade> ReshuffledList(){
        foreach(CartUpgrade cart in availableUpgrades){
            if(cart.temporary == true){
                availableUpgrades.Remove(cart);
            }
        }
        for(int i = availableUpgrades.Count - 1; i > 0; i--){
            int j = UnityEngine.Random.Range(0, i + 1);
            CartUpgrade temp = availableUpgrades[i];
            availableUpgrades[i] = availableUpgrades[j];
            availableUpgrades[j] = temp;
        }
        return availableUpgrades;
    }
    public void DailyChange(){
        dayCounter++;
        if(dayCounter > 90){
            dayCounter = 0;
            ReshuffledList();
            sellableUpgrades = FirstThreeUpgrades();
        }
        
    }

}
