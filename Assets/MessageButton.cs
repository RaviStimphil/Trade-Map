using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MessageButton : MonoBehaviour
{
    public TMP_Text messageText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RemoveMessage(){
        Destroy(this.gameObject);
    }
    public void UpdateMessage(string message){
        messageText.text = message + "\n(Click Anywhere to Exit)";
    }
}
