using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float sensitivity = 3f;

    private float _yaw;
    private float _pitch = 30f;

    private void Start()
    {
        _yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = CursorLockMode.None;

        _yaw += Input.GetAxis("Mouse X") * sensitivity;
        _pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        _pitch = Mathf.Clamp(_pitch, 5f, 80f);

        Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0);
        transform.position = target.position - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}