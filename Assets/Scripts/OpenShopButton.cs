using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenShopButton : MonoBehaviour
{
    public bool shopOn;
    
    public void OpenShop(){
        //shopOn = !shopOn;
        SharedEvents.ToggleShopping(!shopOn);
    }
    public void OpenMap(){
        //shopOn = !shopOn;
        SharedEvents.ToggleMapping(!shopOn);
    }
    public void OpenCart(){
        //shopOn = !shopOn;
        SharedEvents.ToggleCarpenter(!shopOn);
    }
}
