using UnityEngine;
using TMPro; 

public class TemperatureNumberUI : MonoBehaviour
{
    public TextMeshProUGUI temperatureText; 
    public PlayerTemperature playerTemperature; 

    void Update()
    {
        if (playerTemperature != null && temperatureText != null)
        {
            temperatureText.text = "temp: " + playerTemperature.currentTemperature.ToString("F2");

        }
    }
}
