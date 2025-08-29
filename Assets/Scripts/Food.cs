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
    [Tooltip("Offset from player center where the food stops")]
    public Vector3 pickupOffset = Vector3.zero;
    [Tooltip("Minimum scale when food reaches the target (0 = completely disappear)")]
    public float minScale = 0.1f;

    private Renderer[] cachedRenderers;
    private bool isMovingToPlayer = false;
    private Transform targetPlayer;
    private Vector3 startPosition;
    private Vector3 originalScale;
    private float currentSpeed;
    private Rigidbody2D rb;
    private Collider2D col;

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
        Vector3 targetPos = targetPlayer.position + pickupOffset;
        float distance = Vector3.Distance(transform.position, targetPos);
        
        if (distance <= pickupCompleteDistance)
        {
            // Reached target position - complete pickup
            CompletePickup();
            return;
        }
        
        // Apply acceleration
        currentSpeed += acceleration * Time.deltaTime;
        float clampedSpeed = Mathf.Min(currentSpeed, pickupSpeed);
        
        // Move towards target position with current speed
        transform.position = Vector3.MoveTowards(transform.position, targetPos, clampedSpeed * Time.deltaTime);
        
        // Calculate scale based on distance to target
        float maxDistance = Vector3.Distance(startPosition, targetPos);
        float scaleProgress = distance / maxDistance;
        float targetScale = Mathf.Lerp(minScale, 1f, scaleProgress);
        transform.localScale = originalScale * targetScale;
        
        // Add rotation effect
        transform.Rotate(0, 0, 180f * Time.deltaTime);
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
}
