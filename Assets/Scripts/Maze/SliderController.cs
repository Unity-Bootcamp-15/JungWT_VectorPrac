using System;
using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    public Action<float> SlideValueChange;  //UI Change Event

    private void Start()
    {
        Slider slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(SlideChange);

        slider.wholeNumbers = true; // Set slider to whole numbers(integer) only
        slider.minValue = 3;
        slider.maxValue = 333;
    }

    void SlideChange(float value)
    {
        if (value % 2 == 0)
            value++;

        SlideValueChange?.Invoke(value);
    }
}
