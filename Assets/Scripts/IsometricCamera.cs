using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float height = 8f;
    public float rotationSpeed = 2f;
    public float zoomSpeed = 2f;
    public float minDistance = 3f;
    public float maxDistance = 20f;
    public float smoothSpeed = 0.125f;

    private float currentAngle = 45f;
    private float currentHeightAngle = 30f;
    private Vector3 velocity = Vector3.zero;

    void FixedUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            currentAngle += Input.GetAxis("Mouse X") * rotationSpeed;
            currentHeightAngle -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentHeightAngle = Mathf.Clamp(currentHeightAngle, 10f, 80f);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(currentHeightAngle, currentAngle, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        Vector3 desiredPosition = target.position + offset + Vector3.up * height;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}