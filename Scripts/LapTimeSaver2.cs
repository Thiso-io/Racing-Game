using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using UnityEngine.Networking;

public class LapTimeSaver2 : MonoBehaviour
{
    public static float BestTime = 6000;

    //The default best time is 6000 seconds

    public TextMeshProUGUI playerDisplay;
    public GameObject LeaderBoardScriptHolder;
    public LeaderboardScript LeaderboardScript;

    public int mapn;

    private void Awake()
    {
        if(DBManager.username == null)
        {   
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
        LeaderboardScript = LeaderBoardScriptHolder.GetComponent<LeaderboardScript>();
    }
    private void Start()
    {
        playerDisplay.text = DBManager.username;
    }
    //At the start of the game, if there is no username then the game runs the login scene

    //Accesses the Leaderboard script at the start of the game

    public void CallSaveData()
    {
        StartCoroutine(SavePlayerData());
    }

    IEnumerator SavePlayerData()
    {
        WWWForm form = new WWWForm();
        form.AddField("username", DBManager.username);
        form.AddField("score", BestTime.ToString());
        form.AddField("mapn", mapn.ToString());

        UnityWebRequest www = UnityWebRequest.Post("http://localhost:8888/sqlconnect/updatetime2.php", form);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            if (www.downloadHandler.text.Substring(www.downloadHandler.text.Length - 1) == "0")
            {
                Debug.Log("Times Updated On Database");
            }
            else
            {
                Debug.Log("Time Update Failed. Error #" + www.downloadHandler.text);
            }

        }
        
    }

    //Saves the player's lap time in seconds in the database
}
