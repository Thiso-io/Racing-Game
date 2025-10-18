using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using UnityEngine.Networking;



public class Registration : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_InputField passwordField;

    public Button submitButton;

    //Input fields and submit button GUI

    public void CallRegister()
    {
        StartCoroutine(Register());
    }

    IEnumerator Register()
    {
        Debug.Log("Username " + nameField.text);
        Debug.Log("Password " + passwordField.text);

        //Outputs the username and password in the console

        WWWForm form = new WWWForm();
        form.AddField("username", nameField.text);
        form.AddField("password", passwordField.text);

        //Takes in the username and password as an input and adds it to a form

        UnityWebRequest www = UnityWebRequest.Post("http://localhost:8888/sqlconnect/register2.php", form);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            if (www.downloadHandler.text.Substring(www.downloadHandler.text.Length - 1) == "0")
            {
            Debug.Log("User created successfully");
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
            else
            {
            Debug.Log("User creation failed. Error #" + www.error);
            Debug.Log(www.downloadHandler.text);
            }

            //If the server takes in the username and password successfully, the next scene is loaded
        }
        else
        {
            Debug.Log("Network error " + www.error);
        }
        
    }

    public void VerifyInputs()
    {
        submitButton.interactable = (nameField.text.Length >= 0 && passwordField.text.Length >= 0);

        //The user must input a password and username before they can register for an account
    }

}
