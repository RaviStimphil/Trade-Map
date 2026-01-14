using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuySellTab : MonoBehaviour
{
    public bool sellMode;
    
    public void ToggleShopMode(){
        SharedEvents.ToggleSellBuy(sellMode);
    }
}
