using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CartManager : MonoBehaviour
{
    public int baseCapacity;
    public int baseConsumption;

    public List<CartUpgrade> upgrades;
    /*
    void OnEnable(){
        SharedEvents.askForCart += UpdatingDisplay;
    }
    void Disable(){
        SharedEvents.askForCart -= UpdatingDisplay;
    }*/

    void Start(){
        SendCartPack();
    }
    public void SendCartPack(){
        CartPackage pack = new CartPackage(MaxCapacity(), MaxComsumption());
    }
    public int MaxCapacity(){
        int capa = baseCapacity;
        foreach(CartUpgrade up in upgrades){
            capa += up.capacity;
        }
        return capa;
    }

    public int MaxComsumption(){
        int cons = baseConsumption;
        foreach(CartUpgrade up in upgrades){
            cons += up.consumption;
        }
        return cons;
    }
}
