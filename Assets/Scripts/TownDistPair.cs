using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class TownDistPair
{
    public TownNode location;
    public int distance;
    public int timeTaken;

    public int SuppliesNeeded(int cons){
        return distance * cons;
    }
}
