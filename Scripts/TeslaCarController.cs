using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeslaCarController : MonoBehaviour
{
    private const string HORIZONTAL = "Horizontal";
    private const string VERTICAL = "Vertical";

    private float horizontalInput;
    private float verticalInput;
    private float currentbreakForce;
    private float currentSteerAngle;
    private bool isBreaking;
    private float SteerAngle;



    [SerializeField] private float motorForce;

    [SerializeField] private float breakForce;
    [SerializeField] private float maxSteerAngle;

    [SerializeField] private WheelCollider FLWheelCollider;
    [SerializeField] private WheelCollider FRWheelCollider;
    [SerializeField] private WheelCollider BLWheelCollider;
    [SerializeField] private WheelCollider BRWheelCollider;
    
    
    [SerializeField] private Transform FLWheelTransform;
    [SerializeField] private Transform FRWheelTransform;
    [SerializeField] private Transform BLWheelTransform;
    [SerializeField] private Transform BRWheelTransform;


    
    private void FixedUpdate()
    {
        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
        Debug.Log("Vertical Input: " + verticalInput);
        Debug.Log("Motor Torque: " + (verticalInput * motorForce));

    }
    

    private void HandleMotor()
    {
        FLWheelCollider.motorTorque = verticalInput * motorForce ;
        FRWheelCollider.motorTorque = verticalInput * motorForce ;
        if (isBreaking)
        {
            ApplyBreaking();
        }
        else
        {
            breakForce = 0f;
        }
        
    }


    private void ApplyBreaking()
    {
        FRWheelCollider.brakeTorque = currentbreakForce;
        FLWheelCollider.brakeTorque = currentbreakForce;
        BLWheelCollider.brakeTorque = currentbreakForce;
        BRWheelCollider.brakeTorque = currentbreakForce;

    }
    private void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;
        FLWheelCollider.steerAngle = currentSteerAngle;
        FRWheelCollider.steerAngle = currentSteerAngle;

    }

   
    private void GetInput()
    {
        horizontalInput = Input.GetAxis(HORIZONTAL);
        verticalInput = Input.GetAxis(VERTICAL);
        isBreaking = Input.GetKey(KeyCode.S);
    }
    private void UpdateWheels()
    {
        UpdateSingleWheel(FLWheelCollider, FLWheelTransform);
        UpdateSingleWheel(FRWheelCollider, FRWheelTransform);
        UpdateSingleWheel(BLWheelCollider, BLWheelTransform);
        UpdateSingleWheel(BRWheelCollider, BRWheelTransform);

    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.rotation = rot;
        wheelTransform.position = pos;

    }
}
