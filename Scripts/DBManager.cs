using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DBManager : MonoBehaviour
{
    public static string username;
    public static int score;

    public static bool LoggedIn {get {return username != null; }} 

    public void Update()
    {
        if(DBManager.username == null)
        {   
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }

    public void LogOut()
    {
        username = null; 
        Debug.Log("Logged Out");
    }
    public void LoadMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    //This stores the logged in username and sets the username to null when the user is logged out 

}
