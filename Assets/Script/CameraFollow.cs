using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 offset = new Vector3(0f, 10f, -10f);

    [Header("Follow Settings")]
    public float smoothSpeed = 5f;

    [Header("Zoom Settings")]
    public float zoomSpeed = 10f;
    public float minZoom = 5f;
    public float maxZoom = 15f;
    private float currentZoom;

    [Header("Shake Settings")]
    public float shakeDuration = 0f;
    public float shakeMagnitude = 0.5f;
    private Vector3 shakeOffset = Vector3.zero;

    private Vector3 velocity = Vector3.zero;
    void Start()
    {
        currentZoom = offset.magnitude;
    }

    void LateUpdate()
    {
        if (target == null) return;

        //HandleZoom();
        //HandleShake();

        // Tính vị trí mong muốn dựa trên offset và zoom
        Vector3 zoomedOffset = offset.normalized * currentZoom;
        Vector3 desiredPosition = target.position + zoomedOffset + shakeOffset;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / smoothSpeed);
        //transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target);
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }
    }

    void HandleShake()
    {
        if (shakeDuration > 0)
        {
            shakeOffset = Random.insideUnitSphere * shakeMagnitude;
            shakeOffset.y = 0f; // Giữ chiều cao không đổi (tuỳ game)

            shakeDuration -= Time.deltaTime;
        }
        else
        {
            shakeOffset = Vector3.zero;
        }
    }

    // Gọi từ bên ngoài để tạo rung camera
    public void Shake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
}
