using UnityEngine;
using System.Collections;

public class InteractableHeater : MonoBehaviour
{
    public PlayerTemperature playerTemperature; // player's temp script
    public Inventory playerInventory;           // player's inventory

    public float heatAmountPerSecond = 20f;
    public float heatingDuration = 2f;          // seconds heater stays on
    public float cooldownDuration = 10f;        // seconds before heater can be used again

    private bool isHeating = false;
    private bool canUse = true;

    public void UseHeater()
    {
        if (!canUse)
        {
            Debug.Log("Heater is cooling down, wait...");
            return;
        }

        if (playerInventory.hasKey)
        {
            Debug.Log("Heater activated. Warming up...");
            StartCoroutine(HeatCycle());
        }
        else
        {
            Debug.Log("You need a key to use the heater.");
        }
    }

    private IEnumerator HeatCycle()
    {
        canUse = false;
        isHeating = true;
        float timer = 0f;

        while (timer < heatingDuration)
        {
            playerTemperature.currentTemperature += heatAmountPerSecond * Time.deltaTime;
            playerTemperature.currentTemperature = Mathf.Clamp(playerTemperature.currentTemperature, 0, playerTemperature.maxTemperature);
            timer += Time.deltaTime;
            yield return null;
        }

        isHeating = false;
        Debug.Log("Heater stopped heating. Cooling down...");

        yield return new WaitForSeconds(cooldownDuration);

        canUse = true;
        Debug.Log("Heater ready to use again.");
    }
}
