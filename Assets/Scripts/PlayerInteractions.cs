using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRange = 20f;  // how far you can interact

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressed on " + gameObject.name);

            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactionRange))
            {
                Debug.Log("Hit: " + hit.collider.name);

                // Check for InteractableBox
                InteractableBox box = hit.collider.GetComponent<InteractableBox>();
                if (box != null)
                {
                    Debug.Log("InteractableBox found on " + hit.collider.name);
                    box.Interact(gameObject);
                    return;
                }

                // Check for InteractableHeater
                InteractableHeater heater = hit.collider.GetComponent<InteractableHeater>();
                if (heater != null)
                {
                    Debug.Log("InteractableHeater found on " + hit.collider.name);
                    heater.UseHeater();
                    return;
                }

                Debug.Log("No interactable component on " + hit.collider.name);
            }
            else
            {
                Debug.Log("Raycast hit nothing");
            }
        }
    }
}
