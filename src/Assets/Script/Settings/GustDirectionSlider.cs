using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GustDirectionSlider : MonoBehaviour
{
    private Text scoreText;
    private Slider CurrentSlider;
    private float displayedValue;

    void Start()
    {
        scoreText = GameObject.Find("GustDirection").GetComponent<Text>();
        CurrentSlider = GetComponent<Slider>();
        Refresh();
    }

    void Update()
    {
        if (displayedValue != Config.WindDirection)
            Refresh();
    }

    public void Method()
    {
        Config.WindDirection = CurrentSlider.value * 15f;
        Refresh();
    }

    private void Refresh()
    {
        displayedValue = Config.WindDirection;
        CurrentSlider.SetValueWithoutNotify(Config.WindDirection / 15f);
        string DirectionText = "";
        if (Config.WindDirection > 0)
        {
          DirectionText = "R ";
        }
        else if (Config.WindDirection < 0)
        {
          DirectionText = "L ";
        }
        scoreText.text = DirectionText + Mathf.Abs(Config.WindDirection).ToString("0");
    }
}
