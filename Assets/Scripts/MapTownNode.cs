using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapTownNode : MonoBehaviour
{
    public TownNode assignedTown; //Must be put manually.
    
    public void SelectTown(){
        SharedEvents.CheckingLocation(assignedTown);
    }
}
