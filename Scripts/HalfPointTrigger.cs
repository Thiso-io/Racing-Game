using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfPointTrigger : MonoBehaviour
{

    public GameObject LapCompleteTrig;
    public GameObject HalfLapTrig;

    void OnTriggerEnter() 
    {
        LapCompleteTrig.SetActive(true);
        HalfLapTrig.SetActive(false);
    }

    //When the car goes through the half point, the lap complete trigger is made active and the half point is made inactive


}
