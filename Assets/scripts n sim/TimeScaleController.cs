using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeScaleController : MonoBehaviour
{
    [Header("Referanslar")]
    public Slider timeSlider;
    public TMP_Text timeLabel;
    public NBodySimulation simulation; // 🌍 simülasyon bağlantısı

    [Header("Zaman Ayarları")]
    [Range(0.1f, 20f)] public float maxTimeScale = 5f;
    public float defaultValue = 1f;

    void Start()
    {
        if (timeSlider)
        {
            timeSlider.minValue = 0.1f;
            timeSlider.maxValue = maxTimeScale;
            timeSlider.value = defaultValue;
            timeSlider.onValueChanged.AddListener(OnSliderChanged);
        }

        ApplyTimeScale(defaultValue);
    }

    void OnSliderChanged(float value)
    {
        ApplyTimeScale(value);
    }

    void ApplyTimeScale(float value)
    {
        // Unity zamanını sabit tut
        Time.timeScale = 1f;

        // NBody simülasyonuna çarpan uygula
        if (simulation != null)
            simulation.timeScaleMultiplier = value;

        if (timeLabel)
            timeLabel.text = $"Zaman Hızı: {value:0.0}x";
    }

    void OnEnable()
    {
        if (timeSlider)
        {
            timeSlider.minValue = 0.1f;
            timeSlider.maxValue = maxTimeScale;
            timeSlider.value = defaultValue;
        }

        ApplyTimeScale(defaultValue);
    }
}
