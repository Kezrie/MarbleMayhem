using UnityEngine;

[ExecuteAlways]
public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Target & Speed")]
    public Transform target;
    [Range(0f, 1f)] public float smoothSpeed = 0.125f;

    [Header("Zoom Settings")]
    [Tooltip("Defines the camera's angle and starting distance")]
    public Vector3 initialOffset = new Vector3(0f, 5f, -8f);
    public float zoomSpeed   = 4f;
    public float minDistance = 2f;
    public float maxDistance = 15f;

    [Header("Orbit Controls")]
    [Tooltip("Hold right-mouse + drag horizontally to rotate around the ball")]
    public float rotateSpeed = 180f;  

    private Vector3 offsetDir;
    private float   distance;

    void OnValidate()
    {
        distance  = initialOffset.magnitude;
        offsetDir = initialOffset.normalized;

        if (target != null)
        {
            transform.position = target.position + offsetDir * distance;
            transform.LookAt(target);
        }
    }

    void Start() => OnValidate();

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))  
        {
            float mouseX = Input.GetAxis("Mouse X");
            offsetDir = Quaternion.AngleAxis(mouseX * rotateSpeed * Time.deltaTime,
                                             Vector3.up) 
                        * offsetDir;
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            distance = Mathf.Clamp(distance - scroll * zoomSpeed,
                                   minDistance, maxDistance);
        }

        Vector3 offset  = offsetDir * distance;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position,
                                          desired,
                                          smoothSpeed);
        transform.LookAt(target);
    }
}
