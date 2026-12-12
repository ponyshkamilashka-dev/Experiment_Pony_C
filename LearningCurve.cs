using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    bool cameraControl = true;
    bool speedCurrent = false;
    string swordName = "MySword";
    public void OpenTreasure()
    {
        if(cameraControl && swordName == "MySword")
        {
            if(!speedCurrent)
            {
                Debug.Log("cameraControl is true and swordName is MySword, speedCurrent is false");
            }
            else
            {
                Debug.Log("cameraControl is true and swordName is MySword, but speedCurrent is true");
            }
        }
        else
        {
            Debug.Log("Main condition failed. Program terminated");
        }
    }
    void Start()
    {
        OpenTreasure();
    }
}