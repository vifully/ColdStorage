using UnityEngine;

public class InteractableBox : MonoBehaviour
{
    public string itemName = "Key";  // What this box gives

    private bool isCollected = false;

    // This function will be called when the player interacts with the box
    public void Interact(GameObject player)
    {
        if (!isCollected)
        {
            Inventory inventory = player.GetComponent<Inventory>();
            if (inventory != null)
            {
                if (itemName == "Key")
                {
                    inventory.PickUpKey();  // call the method to update inventory and log
                    isCollected = true;     // mark as collected so it doesn't add again
                    Debug.Log("You picked up a key!");
                    gameObject.SetActive(false);  // optionally hide the box after picking up
                }
            }
        }
    }
}
