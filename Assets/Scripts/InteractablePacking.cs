using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractableTeleport : MonoBehaviour
{
    public float interactionRange = 20f;  // How close player needs to be
    public Transform playerTransform;     // Assign in inspector or find in code

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Check distance between player and this object
            if (Vector3.Distance(playerTransform.position, transform.position) <= interactionRange)
            {
                Debug.Log("Interacted! Loading PackingScene...");
                SceneManager.LoadScene("PackingScene");
            }
        }
    }
}
