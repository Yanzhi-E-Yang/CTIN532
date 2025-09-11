using UnityEngine;

public class Eat : MonoBehaviour
{
    [Header("Pickup Settings")]
    public string foodTag = "Food";
    public float detectRadius = 0.3f;
    public float detectDistance = 0.6f;
    public Transform holdPoint;

    public GameObject heldFood;
    private SpriteRenderer spriteRenderer;
    private Food animatingFood;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Create a default hold point if not assigned
        if (holdPoint == null)
        {
            GameObject hold = new GameObject("HoldPoint");
            hold.transform.SetParent(transform);
            hold.transform.localPosition = new Vector3(0.3f, 0.2f, 0f);
            holdPoint = hold.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check for pickup start (key pressed down)
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldFood == null && animatingFood == null)
            {
                TryPickupFood();
            }
            else if (heldFood != null)
            {
                Debug.Log("Dropping food");
                DropFood();
            }
        }
        
        // Check for pickup cancellation (key released while animating)
        if (Input.GetKeyUp(KeyCode.E))
        {
            if (animatingFood != null)
            {
                Debug.Log("Cancelling food pickup animation");
                animatingFood.CancelPickupAnimation();
                animatingFood = null;
            }
        }
    }

    private void TryPickupFood()
    {
        // Determine facing from SpriteRenderer.flipX (true => facing right per Movement)
        int facing = (spriteRenderer != null && spriteRenderer.flipX) ? 1 : -1;
        Vector2 origin = (Vector2)transform.position + new Vector2(facing * detectDistance, 0f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, detectRadius);
        
        Food nearestFood = null;
        float nearestDistance = float.MaxValue;
        
        foreach (var hit in hits)
        {
            if (hit == null || hit.attachedRigidbody == null) continue;

            bool isFood = string.IsNullOrEmpty(foodTag) || hit.CompareTag(foodTag);
            if (!isFood) continue;

            // Check if the food is actually in front of the player
            Vector2 directionToFood = (hit.transform.position - transform.position).normalized;
            Vector2 playerFacingDirection = new Vector2(facing, 0f);
            
            // Use dot product to check if food is in front (dot product > 0 means same general direction)
            float dotProduct = Vector2.Dot(directionToFood, playerFacingDirection);
            if (dotProduct <= 0f) continue; // Food is behind or to the side, skip it

            Food foodComponent = hit.GetComponent<Food>();
            if (foodComponent != null)
            {
                // Debug logging to help identify why food can't be picked up
                bool canPickup = foodComponent.CanBePickedUp();
                if (!canPickup)
                {
                    Debug.Log($"Food {hit.name} cannot be picked up - IsMovingToPlayer: {foodComponent.IsMovingToPlayer()}, isHeld: {foodComponent.isHeld}");
                }
                
                if (canPickup)
                {
                    // Calculate distance to this food
                    float distance = Vector2.Distance(transform.position, hit.transform.position);
                    
                    // Check if this is the nearest food so far
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestFood = foodComponent;
                    }
                }
            }
        }
        
        // Pick up the nearest food if found
        if (nearestFood != null)
        {
            animatingFood = nearestFood;
            nearestFood.StartPickupAnimation(transform);
        }
    }

    public void CompleteFoodPickup(GameObject food)
    {
        animatingFood = null;
        PickupFood(food);
    }

    private void PickupFood(GameObject food)
    {
        heldFood = food;

        // Stop physics while held
        Rigidbody2D rb = heldFood.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.isKinematic = true;
            rb.simulated = true; // keep simulated but kinematic
        }

        // Disable collider to avoid self-collision while holding
        Collider2D col = heldFood.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Parent to hold point
        heldFood.transform.SetParent(holdPoint);
        heldFood.transform.localPosition = Vector3.zero;
        heldFood.transform.localRotation = Quaternion.identity;

        // Turn off renderers while held
        Food foodComp = heldFood.GetComponent<Food>();
        if (foodComp != null)
        {
            foodComp.SetHeld(true);
        }
    }

    private void DropFood()
    {
        if (heldFood == null) return;

        // Determine facing direction
        int facing = (spriteRenderer != null && spriteRenderer.flipX) ? 1 : -1;
        
        // Calculate drop position in front of player
        Vector3 dropPosition = transform.position + new Vector3(facing * detectDistance, 0f, 0f);
        
        // Unparent and position in front of player
        heldFood.transform.SetParent(null);
        heldFood.transform.position = dropPosition;

        // Restore physics
        Rigidbody2D rb = heldFood.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = false;
            // Give a tiny nudge forward so it doesn't overlap the player
            rb.linearVelocity = new Vector2(0.5f * facing, 0f);
        }

        // Re-enable collider
        Collider2D col = heldFood.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        // Turn renderers back on
        Food foodComp = heldFood.GetComponent<Food>();
        if (foodComp != null)
        {
            foodComp.SetHeld(false);
        }

        heldFood = null;
    }

    void OnDrawGizmosSelected()
    {
        // Visualize detection area
        int facing = -1;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (spriteRenderer != null)
        {
            facing = spriteRenderer.flipX ? 1 : -1;
        }
        Vector3 origin = transform.position + new Vector3(facing * detectDistance, 0f, 0f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, detectRadius);

        if (holdPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(holdPoint.position, 0.05f);
        }
    }
}
