using UnityEngine;

/// <summary>
/// PlatformerCamera - 3rd Person Camera for Platformers
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class PlatformerCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 3, -8);
    
    [Header("Follow Settings")]
    public float smoothSpeed = 5f;
    public float rotationSpeed = 3f;
    public bool autoFindPlayer = true;
    
    [Header("Orbit Settings")]
    public bool allowOrbit = true;
    public float orbitSensitivity = 2f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 60f;
    
    [Header("Collision")]
    public bool avoidObstacles = true;
    public float collisionRadius = 0.3f;
    public LayerMask collisionMask = ~0;
    
    private float currentYaw;
    private float currentPitch = 15f;
    private Vector3 currentVelocity;
    
    void Start()
    {
        if (target == null && autoFindPlayer)
        {
            PlatformerPlayer player = FindObjectOfType<PlatformerPlayer>();
            if (player != null) target = player.transform;
        }
        
        if (target != null)
        {
            currentYaw = target.eulerAngles.y;
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        HandleInput();
        UpdateCameraPosition();
    }
    
    void HandleInput()
    {
        if (allowOrbit)
        {
            float mouseX = Input.GetAxis("Mouse X") * orbitSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * orbitSensitivity;
            
            currentYaw += mouseX;
            currentPitch -= mouseY;
            currentPitch = Mathf.Clamp(currentPitch, minVerticalAngle, maxVerticalAngle);
        }
    }
    
    void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;
        
        if (avoidObstacles)
        {
            desiredPosition = HandleCollision(target.position + Vector3.up * offset.y, desiredPosition);
        }
        
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, 1f / smoothSpeed);
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
    
    Vector3 HandleCollision(Vector3 from, Vector3 to)
    {
        Vector3 direction = to - from;
        float distance = direction.magnitude;
        
        RaycastHit hit;
        if (Physics.SphereCast(from, collisionRadius, direction.normalized, out hit, distance, collisionMask))
        {
            return hit.point + hit.normal * collisionRadius;
        }
        
        return to;
    }
    
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
