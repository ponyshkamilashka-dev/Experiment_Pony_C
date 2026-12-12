using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    private int MyWeapon = 70;
    private string MySword = "Darling";
    private bool MyShield = false;
    public void OpenGate()
    {
        switch(MyWeapon)
        {
            case < 70:
                    Debug.Log("Your level weapon < 70");
                break;
            case > 70:
                Debug.Log("Your level weapon > 70");
                break;
            default:
                Debug.Log("Your level weapon = 70");
                break;

                
        }
    }
    void Start()
    {
        OpenGate();
    }
}