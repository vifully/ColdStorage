using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform playerTransform;
    public Transform cameraTransform;
    public Animator animator;

    private float playerSpeed;
    private float normalHeight;



    void Start()
    {
        playerSpeed = 25f;
        normalHeight = 0f;
        playerTransform.position = new Vector3(75f, normalHeight, -12f);
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * v + right * h).normalized;

        playerTransform.position += moveDirection * playerSpeed * Time.deltaTime;

        playerTransform.position = new Vector3(playerTransform.position.x, normalHeight, playerTransform.position.z);

        if (animator != null)
        {
            // Calculate the magnitude of input for speed (0 if idle, up to 1 if full movement)
            float speed = new Vector2(h, v).magnitude;
            animator.SetFloat("speed", speed);
        }

    }
}
