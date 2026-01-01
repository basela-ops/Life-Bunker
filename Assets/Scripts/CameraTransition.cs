using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraTransition : MonoBehaviour
{
    // Code attributed to Google Gemini and GitHub Copilot
    [Header("Inscribed")]
    public Transform isometricView;
    public Transform deskView;
    public float smoothTime = 2f;
    public GameObject player;
    public GameObject isometricUI;
    public GameObject firstPersonUI;
    [Header("Dynamic")]
    public CinemachineCamera cinemachineCamera;
    public bool isFirstPerson = false;
    public Vector3 velocity = Vector3.zero;
    public GameObject currentPlayer;

    void Start() {
        cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    void Update() {
        // Determine the target position and rotation based on the current view
        //Vector3 targetPosition;
        Quaternion targetRotation;

        if (isFirstPerson) {
            //targetPosition = deskView.position;
            targetRotation = deskView.rotation;
            cinemachineCamera.Follow = deskView;
        } else {
            //targetPosition = isometricView.position;
            targetRotation = isometricView.rotation;
            cinemachineCamera.Follow = isometricView;
        }

        // Smoothly move and rotate the camera
        //transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1 - Mathf.Pow(0.001f, Time.deltaTime / smoothTime)); // Using Slerp for rotation

        // Alternatively, use Lerp for position
        //transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime / smoothTime);

        if (Keyboard.current.escapeKey.wasPressedThisFrame && isFirstPerson) {
            CameraSwitch();
        }
    }

    public void CameraSwitch() {
        isFirstPerson = !isFirstPerson;
        if (!isFirstPerson && currentPlayer != null) {
            Destroy(currentPlayer);
            firstPersonUI.SetActive(false);
            isometricUI.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        } else if (isFirstPerson && currentPlayer == null) {
            currentPlayer = Instantiate(player, deskView.position, deskView.rotation);
            firstPersonUI.SetActive(true);
            isometricUI.SetActive(false);
        }
    }
}
