using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPointContainer : MonoBehaviour
{
    public List<Transform> waypoints;

    void Awake()
    {
        foreach(Transform transform in gameObject.GetComponentsInChildren<Transform>())
        {
            waypoints.Add(transform);
        }
        waypoints.Remove(waypoints[0]);
    }
}
