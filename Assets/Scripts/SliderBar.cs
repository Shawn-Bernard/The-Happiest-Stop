using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private string sliderString;
    [SerializeField] private string savedValue;
    [SerializeField] private TextMeshProUGUI stringText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stringText ??= GetComponentInChildren<TextMeshProUGUI>();
        slider ??= GetComponent<Slider>();
    }

    private void SetText(float value)
    {
        stringText.text = $"{sliderString} {value:F1}";
        slider.value = value;
    }

    private void OnEnable()
    {
        slider.onValueChanged.AddListener(SetText);
        slider.onValueChanged?.Invoke(PlayerPrefs.GetFloat(savedValue, slider.value));

    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(SetText);
    }
}
