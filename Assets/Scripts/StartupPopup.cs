using UnityEngine;

public class StartupPopup : MonoBehaviour
{
    public GameObject popupPanel; 

    void Start()
    {

        popupPanel.SetActive(true);


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void ClosePopup()
    {
        popupPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
