using UnityEngine;
using UnityEngine.UI;  // For UI elements

public class ClickManager : MonoBehaviour
{
    public Camera playerCamera;  
    public float maxDistance = 5f;

    public Text messageText; 

    private void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance))
            {
                if (hit.collider.CompareTag("Clickable"))
                {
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
            Invoke(nameof(HideMessage), 3f);
        }

    }

    void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }
}
