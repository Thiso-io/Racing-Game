using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class ToxicMode : MonoBehaviour
{

    public PostProcessVolume PPVolume;
    private ColorGrading colourGrading;
    private float hueShift = 0f;
    private float hueChangeSpeed = 100f;

    
    // Start is called before the first frame update
    void Start()
    {
        PPVolume = GetComponent<PostProcessVolume>();
        colourGrading = PPVolume.profile.GetSetting<ColorGrading>();
        
    }

    // Update is called once per frame
    void Update()
    {
        hueShift += hueChangeSpeed * Time.deltaTime;
        
        if (hueShift > 180f) hueShift -= 360f;
        if (hueShift < -180f) hueShift += 360f;

        colourGrading.hueShift.value = hueShift;
    }
}
