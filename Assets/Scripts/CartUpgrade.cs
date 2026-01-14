using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[System.Serializable]
[CreateAssetMenu(fileName = "CartUpgrade", menuName = "ScriptableObjects/CartUpgrade")]
public class CartUpgrade : ScriptableObject
{
    public string nameCart;
    public int capacity;
    public int consumption;
    public int originalPrice;

    public bool guarantee;
    public bool temporary;

    public CartUpgrade(CartUpgrade cart){
        nameCart = cart.nameCart;
        capacity = cart.capacity;
        consumption = cart.consumption;
        originalPrice = cart.originalPrice;
        guarantee = cart.guarantee;
    }

    
}
