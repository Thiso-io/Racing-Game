using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Speedometer : MonoBehaviour
{
    public Rigidbody car;

    public float maxSpeed = 0.0f;

    public float minArrowAngle;
    public float maxArrowAngle;

    public TextMeshProUGUI speedLabel; 
    public RectTransform arrow;

    //Variables related to the car and the GUI

    private void Update()

    {
        float speed = car.velocity.magnitude * 4f;

        //Speed is calculated;

        if(speedLabel != null)
        {
            speedLabel.text = ((int)speed) + " mph";
        }
        if(arrow != null)
        {
            arrow.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(minArrowAngle, maxArrowAngle, speed/maxSpeed));
        }

        //The speed displayed as the car's speed
        //The arrow displays the speed on the speedometer
    }
}
