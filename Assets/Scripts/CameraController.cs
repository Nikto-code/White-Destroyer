using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Mouse Look")]
    public float horizontalSensitivity = 0.4f;
    public float verticalSensitivity = 0.2f;
    public float minYAngle = 35f;
    public float maxYAngle = 50f;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minDistance = 5f;
    public float maxDistance = 25f;

    [Header("Smoothing")]
    public float smoothTime = 0.15f;

    private float angleX;
    private float angleY = 40f;
    private float currentDistance = 12f;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        Camera cam = GetComponent<Camera>();
        if (cam != null) cam.orthographic = false;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        angleX += Input.GetAxis("Mouse X") * horizontalSensitivity;
        angleY -= Input.GetAxis("Mouse Y") * verticalSensitivity;
        angleY = Mathf.Clamp(angleY, minYAngle, maxYAngle);

        float scroll = Input.mouseScrollDelta.y;
        currentDistance -= scroll * zoomSpeed;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(angleY, angleX, 0);
        Vector3 desiredPosition = target.position + rotation * (Vector3.back * currentDistance);

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 1f);
    }

    public Vector3 GetForwardDirection()
    {
        Vector3 forward = transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    public Vector3 GetRightDirection()
    {
        Vector3 right = transform.right;
        right.y = 0;
        return right.normalized;
    }
}