using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundVolumeController : MonoBehaviour
{
    [SerializeField]private Text scoreText;
    private Slider CurrentSlider;
    // Start is called before the first frame update
    void Start()
    {
        CurrentSlider = GetComponent<Slider>();

        CurrentSlider.SetValueWithoutNotify(Config.AudioVolume);
        scoreText.text = CurrentSlider.value.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Method()
    {
        scoreText.text = CurrentSlider.value.ToString();
        Config.AudioVolume = CurrentSlider.value;
    }
}
