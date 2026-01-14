using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemStock
{
    public Item item;
    public int upRotationChance;
    public int downRotationChance; //1 = 0.1% chance to be shifted per day.
    public bool available = true;
    public bool switching;
    public int trackDays;


    public ItemStock(ItemStock stock){
        item = stock.item;
        upRotationChance = stock.upRotationChance;
        downRotationChance = stock.downRotationChance;
        available = stock.available;
        switching = stock.switching;
        trackDays = stock.trackDays;
    }
    public void DailyChange(){
        int ranNum = UnityEngine.Random.Range(0, 1000);
        int rotationChance;
        if(available){
            rotationChance = downRotationChance;
        }
        else{
            rotationChance = upRotationChance;
        }
        if(!switching && ranNum < rotationChance){
            switching = true;
            trackDays = 7;
        }
        else if(switching && trackDays > 0){
            trackDays--;
        }
        else if(switching && trackDays <= 0){
            available = !available;
            switching = false;
        }
    }
}
