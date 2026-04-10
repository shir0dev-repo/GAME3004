using UnityEngine;
using UnityEngine.UI;

public class Lab2HPBar : MonoBehaviour
{
    public static Lab2HPBar Instance;
    public Slider hpSlider;

    private void Awake()
    {
        Instance = this;
        hpSlider.maxValue = 5;
        hpSlider.minValue = 0;
        hpSlider.value = 5;
    }

    public void SetValue(float value)
    {
        hpSlider.value = hpSlider.value - value;
    }
}
