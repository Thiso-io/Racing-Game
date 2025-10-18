using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AINodeTraversal : MonoBehaviour
{
    public Transform transformFL;
    public  Transform transformFR;
    public  Transform transformBL;
    public Transform transformBR;

    public WheelCollider colliderFL;
    public WheelCollider colliderFR;
    public  WheelCollider colliderBL;
    public WheelCollider colliderBR;

    public GameObject Waypoints;

    int NodeSearchRange = 50; //The Max distance from a node to add a edge betwen it and an adjecent node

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
    public List<Vector3> path;
    


    public class GraphNode
    {
        public Vector3 WaypointLocation;
        public List<GraphNode> ConnectedNodes;

        public GraphNode(Vector3 WaypointLocation)
        {
            this.WaypointLocation = WaypointLocation;
            ConnectedNodes = new List<GraphNode>();
        }
    }
    //The definition of a Node using OOP - contains a location and a list of connected nodes
    public List<GraphNode> nodes; 

    void Start()
    {
        nodes = new List<GraphNode>();

        foreach (Transform child in Waypoints.transform)
        {
            AddNewNode(child.position);
        }

        if(nodes.Count > 1)
        {
            AddAllEdges();
        }
        else
        {
            Debug.LogError("Not enough");
        }

        GraphNode start = (nodes[0]);
        GraphNode end = nodes[nodes.Count - 1];

        //Debug.Log(start.WaypointLocation);
        //Debug.Log(end.WaypointLocation);

        path = Pathfind(start, end);
        //Debug.Log("All Nodes in Graph:");
        foreach (GraphNode node in nodes)
        {
            //Debug.Log($"Node at {node.WaypointLocation}, Connected to: {node.ConnectedNodes.Count} nodes");
        }
        currentWaypoint = 0;

        Debug.Log(path.Count);
    }

    void Update()
    {
        if(path.Count == 0)
        {
            return;
        }

        float speed = colliderBL.rpm * colliderBL.radius * 2f * Mathf.PI / 10f;
        //The speed is calculated

        if(Vector3.Distance(path[currentWaypoint], transform.position) < waypointRange)
        {
            currentWaypoint++;
            if(currentWaypoint == path.Count) 
            {
                currentWaypoint = 0;
            }
        }
        //If the next waypoint is in range of the car, then the current waypoint increases
        //If it reaches the last waypoint, it is set to 0

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        currentAngle = Vector3.SignedAngle(forward, path[currentWaypoint] - transform.position, Vector3.up);
        if (speed < MaxSpeed)
        {
            VerticalA = Mathf.Clamp01(MaxAccAngle - Mathf.Abs(speed * 0.01f * currentAngle) / MaxAccAngle);
        }
        else
        {
            VerticalA = 0;
        }
        
        //The car Travels in the direction of the next waypoint
        //A speed is calculated by the angle to the next waypoint to prevent the car falling off the side of the map

        colliderBL.motorTorque = force * VerticalA;
        colliderBR.motorTorque = force * VerticalA;

        colliderFL.steerAngle = currentAngle;
        colliderFR.steerAngle = currentAngle;

        RotateWheel(colliderFL, transformFL);
        RotateWheel(colliderFR, transformFR);
        RotateWheel(colliderBL, transformBL);
        RotateWheel(colliderBR, transformBR);

        Debug.DrawRay(transform.position, path[currentWaypoint] - transform.position, Color.yellow);

    }
    
    public void AddNewNode(Vector3 WaypointLocation)
    {
        nodes.Add(new GraphNode(WaypointLocation));
    }

    //At the start of the game, create new nodes using the locations of each of the objects in the waypoints container

    public void AddAllEdges()
    {
        float distance = 0;

        for(int i = 0; i < nodes.Count; i++)
        {
            for(int j = i+1; j < nodes.Count; j++)
            {
                Vector3 V1 = nodes[i].WaypointLocation;
                Vector3 V2 = nodes[j].WaypointLocation;

                distance = Vector3.Distance(nodes[i].WaypointLocation, nodes[j].WaypointLocation);

                //Debug.Log($"Checking Node {i} ({nodes[i].WaypointLocation}) to Node {j} ({nodes[j].WaypointLocation}) - Distance: {Distance}");


                //Distance = Mathf.Sqrt(Mathf.Pow(V2.x - V1.x, 2) + Mathf.Pow(V2.y - V1.y, 2) + Mathf.Pow(V2.z - V1.z, 2));
                //This finds the distance between nodes using 3D pythagoras
                
                if(distance > 0 && distance <= NodeSearchRange)
                {
                    nodes[i].ConnectedNodes.Add(nodes[j]);
                    nodes[j].ConnectedNodes.Add(nodes[i]);
                    //Connects a node if it is in range of another node

                    Debug.Log($"Connecting Node {i} ({nodes[i].WaypointLocation}) <--> Node {j} ({nodes[j].WaypointLocation})");
                }
            }
        }
        
    }
    
    public List<Vector3> Pathfind(GraphNode StartNode, GraphNode EndNode)
    {
        Queue<GraphNode> NodeQ = new Queue<GraphNode>();
        //A Queue for the BFS traversal

        Dictionary<GraphNode, GraphNode> visited = new Dictionary<GraphNode, GraphNode>();
        //A Dictionary to store visited nodes and their parent nodes

        NodeQ.Enqueue(StartNode);
        visited[StartNode] = null;
        //Start the traversal from the start node which is marked as being visited with no parents

        while (NodeQ.Count > 0)
        {
            GraphNode current = NodeQ.Dequeue();

            if(current == EndNode)
            {
                break;
            }

            //Remove the front node from the queue and if the last node has been visited, stop the search

            foreach (GraphNode NeighbourNode in current.ConnectedNodes)
            {
                if(visited.ContainsKey(NeighbourNode) == false)
                {
                    NodeQ.Enqueue(NeighbourNode);
                    visited[NeighbourNode] = current;
                }
            }
            //If a node has not been visited, then add it to the queue and store its parent node
            
        }

        List<Vector3> path = new List<Vector3>();
        GraphNode step = EndNode;
        if(visited.ContainsKey(EndNode) == false)
        {
            Debug.Log("No valid path found");
            return path;
        }

        while (step != null)
        {
            path.Insert(0, step.WaypointLocation);
            if(visited.ContainsKey(step))
            {
                step = visited[step];
            }
            else
            {
                step = null;
            }
        }
        Debug.Log("Calculated Path: ");
        foreach (Vector3 point in path)
        {
            Debug.Log("Waypoint: " + point);
        }

        //Keep adding parent nodes until we reach the start node

        return (path);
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



