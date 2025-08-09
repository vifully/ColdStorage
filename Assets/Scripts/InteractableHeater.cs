using UnityEngine;
using System.Collections;

public class InteractableHeater : MonoBehaviour
{
    public PlayerTemperature playerTemperature; 
    public Inventory playerInventory;           
    public PickupMessageUI pickupMessageUI;    

    public float heatAmountPerSecond = 20f;
    public float heatingDuration = 2f;         
    public float cooldownDuration = 10f;       
    private bool isHeating = false;
    private bool canUse = true;

    public void UseHeater()
    {
        if (!canUse)
        {
            Debug.Log("heater is cooling down, wait...");
            if (pickupMessageUI != null)
                pickupMessageUI.ShowMessage("heater is cooling down, please wait.");
            return;
        }

        if (playerInventory != null && playerInventory.hasKey)
        {
            Debug.Log("heater activated. warming up...");
            if (pickupMessageUI != null)
                pickupMessageUI.ShowMessage("heater turned on. You feel warmer!");
            StartCoroutine(HeatCycle());
        }
        else
        {
            Debug.Log("you need a key to use the heater.");
            if (pickupMessageUI != null)
                pickupMessageUI.ShowMessage("you need a key to use this heater.");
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
