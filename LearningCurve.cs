using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
    {
        void Start()
            {
                int someNumber = 40;
                PlussNumbers(30, someNumber);
            }

        public int PlussNumbers(int first_num, int second_num)
            {
                Debug.LogFormat("First number is {0}, + second number - {1}", first_num, second_num);
                return someNumber - 40;
            }    
    }