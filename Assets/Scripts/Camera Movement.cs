using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target; // The player to follow
    
    [Header("Follow Settings")]
    public float smoothSpeed = 5f; // How smoothly the camera follows (higher = faster)
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Camera offset from player
    
    [Header("Bounds (Optional)")]
    public bool useBounds = false;
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -10f;
    public float maxY = 10f;

    private PlayerState playerState;

    void Start()
    {
        // If no target is assigned, try to find the player
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                // Fallback: find any object with PlayerState component
                PlayerState foundPlayer = FindObjectOfType<PlayerState>();
                if (foundPlayer != null)
                {
                    target = foundPlayer.transform;
                }
            }
        }
        
        // Get PlayerState component to access the base position
        if (target != null)
        {
            playerState = target.GetComponent<PlayerState>();
        }
        
        // Set initial camera position
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            transform.position = desiredPosition;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;
        
        // Get the base position (without shake) from PlayerState
        Vector3 targetPosition = target.position;
        
        // If we have access to PlayerState, use the base position (without shake)
        if (playerState != null)
        {
            targetPosition = playerState.BasePosition;
        }
        
        // Calculate desired position
        Vector3 desiredPosition = targetPosition + offset;
        
        // Apply bounds if enabled
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        // Smoothly move camera towards desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
