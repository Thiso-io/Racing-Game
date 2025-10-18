using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class WebTest : MonoBehaviour
{
    // Start is called before the first frame update
    IEnumerator Start()
    {

        UnityWebRequest request = UnityWebRequest.Get("http://localhost:8888/sqlconnect/webtest.php");
        yield return request.SendWebRequest();
        Debug.Log(request.downloadHandler.text);
        
    }



 
}