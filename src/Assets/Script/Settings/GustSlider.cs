using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GustSlider : MonoBehaviour
{
    private Text scoreText;
    private Slider CurrentSlider;
    private float displayedValue;

    void Start()
    {
        scoreText = GameObject.Find("Gust").GetComponent<Text>();
        CurrentSlider = GetComponent<Slider>();
        Refresh();
    }

    void Update()
    {
        if (displayedValue != Config.WindSpeed)
            Refresh();
    }

    public void Method()
    {
        Config.WindSpeed = CurrentSlider.value * 0.1f;
        Refresh();
    }

    private void Refresh()
    {
        displayedValue = Config.WindSpeed;
        CurrentSlider.SetValueWithoutNotify(Config.WindSpeed * 10f);
        scoreText.text = Config.WindSpeed.ToString("0.000");
    }
}
