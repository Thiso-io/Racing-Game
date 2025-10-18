using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LapComplete : MonoBehaviour
{
    public static int LapsCompleted = 0;
    public GameObject LapCompleteTrig;
    public GameObject HalfLapTrig;

    public TextMeshProUGUI MinuteDisplay;
    public TextMeshProUGUI SecondDisplay;
    public TextMeshProUGUI MilliDisplay;

    public TextMeshProUGUI LapTimeBox;

    public GameObject LapTimeSaverCanvas;

    private LapTimeSaver2 LapTimeSaver2;
    public GameObject LeaderboardScriptHolder;

    private LeaderboardScript LeaderboardScript;

    private List<float> LapTimes = new List<float>(); 

    //Variables associated with the lap time GUI

    void Start()
    {
        LapTimeSaver2 = LapTimeSaverCanvas.GetComponent<LapTimeSaver2>();
        LeaderboardScript = LeaderboardScriptHolder.GetComponent<LeaderboardScript>();
    }
    //At the start of the game, the LapTimeSaver Script is found

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LapsCompleted++;

            if (LapTimeManager.TimeElapsed < LapTimeSaver.BestTime)
            {
                LapTimeSaver2.BestTime = LapTimeManager.TimeElapsed;
                LapTimeSaver2.CallSaveData();

                LeaderboardScript.RefreshScores();

                //The leaderboard is refreshed when the car finishes a lap
                
                if(LapTimeManager.SecondCount <= 9)
                {
                    SecondDisplay.GetComponent<TextMeshProUGUI>().text = "0" + LapTimeManager.SecondCount + ".";
                }
                else
                {
                    SecondDisplay.GetComponent<TextMeshProUGUI>().text = "" + LapTimeManager.SecondCount + ".";
                }
                if(LapTimeManager.MinuteCount <= 9)
                {
                    MinuteDisplay.GetComponent<TextMeshProUGUI>().text = "0" + LapTimeManager.MinuteCount + ".";
                }
                else
                {
                    MinuteDisplay.GetComponent<TextMeshProUGUI>().text = "" + LapTimeManager.MinuteCount + ".";
                }

                MilliDisplay.GetComponent<TextMeshProUGUI>().text = "" + LapTimeManager.MilliCount;
            }

            //When the player goes through the lap complete trigger,the current time is displayed if it is fastest lap time

            LapTimeManager.TimeElapsed = 0;
            LapTimeManager.MinuteCount = 0;
            LapTimeManager.SecondCount = 0;
            LapTimeManager.MilliCount = 0;

            //then the lap time is set to 0 for the next lap

            HalfLapTrig.SetActive(true);
            LapCompleteTrig.SetActive(false);
        }
    }
}
