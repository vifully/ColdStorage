using UnityEngine;
using UnityEngine.UI;  // For UI elements

public class ClickManager : MonoBehaviour
{
    public Camera playerCamera;  // Drag your player camera here in inspector
    public float maxDistance = 5f; // Max distance to click/interact with objects

    public Text messageText; // UI Text element to display messages

    private void Start()
    {
        // Hide message at start
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button click
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance))
            {
                if (hit.collider.CompareTag("Clickable"))
                {
                    // Trigger event
                    OnBoxClicked();
                }
            }
        }
    }

    void OnBoxClicked()
    {
        if (messageText != null)
        {
            messageText.text = "You have received a key!";
            messageText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), 3f); // Hide message after 3 seconds
        }

        // You can add other logic here, e.g. add key to inventory
        Debug.Log("Box clicked - key received!");
    }

    void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }
}
