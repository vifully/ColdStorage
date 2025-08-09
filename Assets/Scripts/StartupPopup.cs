using UnityEngine;

public class StartupPopup : MonoBehaviour
{
    public GameObject popupPanel; // Assign your UI Panel here in the Inspector

    void Start()
    {
        // Show popup as soon as game starts
        popupPanel.SetActive(true);

        // Unlock and show cursor so player can click
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Optional: Call this from a "Close" button on your UI
    public void ClosePopup()
    {
        popupPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
