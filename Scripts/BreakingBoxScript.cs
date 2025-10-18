using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakingBoxScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider AICAR)
    {
        AIDrivingScript car = AICAR.GetComponentInParent<AIDrivingScript>();
        if(car)
        {
            car.InsideBreakingBox = true;
        }

    }
    private void OnTriggerExit(Collider AICAR)
    {
        AIDrivingScript car = AICAR.GetComponentInParent<AIDrivingScript>();
        if(car)
        {
            car.InsideBreakingBox = false;
        }
    }

    //If the AI car is inside the breaking box, the boolean is true, when it leaves it becomes false

}
