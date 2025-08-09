using UnityEngine;

public class PlayerTemperature : MonoBehaviour
{
    public float maxTemperature = 98.6f;
    public float currentTemperature;

    void Start()
    {
        currentTemperature = maxTemperature;
    }

    void Update()
    {
        // Decrease 0.025 per second (which is 0.1 every 4 seconds)
        currentTemperature -= 0.025f * Time.deltaTime;
        currentTemperature = Mathf.Clamp(currentTemperature, 0f, maxTemperature);
    }
}