using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TravelButton : MonoBehaviour
{
    public TMP_Text travelText;
    public TownDistPair targetTown;

    public void FinallyTravel(){
        SharedEvents.TravelingToNewPlace(targetTown);
        SharedEvents.ToggleMapping(false);
    }

}
