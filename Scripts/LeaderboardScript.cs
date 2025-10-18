using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Linq;

public class LeaderboardScript : MonoBehaviour
{
    public Toggle LeaderBoardMenuToggle;
    public Toggle SettingsMenuToggle;
    public GameObject Image;
    public TextMeshProUGUI LeaderboardUsernames;
    public TextMeshProUGUI LeaderboardTimes;
    public int mapn;

    void Start()
    {
        RefreshScores();
    }

    //The leaderboard is refreshed at the start of the game

    public void RefreshScores()
    {
        StartCoroutine(GetScores());
    }

    //This function calls the Getscores coroutine

    void Update()
    {
        if(LeaderBoardMenuToggle.isOn)
        {
            Image.SetActive(false);
        }
        else
        {
            Image.SetActive(true);
        }
        
    }

    //The leaderboard can be toggled open/closed

    public IEnumerator GetScores()
    {
        LinkedList LeaderboardLinkedList = new LinkedList();
        WWWForm form = new WWWForm();
        form.AddField("mapn", mapn);

        UnityWebRequest www = UnityWebRequest.Post("http://localhost:8888/sqlconnect/timesave2.php", form);
        yield return www.SendWebRequest();


        if (www.result == UnityWebRequest.Result.Success)
        {
            string Array = www.downloadHandler.text;
            List<string> UsersAndScoresList = ArrayConverter(Array);

            //The json array is retreived from the server and converted into a c sharp list

            LeaderboardUsernames.text = "";
            LeaderboardTimes.text = "";

            string ActualUsername;
            string ActualTime;


            for (int j = 0; j < UsersAndScoresList.Count - 1; j+=4)
            {
                string username = UsersAndScoresList[j + 1];
                string time = UsersAndScoresList[j + 3];
                LeaderboardLinkedList.AddPlayer(username,float.Parse(time));
            }

            //The Player's username and score is retrieved from the database then added to the leaderboard
           
            LeaderboardLinkedList.OutputLinkedListLeaderboard(LeaderboardUsernames, LeaderboardTimes, this);
        }
        else
        {
            Debug.Log("WebRequest Failed");
        }

    }
    List<string> ArrayConverter(string JSONarray)
    {
        List<string> UsersAndScoresList = new List<string> {};

        bool InsideTags = false;
        int TagCount = 0;
        string word = "";

        foreach (char character in JSONarray)
        {
            if(character == '"')
            {
                InsideTags = !InsideTags;
                TagCount++;
            }
            else if(InsideTags)
            {
                word += character;
            }
            if(TagCount == 2)
            {
                UsersAndScoresList.Add(word);
                TagCount = 0; 
                word = "";
            }
        }

        //The JSON array is converted into a c sharp list by adding everything inside quotation marks to a list

        return UsersAndScoresList;

    }
    public string ConvertSecondsToTimeString(string time)
    {
        int seconds = int.Parse(time);
        int minutes = 0;

        string secstring;
        string minstring;

        string laptime;
        
        if (seconds > 60)
        {
            minutes = seconds/60;
            seconds = seconds % 60;
        }
        if (minutes < 10)
        {
            minstring = "0" + minutes.ToString();
        }
        else
        {
            minstring = minutes.ToString();
        }
        if(seconds < 10)
        {
            secstring = "0" + seconds.ToString();
        }
        else
        {
            secstring = seconds.ToString();
        }

        //Sets the minutes to the integer of the total seconds divided by 60
        //Sets the seconds to the remainder of the total seconds divided by 60

        laptime = minstring + ":" + secstring;

        //Formats the laptime 

        return laptime;
    }

}

class Node
{
    public string Username;
    public float LapTime;
    public Node NextNode;

    public Node(string username, float laptime)
    {
        Username = username;
        LapTime = laptime;
        NextNode = null;
    }

    //A node in the linked list
}
class LinkedList
{
    private Node head;

    public void AddPlayer(string username, float laptime)
    {
        Node newNode = new Node(username, laptime);
        if(laptime == 0)
        {
            newNode.LapTime = 6000;
        }
        if (head == null || newNode.LapTime < head.LapTime)
        {
            newNode.NextNode = head;
            head = newNode;
        }
        else
        {
            Node current = head;
            while (current.NextNode != null && current.NextNode.LapTime < newNode.LapTime)
            {
                current = current.NextNode;
            }
            newNode.NextNode = current.NextNode;
            current.NextNode = newNode;
        }
        //When a player is added, they are placed in the correct position in the linked list
    }

    public void OutputLinkedListLeaderboard(TextMeshProUGUI UsernamesText, TextMeshProUGUI TimesText, LeaderboardScript LBscript)
    {
        
        Node current = head;
        while (current != null)
        {

            UsernamesText.text += current.Username + "\n";

            if(current.LapTime != 6000)
            {
                TimesText.text += LBscript.ConvertSecondsToTimeString(current.LapTime.ToString()) + "\n";
            }
            else
            {
                TimesText.text += "DNF \n";
            }

            current = current.NextNode;
        }
        //Go through each node in the linked list and add the time and username to the leaderboard
    }

}





