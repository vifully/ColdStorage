using UnityEngine;

public class InteractableBox : MonoBehaviour
{
    public string itemName = "Key";  // What this box gives
    public PickupMessageUI pickupMessageUI;  // Assign in Inspector

    private bool isCollected = false;

    public void Interact(GameObject player)
    {
        if (!isCollected)
        {
            Inventory inventory = player.GetComponent<Inventory>();
            if (inventory != null)
            {
                if (itemName == "Key")
                {
                    inventory.PickUpKey();
                    isCollected = true;
                    gameObject.SetActive(false);  

                    
                    if (pickupMessageUI != null)
                    {
                        pickupMessageUI.ShowMessage("you found a key!");
                    }
                    else
                    {
                        Debug.LogWarning("not assigned in InteractableBox");
                    }
                }
            }
        }
    }
}
