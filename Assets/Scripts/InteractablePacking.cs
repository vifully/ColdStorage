using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractableTeleport : MonoBehaviour
{
    public float interactionRange = 20f;  
    public Transform playerTransform;     

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Vector3.Distance(playerTransform.position, transform.position) <= interactionRange)
            {
                SceneManager.LoadScene("PackingScene");
            }
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            SceneManager.LoadScene("MainScene");
        }
    }
}
