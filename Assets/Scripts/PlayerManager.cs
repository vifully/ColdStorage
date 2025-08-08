using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform playerTransform;
    public Transform cameraTransform; 

    private float playerSpeed;
    private float normalHeight;

    void Start()
    {
        playerSpeed = 30f;
        normalHeight = 23f;
        playerTransform.position = new Vector3(0f, normalHeight, -10f);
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
    }
}
