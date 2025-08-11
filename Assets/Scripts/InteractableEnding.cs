using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractableTeleport1 : MonoBehaviour
{
    public float interactionRange = 20f;
    public Transform playerTransform;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Vector3.Distance(playerTransform.position, transform.position) <= interactionRange)
            {
                Debug.Log("Interacted! Loading Ending...");
                SceneManager.LoadScene("EndScene");
            }
        }
    }
}

