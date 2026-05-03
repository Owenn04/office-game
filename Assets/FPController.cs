using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FPController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 3.5f;
    [SerializeField] float lookSpeed = 2f;
    [SerializeField] Transform cam;

    Rigidbody rb;
    float pitch;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (!cam) cam = Camera.main.transform;
    }

    void Update()
    {
        float mx = Input.GetAxis("Mouse X") * lookSpeed;
        float my = Input.GetAxis("Mouse Y") * lookSpeed;

        // rotate body via rigidbody to avoid physics fighting
        Quaternion yaw = Quaternion.Euler(0, mx, 0);
        rb.MoveRotation(rb.rotation * yaw);

        pitch = Mathf.Clamp(pitch - my, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);

        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = transform.right * h + transform.forward * v;
        Vector3 vel = dir.normalized * moveSpeed;
        vel.y = rb.linearVelocity.y; // preserve gravity if enabled
        rb.linearVelocity = vel;
    }
}