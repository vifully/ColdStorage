using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private PlayerManager playerManager; 
    [SerializeField] private Transform cameraTransform;

    private float cameraMoveSpeed; 
    private Vector3 cameraOnset;

    [SerializeField] private float MouseSensitivity = 100f; 
    private float xRotation = 0f; 

        private void Start()
{
            cameraOnset = new Vector3(0f, 1.6f, 0f);
            cameraMoveSpeed = 100f;

            playerManager.cameraTransform = cameraTransform;

            Cursor.lockState = CursorLockMode.Locked;
}

       
       private void Update() {
        handleMouseLook();
        followPlayer(); 
       }

       private void handleMouseLook() {
        float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime; 
        float mouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime; 

        playerManager.playerTransform.Rotate(Vector3.up * mouseX);
        xRotation -= mouseY; 
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, playerManager.playerTransform.eulerAngles.y, 0f);

       }
       
        private void followPlayer () {
        // figure out where the camera should be
        Vector3 cameraEndPosition = playerManager.playerTransform.position + cameraOnset;

        //move the camera to the correct position
        cameraTransform.position = Vector3.Lerp (cameraTransform.position, cameraEndPosition, Time.deltaTime * cameraMoveSpeed);

        Debug.Log("Camera pos: " + cameraTransform.position);

    } 
}
