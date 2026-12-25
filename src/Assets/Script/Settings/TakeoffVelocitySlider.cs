using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TakeoffVelocitySlider : MonoBehaviour
{
    private Text scoreText;
    private Slider CurrentSlider;

    // Use this for initialization
    void Start()
    {
        scoreText = GameObject.Find("TakeoffVelocity").GetComponent<Text>();
        CurrentSlider = GetComponent<Slider>();

        CurrentSlider.SetValueWithoutNotify(Config.TakeoffSpeed*10f);

        scoreText.text = Config.TakeoffSpeed.ToString("0.000");
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Method()
    {
        Config.TakeoffSpeed = CurrentSlider.value*0.1f;
        scoreText.text = Config.TakeoffSpeed.ToString("0.000");
    }
}
