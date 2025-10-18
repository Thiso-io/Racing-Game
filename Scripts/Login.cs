using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using UnityEngine.Networking;

public class Login : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_InputField passwordField;

    public Button submitButton;

    //The name and password input fields with the submit button

    public void CallLogin()
    {
        StartCoroutine(LoginPlayer());
    }

    //When the login button is pressed the login menu opens

    IEnumerator LoginPlayer()
    {
        WWWForm form = new WWWForm();
        form.AddField("username", nameField.text);
        form.AddField("password", passwordField.text);
        UnityWebRequest www = UnityWebRequest.Post("http://localhost:8888/sqlconnect/Login2.php", form);
        yield return www.SendWebRequest();

        //Creates a form and adds a username and password box, then sends a request to access the database

        if (www.result == UnityWebRequest.Result.Success)
        {
            
            if (www.downloadHandler.text.Substring(www.downloadHandler.text.Length - 1) == "0")
            {
                DBManager.username = nameField.text;
                
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);

                //If there is no error, the username and score are retrieved from the database

            }
            else
            {
                Debug.Log("user login failed. Error #" + www.downloadHandler.text);

                //If an error occurs, the error from the database is printed in the console
            }
        }
    }

    public void VerifyInputs()
    {
        submitButton.interactable = (nameField.text.Length > 0 && passwordField.text.Length > 0);
        //Only allows the user to press login when they have put something in both input boxes
    }
}
