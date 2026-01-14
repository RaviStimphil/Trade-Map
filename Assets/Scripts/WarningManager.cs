using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningManager : MonoBehaviour
{
    public GameObject messagePrefab;

    void OnEnable(){
        SharedEvents.playerWarning += SendWarning;
    }
    void OnDisable(){
        SharedEvents.playerWarning -= SendWarning;
    }
    public void SendWarning(string message){
        GameObject newWarn = Instantiate(messagePrefab);
        newWarn.GetComponent<MessageButton>().UpdateMessage(message);
    }
}
