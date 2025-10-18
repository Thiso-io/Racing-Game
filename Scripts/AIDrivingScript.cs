using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIDrivingScript : MonoBehaviour
{
    [SerializeField] private Transform transformFL;
    [SerializeField] private Transform transformFR;
    [SerializeField] private Transform transformBL;
    [SerializeField] private Transform transformBR;

    [SerializeField] private WheelCollider colliderFL;
    [SerializeField] private WheelCollider colliderFR;
    [SerializeField] private WheelCollider colliderBL;
    [SerializeField] private WheelCollider colliderBR;

    // These refer to the position in the game of the AI car's wheels and colliders
    // They are serialized so that they cannot be changed by other scripts but can be changed in the inspector
    
    public WayPointContainer waypointcontainer;
    public List<Transform> waypoints;
    public int currentWaypoint;
    private CarController carController;
    public float waypointRange;
    private float currentAngle;
    private float VerticalA;
    private float CornerBreakingForce;
    private float BreakingBoxForce;
    public float force;
    public float MaxSpeed;

    public float MaxAccAngle; 
    public bool InsideBreakingBox;

    //Variables neccessary to predict the movement of the AI car

    void Start()
    {
        carController = GetComponent<CarController>();
        waypoints = waypointcontainer.waypoints;
        currentWaypoint = 0;

        //At the start of the game, the car controller script is found and the current waypoint is set to 0
    }
    void Update()
    {
        float speed = colliderBL.rpm * colliderBL.radius * 2f * Mathf.PI / 10f;

        //The speed is calculated
        
        if(Vector3.Distance(waypoints[currentWaypoint].position, transform.position ) < waypointRange)
        {
            currentWaypoint++;
            if(currentWaypoint == waypoints.Count) 
            {
                currentWaypoint = 0;
            }
        }

        //If the next waypoint is in range of the car, then the current waypoint increases
        //If it reaches the last waypoint, it is set to 0

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        currentAngle = Vector3.SignedAngle(forward, waypoints[currentWaypoint].position - transform.position, Vector3.up);
        VerticalA = Mathf.Clamp01(MaxAccAngle - Mathf.Abs(speed * 0.01f * currentAngle) / MaxAccAngle);

        //The car Travels in the direction of the next waypoint
        //A speed is calculated by the angle to the next waypoint to prevent the car falling off the side of the map

        if (InsideBreakingBox)
        {
            VerticalA = -0.5f ;
        }

        //If the Car is in a Breaking Box, the Vertical Axis is set to 0
       
        colliderBL.motorTorque = force * VerticalA;
        colliderBR.motorTorque = force * VerticalA;

        colliderFL.steerAngle = currentAngle;
        colliderFR.steerAngle = currentAngle;

        RotateWheel(colliderFL, transformFL);
        RotateWheel(colliderFR, transformFR);
        RotateWheel(colliderBL, transformBL);
        RotateWheel(colliderBR, transformBR);

        //The Force and rotation are applied to the wheels

        Debug.DrawRay(transform.position, waypoints[currentWaypoint].position - transform.position, Color.yellow);

        //This draws a ray from the AI car to the next waypoint to aid in Debugging
    }
    private void RotateWheel(WheelCollider C, Transform T)
    {
        Vector3 position;
        Quaternion rotation; 

        C.GetWorldPose(out position, out rotation);

        T.rotation = rotation;
        T.position = position;

        //This rotates the wheels
    }



}






