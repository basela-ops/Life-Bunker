using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraTransition : MonoBehaviour
{
    // Code attributed to Google Gemini and GitHub Copilot
    [Header("Inscribed")]
    public Transform[] spawnPoints; // Array of possible spawn locations
    public int selectedSpawnIndex = 0; // Index of the spawn point to use
    public float blendTime = 2f;
    public GameObject player;
    public GameObject isometricUI;
    public GameObject firstPersonUI;
    [Header("Dynamic")]
    public CinemachineCamera isometricVirtualCamera;
    public CinemachineCamera firstPersonVirtualCamera;
    public Camera mainCamera;
    public CinemachineBrain cinemachineBrain;
    public bool isFirstPerson = false;
    public GameObject currentPlayer;

    void Start() {
        isometricVirtualCamera = GetComponent<CinemachineCamera>();
        cinemachineBrain = GetComponent<CinemachineBrain>();
        mainCamera = Camera.main;
    }

    void Update() {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && isFirstPerson) {
            CameraSwitchPrivate();
        }
    }

    public void CameraSwitch(int index) {
        if (index >= 0 && index < spawnPoints.Length) {
            selectedSpawnIndex = index;
        }

        CameraSwitchPrivate();
    }

    void CameraSwitchPrivate() {
        isFirstPerson = !isFirstPerson;
        if (!isFirstPerson) {
            // Switch to isometric
            isometricVirtualCamera.Priority = 10;
            firstPersonVirtualCamera.Priority = 0;
            mainCamera.orthographic = true;
            // Delay UI and player destruction until after blend
            currentPlayer.GetComponent<Player>().enabled = false;
            StartCoroutine(DelayedIsometricSwitch());
        } else {
            // Switch to first person
            if (currentPlayer == null) {
                // Instantiate player at the selected spawn point
                Transform selectedSpawn = spawnPoints[selectedSpawnIndex];
                currentPlayer = Instantiate(player, selectedSpawn.position, selectedSpawn.rotation);
                firstPersonVirtualCamera = currentPlayer.GetComponentInChildren<CinemachineCamera>();
                firstPersonVirtualCamera.Priority = 10;
                isometricVirtualCamera.Priority = 0;
                firstPersonVirtualCamera.LookAt = currentPlayer.transform;
                firstPersonVirtualCamera.Follow = currentPlayer.transform;
                mainCamera.orthographic = false;
            }
            firstPersonUI.SetActive(true);
            isometricUI.SetActive(false);
        }
    }

    IEnumerator DelayedIsometricSwitch() {
        yield return new WaitForSeconds(blendTime);
        if (currentPlayer != null) {
            Destroy(currentPlayer);
        }
        firstPersonUI.SetActive(false);
        isometricUI.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
