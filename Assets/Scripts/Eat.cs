using UnityEngine;

public class Eat : MonoBehaviour
{
    [Header("Pickup Settings")]
    public string foodTag = "Food";
    public float detectRadius = 0.3f;
    public float detectDistance = 0.6f;
    public Transform holdPoint;

    private GameObject heldFood;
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
    }

    private void TryPickupFood()
    {
        // Determine facing from SpriteRenderer.flipX (true => facing right per Movement)
        int facing = (spriteRenderer != null && spriteRenderer.flipX) ? 1 : -1;
        Vector2 origin = (Vector2)transform.position + new Vector2(facing * detectDistance, 0f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, detectRadius);
        foreach (var hit in hits)
        {
            if (hit == null || hit.attachedRigidbody == null) continue;

            bool isFood = string.IsNullOrEmpty(foodTag) || hit.CompareTag(foodTag);
            if (!isFood) continue;

            Food foodComponent = hit.GetComponent<Food>();
            if (foodComponent != null && !foodComponent.IsMovingToPlayer() && !foodComponent.isHeld)
            {
                animatingFood = foodComponent;
                foodComponent.StartPickupAnimation(transform);
                return;
            }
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

        // Unparent
        heldFood.transform.SetParent(null);

        // Restore physics
        Rigidbody2D rb = heldFood.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = false;
            // Give a tiny nudge forward so it doesn't overlap the player
            int facing = (spriteRenderer != null && spriteRenderer.flipX) ? 1 : -1;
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
