using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Countdown : MonoBehaviour
{
    public GameObject CountDown;
    public AudioSource GetReady;
    public AudioSource GoAudio;
    public GameObject LapTimer;
    public GameObject Car;
    public GameObject GhostCar;

    void Start()
    {
        StartCoroutine(CountStart());
    }

    IEnumerator CountStart()
    {
        yield return new WaitForSeconds (0.5f);
        CountDown.GetComponent<TextMeshProUGUI>().text = "3";
        GetReady.Play();
        CountDown.SetActive(true);
        yield return new WaitForSeconds (1);
        CountDown.SetActive(false);
        CountDown.GetComponent<TextMeshProUGUI>().text = "2";
        GetReady.Play();
        CountDown.SetActive(true);
        yield return new WaitForSeconds (1);
        CountDown.SetActive(false);
        CountDown.GetComponent<TextMeshProUGUI>().text = "1";
        GetReady.Play();
        CountDown.SetActive(true);
        yield return new WaitForSeconds (1);
        CountDown.SetActive(false);
        GoAudio.Play();

        LapTimer.SetActive(true);
        
        Car.GetComponent<LatestCarScript>().enabled = true;
        GhostCar.GetComponent<AINodeTraversal>().enabled = true;

        //Displays the countdown 3, 2, 1 then unlocks the cars movement 
    }
}


    
