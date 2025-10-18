using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LatestCarScript : MonoBehaviour
{

    public GameObject car;

    [SerializeField] private Transform transformFL;
    [SerializeField] private Transform transformFR;
    [SerializeField] private Transform transformBL;
    [SerializeField] private Transform transformBR;

    [SerializeField] private WheelCollider colliderFL;
    [SerializeField] private WheelCollider colliderFR;
    [SerializeField] private WheelCollider colliderBL;
    [SerializeField] private WheelCollider colliderBR;

    //The car and its wheels and wheel colliders

    public bool CarCollisions;

    public float force;
    public float maxAngle;
    public int maxSpeed;
    public int maxBackSpeed;
    public int brake;
    public int NoPositionsSaved;

    //The values associated with the car

    public AudioSource runningSound;
    public float runningMaxVolume;
    public float runningMaxPitch;
    public AudioSource idleSound;
    public float idleMaxVolume;
    public float idleMaxPitch;

    //The values associated with the audio

    public int RespawnHeight;

    //The height at which the car respawns when 'R' is pressed

    private Rigidbody RB;

    private List<float> MotorTorqueInputs = new List<float>();

    private CustomStack CarPositions = new CustomStack();

    //A Queue to store the car's past few positions

    public GameObject WaypointModel;
    public Transform WaypointHolder;

    //The object which stores all the waypoints 

    private void Start()
    {
        RB = GetComponent<Rigidbody>();

        InvokeRepeating("StorePosition", 1f, 1f);
    }

    //Car's Rigidbody is found
    //The car's position is stored in the newly created queue

    private void FixedUpdate()
    {
        float speed = colliderBL.rpm * colliderBL.radius * 2f * Mathf.PI / 10f;
        var SpeedRatio = speed * Mathf.Clamp(Input.GetAxis("Vertical"), 0.5f, 1f) / maxSpeed;

        //The speed of the car is calculated
        //The ratio of the car's speed to its maxspeed is calculated

        idleSound.volume = Mathf.Lerp(0.1f, idleMaxVolume, SpeedRatio);
        runningSound.volume = Mathf.Lerp(0.3f, idleMaxVolume, SpeedRatio);
        runningSound.pitch = Mathf.Lerp(0.3f, idleMaxVolume, SpeedRatio);

        //The car's audio  is adjusted relative to its speed

        colliderBL.motorTorque = force * Input.GetAxis("Vertical");
        colliderBR.motorTorque = force * Input.GetAxis("Vertical");

        colliderFL.steerAngle = maxAngle * Input.GetAxis("Horizontal");
        colliderFR.steerAngle = maxAngle * Input.GetAxis("Horizontal");

        //The motor torque and steering angle is calculated relative to the user's input

        if (Input.GetKey(KeyCode.Space))
        {
            colliderBL.brakeTorque = brake;
            colliderBR.brakeTorque = brake;
        }
        else
        {
            colliderBL.brakeTorque = 0;
            colliderBR.brakeTorque = 0;
        }

        //The brake torque is applied when the space key is pressed

        if(Input.GetKey(KeyCode.R))
        {
            PositionData PosData = CarPositions.Pop();
            car.transform.position = PosData.Position + new Vector3(0,RespawnHeight,0);
            car.transform.rotation = PosData.Rotation;

            RB.velocity = Vector3.zero;
            RB.angularVelocity = Vector3.zero;
        }

        //The car is returned to a previous position when the R key is pressed by peeking the queue

        RotateWheel(colliderFL, transformFL);
        RotateWheel(colliderFR, transformFR);
        RotateWheel(colliderBL, transformBL);
        RotateWheel(colliderBR, transformBR);

        //Each of the wheels is rotated
    }

    private void RotateWheel(WheelCollider C, Transform T)
    {
        Vector3 position;
        Quaternion rotation; 

        C.GetWorldPose(out position, out rotation);

        T.rotation = rotation;
        T.position = position;

        // a rotation is applied to each wheel relative to the wheels' world position
    }

    private void StorePosition()
    {
        CarPositions.Push(car.transform.position, car.transform.rotation);

        //The car's position is stored
    }

    public class CustomStack
    {
        private List<PositionData> CarPositionsList = new List<PositionData>();
        private int TopPointer = -1;

        //A list of all the Car's previous positions and the top pointer of the stack

        public void Push(Vector3 Position, Quaternion Rotation)
        {   
            CarPositionsList.Add(new PositionData(Position, Rotation));
            TopPointer++;
        }

        //Car's position is pushed on the stack, the top pointer is incremented by 1

        public PositionData Pop()
        {
            if (TopPointer > -1)
            {
                CarPositionsList.RemoveAt(TopPointer);
                TopPointer--;
                return(CarPositionsList[TopPointer]);
            }
            else
            {
                throw new InvalidOperationException("Stack Underflow");
            }
        }

        //Car's position is popped from the stack, top pointer is decreased by 1

        public PositionData Peek()
        {
            if (TopPointer > -1)
            {
                return(CarPositionsList[TopPointer]);
            }
            else
            {
                throw new InvalidOperationException("Stack Underflow");
            }
        }

        //Car's position is peeked from the stack and the position at the top is returned
    }
    public struct PositionData
    {
        public Vector3 Position;
        public Quaternion Rotation;

        public PositionData (Vector3 pos, Quaternion rot)
        {
            Position = pos;
            Rotation = rot;
        }

    }

    //A structure to hold the postiion and rotation of the car
}
