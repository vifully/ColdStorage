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
        currentTemperature -= 2f * Time.deltaTime;
        currentTemperature = Mathf.Clamp(currentTemperature, 0f, maxTemperature);
    }
}