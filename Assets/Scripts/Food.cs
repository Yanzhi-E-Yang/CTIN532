using UnityEngine;

public class Food : MonoBehaviour
{
    [Tooltip("True when the food is being held by the player.")]
    public bool isHeld;

    [Header("Pickup Animation")]
    [Tooltip("Speed at which the food moves towards the player")]
    public float pickupSpeed = 6f;
    [Tooltip("Acceleration multiplier for the pickup animation")]
    public float acceleration = 2f;
    [Tooltip("Distance from player center where pickup completes")]
    public float pickupCompleteDistance = 0.1f;
    [Tooltip("Distance from player where food is recognized as being held (early pickup detection)")]
    public float pickupDetectionDistance = 1.0f;
    [Tooltip("Offset from player center where the food stops")]
    public Vector3 pickupOffset = Vector3.zero;
    [Tooltip("Minimum scale when food reaches the target (0 = completely disappear)")]
    public float minScale = 0.1f;
    
    [Header("Pathfinding")]
    [Tooltip("Distance to check for obstacles ahead")]
    public float obstacleCheckDistance = 1f;
    [Tooltip("How far to deviate from direct path to avoid obstacles")]
    public float avoidanceDistance = 0.5f;
    [Tooltip("Number of raycast directions to check for alternative paths")]
    public int pathfindingRays = 8;
    [Tooltip("Layer mask for obstacles to avoid")]
    public LayerMask obstacleLayerMask = -1;

    private Renderer[] cachedRenderers;
    private bool isMovingToPlayer = false;
    private Transform targetPlayer;
    private Vector3 startPosition;
    private Vector3 originalScale;
    private float currentSpeed;
    private Rigidbody2D rb;
    private Collider2D col;
    
    // Pathfinding variables
    private Vector3 currentTargetPosition;
    private Vector3 lastValidPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Cache all renderers on this object and its children
        cachedRenderers = GetComponentsInChildren<Renderer>(includeInactive: true);
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        ApplyHeldVisualState();
    }

    // Update is called once per frame
    void Update()
    {
        if (isMovingToPlayer && targetPlayer != null)
        {
            MoveTowardsPlayer();
        }
    }

    public void StartPickupAnimation(Transform player)
    {
        if (isMovingToPlayer || isHeld) return;
        
        targetPlayer = player;
        startPosition = transform.position;
        originalScale = transform.localScale;
        currentSpeed = 0f;
        isMovingToPlayer = true;
        
        // Initialize pathfinding
        currentTargetPosition = player.position + pickupOffset;
        lastValidPosition = transform.position;
        
        // Disable physics during animation
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.simulated = false;
        }
        if (col != null)
        {
            col.enabled = false;
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector3 finalTargetPos = targetPlayer.position + pickupOffset;
        float distance = Vector3.Distance(transform.position, finalTargetPos);
        
        // Check for early pickup detection
        if (distance <= pickupDetectionDistance)
        {
            // Food is close enough to be recognized as held - complete pickup
            CompletePickup();
            return;
        }
        
        // Update current target position with pathfinding
        currentTargetPosition = FindPathToTarget(finalTargetPos);
        
        // Apply acceleration
        currentSpeed += acceleration * Time.deltaTime;
        float clampedSpeed = Mathf.Min(currentSpeed, pickupSpeed);
        
        // Move towards current target position with current speed
        Vector3 newPosition = Vector3.MoveTowards(transform.position, currentTargetPosition, clampedSpeed * Time.deltaTime);
        transform.position = newPosition;
        
        // Calculate scale based on distance to final target
        float maxDistance = Vector3.Distance(startPosition, finalTargetPos);
        float scaleProgress = distance / maxDistance;
        float targetScale = Mathf.Lerp(minScale, 1f, scaleProgress);
        transform.localScale = originalScale * targetScale;
        
        // Add rotation effect
        transform.Rotate(0, 0, 180f * Time.deltaTime);
    }

    private Vector3 FindPathToTarget(Vector3 targetPosition)
    {
        Vector3 directionToTarget = (targetPosition - transform.position).normalized;
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
        
        // Check if direct path is clear
        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, 
            Mathf.Min(obstacleCheckDistance, distanceToTarget), obstacleLayerMask);
        
        if (hit.collider == null)
        {
            // Direct path is clear
            lastValidPosition = transform.position;
            return targetPosition;
        }
        
        // Obstacle detected, try to find alternative path
        Vector3 bestAlternative = targetPosition;
        float bestScore = float.MaxValue;
        
        // Try different directions around the obstacle
        for (int i = 0; i < pathfindingRays; i++)
        {
            float angle = (360f / pathfindingRays) * i;
            Vector3 testDirection = Quaternion.Euler(0, 0, angle) * directionToTarget;
            
            // Check if this direction is clear
            RaycastHit2D testHit = Physics2D.Raycast(transform.position, testDirection, 
                obstacleCheckDistance, obstacleLayerMask);
            
            if (testHit.collider == null)
            {
                // This direction is clear, calculate a waypoint
                Vector3 waypoint = transform.position + testDirection * avoidanceDistance;
                
                // Check if we can reach the target from this waypoint
                Vector3 directionFromWaypoint = (targetPosition - waypoint).normalized;
                RaycastHit2D waypointHit = Physics2D.Raycast(waypoint, directionFromWaypoint, 
                    Vector3.Distance(waypoint, targetPosition), obstacleLayerMask);
                
                if (waypointHit.collider == null)
                {
                    // This waypoint can reach the target
                    float score = Vector3.Distance(transform.position, waypoint) + 
                                 Vector3.Distance(waypoint, targetPosition);
                    
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestAlternative = waypoint;
                    }
                }
            }
        }
        
        // If no good alternative found, try to move around the obstacle
        if (bestAlternative == targetPosition)
        {
            // Calculate perpendicular directions to try going around
            Vector3 perpendicular1 = new Vector3(-directionToTarget.y, directionToTarget.x, 0);
            Vector3 perpendicular2 = new Vector3(directionToTarget.y, -directionToTarget.x, 0);
            
            Vector3[] testDirections = { perpendicular1, perpendicular2 };
            
            foreach (Vector3 testDir in testDirections)
            {
                RaycastHit2D testHit = Physics2D.Raycast(transform.position, testDir, 
                    avoidanceDistance, obstacleLayerMask);
                
                if (testHit.collider == null)
                {
                    bestAlternative = transform.position + testDir * avoidanceDistance;
                    break;
                }
            }
        }
        
        return bestAlternative;
    }

    private void CompletePickup()
    {
        isMovingToPlayer = false;
        isHeld = true;
        targetPlayer = null;
        
        // Restore original scale
        transform.localScale = originalScale;
        
        ApplyHeldVisualState();
        
        // Notify Eat component
        Eat eatComponent = FindObjectOfType<Eat>();
        if (eatComponent != null)
        {
            eatComponent.CompleteFoodPickup(gameObject);
        }
    }

    public void SetHeld(bool held)
    {
        if (isHeld == held) return;
        isHeld = held;
        
        // If being set to not held (dropped), reset all pickup states
        if (!held)
        {
            isMovingToPlayer = false;
            targetPlayer = null;
        }
        
        ApplyHeldVisualState();
    }

    private void ApplyHeldVisualState()
    {
        if (cachedRenderers == null || cachedRenderers.Length == 0)
        {
            cachedRenderers = GetComponentsInChildren<Renderer>(includeInactive: true);
        }

        // Only hide renderers when held (not during animation)
        bool shouldRender = !isHeld;
        foreach (var r in cachedRenderers)
        {
            if (r == null) continue;
            r.enabled = shouldRender;
        }
    }

    public bool IsMovingToPlayer()
    {
        return isMovingToPlayer;
    }

    public bool CanBePickedUp()
    {
        return !isMovingToPlayer && !isHeld;
    }

    public void CancelPickupAnimation()
    {
        if (!isMovingToPlayer) return;
        
        // Stop the pickup animation
        isMovingToPlayer = false;
        targetPlayer = null;
        
        // Restore physics
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.simulated = true;
        }
        if (col != null)
        {
            col.enabled = true;
        }
        
        // Make sure the food is visible and at original scale
        transform.localScale = originalScale;
        ApplyHeldVisualState();
    }
}
