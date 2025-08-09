using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRange = 20f;  

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("e pressed on " + gameObject.name);

            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactionRange))
            {
                Debug.Log("Hit: " + hit.collider.name);

                // Check for InteractableBox
                InteractableBox box = hit.collider.GetComponent<InteractableBox>();
                if (box != null)
                {
                    Debug.Log("iteractableBox found on " + hit.collider.name);
                    box.Interact(gameObject);
                    return;
                }

                
                InteractableHeater heater = hit.collider.GetComponent<InteractableHeater>();
                if (heater != null)
                {
                    Debug.Log("interactableHeater found on " + hit.collider.name);
                    heater.UseHeater();
                    return;
                }

                Debug.Log("no interactable component on " + hit.collider.name);
            }
            else
            {
                Debug.Log("no hit detected");
            }
        }
    }
}
