using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Inscribed")]
    public float speed = 20f;
    public float jumpVel = 20f;
    public float mouseHMult = 180;
    public float mouseVMult = 90;
    public float camPitchRange = 45;
    public Transform camTrans;

    [Header("Dynamic")]
    Rigidbody rigid;
    bool jumpNextFixedUpdate = false;

    void Start() {
        rigid = GetComponent<Rigidbody>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update() {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            jumpNextFixedUpdate = true;
        }
    }

    void FixedUpdate()
    {
        // Input
        float vAxis = Keyboard.current.wKey.isPressed ? 1 : Keyboard.current.sKey.isPressed ? -1 : 0;
        float hAxis = Keyboard.current.dKey.isPressed ? 1 : Keyboard.current.aKey.isPressed ? -1 : 0;
        float mouseH = Mouse.current.delta.x.ReadValue();
        float mouseV = Mouse.current.delta.y.ReadValue();
        //Debug.Log($"H:{hAxis:0.00}      V:{vAxis:0.##}");

        // Rotation of the Player
        Vector3 rot = transform.eulerAngles;
        rot.y += mouseH * mouseHMult * Time.fixedDeltaTime;
        transform.eulerAngles = rot;

        Vector3 rotCam = camTrans.eulerAngles;
        while (rotCam.x > 180) {
            rotCam.x -= 360;
        }
        rotCam.x += -mouseV * mouseVMult * Time.fixedDeltaTime;
        rotCam.x = Mathf.Clamp(rotCam.x, -camPitchRange, camPitchRange);
        camTrans.eulerAngles = rotCam;



        // velocity of the Player
        Vector3 vel = new Vector3();
        vel += transform.forward * vAxis;
        vel += transform.right * hAxis;
        if (vel.magnitude > 1) vel.Normalize();
        vel *= speed; // vel = vel * speed;
        
        // Pull the Y velocity from the Rigidbody
        vel.y = rigid.linearVelocity.y;
        
        // Jump if we need to
        if (jumpNextFixedUpdate) {
            vel.y = jumpVel;
            jumpNextFixedUpdate = false;
        }
        
        rigid.linearVelocity = vel;

    }

    private void OnDrawGizmos() {
        if (rigid != null) {
            Gizmos.color = Color.red;
            Vector3 velPos = transform.position + rigid.linearVelocity;
            Gizmos.DrawLine(transform.position, velPos);
            Gizmos.DrawSphere(velPos, 0.5f);
        }
    }
}
