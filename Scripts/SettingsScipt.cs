using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;

public class SettingsScipt : MonoBehaviour
{
    public Toggle ColourBlindToggle;
    public Toggle SettingsMenuToggle;
    public Toggle LeaderBoardMenuToggle;

    public Button Protanopia;
    public Button Deuteranopia;
    public Button Tritanopia;

    public GameObject Image;

    public  PostProcessVolume PPVolume;
    private ColorGrading colourGrading;

    void Start()
    {
        PPVolume = GetComponent<PostProcessVolume>();
        colourGrading = PPVolume.profile.GetSetting<ColorGrading>();

        //The colour grading and post process volume are accessed at the start of the game
    }

    void Update()
    {
        if(ColourBlindToggle.isOn)
        {
            Protanopia.interactable = true;
            Deuteranopia.interactable = true;
            Tritanopia.interactable = true;
        }
        else
        {
            Protanopia.interactable = false;
            Deuteranopia.interactable = false;
            Tritanopia.interactable = false;
            DeActivateColourBlindMode();
        }

        //When the colour blind button is pressed the colour blind mode can be selected

        if(SettingsMenuToggle.isOn)
        {
            Image.SetActive(false);
        }
        else
        {
            Image.SetActive(true);
        }

        //The image is made active when the toggle is pressed
    }
    public void ActivateProtanopiaMode()
    {
        colourGrading.hueShift.value = -50f; 
        colourGrading.saturation.value = -50f; 
        colourGrading.contrast.value = 10f;
    }
    public void ActivateDeuteranopiaMode()
    {
        colourGrading.hueShift.value = -25f; 
        colourGrading.saturation.value = -40f; 
        colourGrading.contrast.value = 8f;
    }
    public void ActivateTritanopiaMode()
    {
        colourGrading.hueShift.value = 180f; 
        colourGrading.saturation.value = -30f; 
        colourGrading.contrast.value = 5f;
    }

    //Colour adjustments based on the effect of different colourblindess types

    public void DeActivateColourBlindMode()
    {
        colourGrading.hueShift.value = 0f; 
        colourGrading.saturation.value = 0f; 
        colourGrading.contrast.value = 0f;
    }

    //Resets all colour adjustments
}
