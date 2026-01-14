using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public int numberOfDays;
    public string date;
    
    void OnEnable(){
        SharedEvents.travelNewTown += TimeAdjust;
    }
    void OnDisable(){
        SharedEvents.travelNewTown -= TimeAdjust;
    }
    // Start is called before the first frame update
    void Start()
    {
        date = TimeDate(numberOfDays);
        NextDay();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TimeAdjust(TownDistPair townPair){
        for(int i = 0; i < townPair.distance; i++){
            NextDay();
        }
    }
    public void NextDay(){
        SharedEvents.DayProceed(numberOfDays);
        numberOfDays++;
    }
    public static string TimeDate(int time){
        int year = 2025;
        string month = "";
        int days = time;
        while(days >= 364){
            year++;
            days -= 365;
        }
        bool dayFound = false;
        if(days < 31 && !dayFound){
            days++;
            month = "January";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 28 && !dayFound){
            days++;
            month = "February";
            dayFound = true;
        }else if(!dayFound){
            days -= 28;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "March";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 30 && !dayFound){
            days++;
            month = "April";
            dayFound = true;
        }else if(!dayFound){
            days -= 30;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "May";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 30 && !dayFound){
            days++;
            month = "June";
            dayFound = true;
        }else if(!dayFound){
            days -= 30;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "July";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "August";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 30 && !dayFound){
            days++;
            month = "September";
            dayFound = true;
        }else if(!dayFound){
            days -= 30;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "October";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        if(days < 30 && !dayFound){
            days++;
            month = "November";
            dayFound = true;
        }else if(!dayFound){
            days -= 30;
        }
        if(days < 31 && !dayFound){
            days++;
            month = "December";
            dayFound = true;
        }else if(!dayFound){
            days -= 31;
        }
        
        return month + " " + days.ToString() + ", " + year.ToString();
        
        
    }
}
