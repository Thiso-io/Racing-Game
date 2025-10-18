using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraStable : MonoBehaviour
{
    public Transform car;
    private Rigidbody RB;
    public Vector3 Offset;
    public float speed;

    //variables of the car 

    void Start()
    {
        RB = car.GetComponent<Rigidbody>();

    }
    private void FixedUpdate()
    {
        if(Input.GetKey(KeyCode.I))
        {
            Offset.y++;
        }
        else if(Input.GetKey(KeyCode.O))
        {
            Offset.y--;
        }
    }

    //Gives players the ability to zoom in and out on their car
    void LateUpdate()
    {
        Vector3 moveforwards = (RB.velocity + car.transform.forward).normalized;
        transform.position = Vector3.Lerp(transform.position, car.position + car.transform.TransformVector(Offset) + moveforwards * (-5f), speed * Time.deltaTime);
        transform.LookAt(car);
    }

    //Moves the camera so that it always points towards the car
}