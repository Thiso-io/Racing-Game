using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; //this is unity's text mesh pro system to handle text GUI


public class LapTimeManager : MonoBehaviour
{
    public static int MinuteCount;
    public static int SecondCount;
    public static float MilliCount;
    public static float TimeElapsed;

    public static string MilliDisplay;

    // Variables to store the amount of time passed

    public TextMeshProUGUI MinuteBox;
    public TextMeshProUGUI SecondBox;
    public TextMeshProUGUI MilliBox;
    public TextMeshProUGUI PositionBox;
    public TextMeshProUGUI LapBox;

    // The text GUI boxes that need to be modified

    public List<Vector3> RacerPositions = new List<Vector3>();

    public GameObject Racers;

    public Transform FinishLine;

    private float HalfWayAngle = 1.3f;

    //The angle for half a lap
    private float HalfWayDistance = 400f;

    //The distance for half a lap

    private List<float> Distances = new List<float>();

  
    
    void Start()
    {
        foreach (Transform child in Racers.transform)
        {
            RacerPositions.Add(child.gameObject.transform.position);
        }

        //Add each racer location to the list
    }

    void Update()
    {
        
        List <(int RacerN, float Distance)> RacerDistances = new List<(int, float)>();
        for (int i = 0; i < RacerPositions.Count; i++)
        {
            RacerPositions[i] = Racers.transform.GetChild(i).gameObject.transform.position;
            Vector3 Difference = (RacerPositions[i] - FinishLine.position);
            Difference.y = 0;
            float Distance = Difference.magnitude; 
            
            // finds the distance between the each racer and the start point

            float angle = Mathf.Atan2(
            RacerPositions[i].x - FinishLine.position.x,
            RacerPositions[i].z - FinishLine.position.z);
            if (angle > HalfWayAngle)
            {
                Distance = (2 * HalfWayDistance) - Distance ; 
            }
            // calculates the distance between the car and the start point

            RacerDistances.Add((i, Distance));
        }

        RacerDistances = MergeSort(RacerDistances);

        //Merge sort the distance list

        int PlayerPos = RacerDistances.FindIndex(r => r.RacerN == 0) + 1;

        //Find the index of the racer in the list and add 1

        PositionBox.GetComponent<TextMeshProUGUI>().text = PlayerPos.ToString() + CardinalConverter(PlayerPos);

        //Display the player's position in the race

        int LapsCompleted = LapComplete.LapsCompleted;
        LapBox.GetComponent<TextMeshProUGUI>().text = LapsCompleted.ToString();

        //Display the number of laps completed by the player

        TimeElapsed += Time.deltaTime;

        MilliCount += Time.deltaTime * 10;

        MilliDisplay = MilliCount.ToString("F0");
        MilliBox.GetComponent<TextMeshProUGUI>().text = "" + MilliDisplay;
        
        //Adds the appropriate amount of time, converts it to a string and modifies the text box to display the correct milliseconds

        if(TimeElapsed >= 5940)
        {
            Debug.Log("DNF , time over 99 minutes");
        }
        if (MilliCount >= 10)
        {
            MilliCount = 0;
            SecondCount++;
        } 
        if (SecondCount <= 9)
        {
           SecondBox.GetComponent<TextMeshProUGUI>().text= "0" + SecondCount + ".";
        }
        else
        {
           SecondBox.GetComponent<TextMeshProUGUI>().text= "" +   SecondCount + ".";
        }
        if (SecondCount == 60)
        {
            SecondCount = 0;
            MinuteCount++;
        }
        if (MinuteCount <= 9)
        {
           MinuteBox.GetComponent<TextMeshProUGUI>().text= "0" + MinuteCount + ".";
        }
        else
        {
            MinuteBox.GetComponent<TextMeshProUGUI>().text= "" +  MinuteCount + ":";
        }

        //The selection statements modify the second and minute section of the timer according to the milliseconds
        
    }

    static List<(int RacerN, float Distance)> MergeSort(List<(int, float)> UnsortedList)
        {
            if(UnsortedList.Count <= 1) 
            {   
                return UnsortedList;
            }
            //base case - list already sorted 

            int Midpoint = UnsortedList.Count/2;
            List<(int, float)> Left = UnsortedList.GetRange(0, Midpoint);
            List<(int, float)> Right = UnsortedList.GetRange(Midpoint, UnsortedList.Count - Midpoint);

            //Find Midpoint, Split list into 2 half lists

            Left = MergeSort(Left);
            Right = MergeSort(Right);

            //Use recursion to split both halves

            return (MergeList(Left, Right));

            //Merge the split lists and sort them then return the sorted list
        }
    static List<(int RacerN, float Distance)> MergeList(List<(int,float)> Left, List<(int, float)> Right)
    {
        List<(int, float)> SortedList = new List<(int, float)>();

        //Creates a list to store the sorted list

        int i = 0;
        int j = 0;

        while (i < Left.Count && j < Right.Count)
        {
            if(Left[i].Item2 >= Right[j].Item2)
            {
                SortedList.Add(Left[i++]);
            }
            else
            {
                SortedList.Add(Right[j++]);
            }
        }

        //Merge the elements in the correct order

        SortedList.AddRange(Left.GetRange(i, Left.Count - i));
        SortedList.AddRange(Right.GetRange(j, Right.Count - j));

        return (SortedList);
    }

    string CardinalConverter(int PlayerPosition)
    {
        string PlayerPosString = PlayerPosition.ToString();

        if (PlayerPosString == "11")
        {
            return("th");
        }
        else if (PlayerPosString == "12")
        {
            return("th");
        }
        else if (PlayerPosString == "13")
        {
            return("th");
        }
        else if(PlayerPosString[^1] == '1')
        {
            return("st");
        }
        else if (PlayerPosString[^1] == '2')
        {
            return("nd");
        }
        else if (PlayerPosString[^1] == '3')
        {
            return("rd");
        }
        
        else
        {
            return("th");
        }

        //Gives the Position the correct cardinal ending

    }
}


