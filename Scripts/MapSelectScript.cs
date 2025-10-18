using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapSelectScript : MonoBehaviour
{
    public void GoToMap1()
    {
        SceneManager.LoadScene(4);
    }
    public void GoToMap2()
    {
        SceneManager.LoadScene(5);
    }

}
