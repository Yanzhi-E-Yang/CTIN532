using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [Header("Sprite References")]
    public SpriteRenderer playerRenderer;
    public Sprite idleSprite;
    public Sprite rectangleSprite;
    public Sprite triangleSprite;
    public Sprite shitSprite;
    public Sprite eatingSprite; // Add eating sprite reference

    [Header("Shake Settings")]
    public float shakeIntensity = 0.1f;
    public float shakeSpeed = 20f;

    private Eat eatComponent;
    private Poop poopComponent;
    private bool wasEating = false; // Track previous eating state
    private Vector3 originalPosition; // Store original position for shake effect
    private bool isShaking = false; // Track if currently shaking
    
    [Header("Injured State")]
    public float defaultInjuredDuration = 1f;
    public float defaultKnockbackForce = 10f;
    private bool isInjured = false;
    private float injuredTimer = 0f;
    private Rigidbody2D rb;
    
    // Public property to get the base position (without shake)
    public Vector3 BasePosition => originalPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerRenderer == null)
        {
            playerRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        eatComponent = GetComponent<Eat>();
        poopComponent = GetComponent<Poop>();
        originalPosition = transform.position; // Store initial position
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpriteByInput();
        UpdateShakeEffect();
        UpdateBasePosition();
        UpdateInjuredTimer();
    }

    private void UpdateSpriteByInput()
    {
        if (playerRenderer == null)
        {
            return;
        }

        // Check if E key is being pressed or held
        bool isEating = Input.GetKey(KeyCode.E);
        
        // If eating, show eating sprite and start shaking
        if (isEating && eatingSprite != null)
        {
            if (playerRenderer.sprite != eatingSprite)
            {
                playerRenderer.sprite = eatingSprite;
            }
            if (!isShaking)
            {
                StartShake();
            }
            wasEating = true;
            return;
        }
        
        // If was eating but no longer eating, update sprite based on held food and stop shaking
        if (wasEating && !isEating)
        {
            wasEating = false;
            StopShake();
            UpdateSpriteByHeldFood();
            return;
        }
        
        // If not eating, update sprite based on held food
        if (!isEating)
        {
            UpdateSpriteByHeldFood();
        }
    }

    private void UpdateInjuredTimer()
    {
        if (!isInjured)
        {
            return;
        }
        injuredTimer -= Time.deltaTime;
        if (injuredTimer <= 0f)
        {
            isInjured = false;
        }
    }

    public bool IsMovementLocked()
    {
        return isInjured;
    }

    public void ApplyInjury(Vector2 sourcePosition, float duration, float knockbackForce)
    {
        isInjured = true;
        injuredTimer = Mathf.Max(duration, 0f);

        if (rb != null)
        {
            Vector2 pushDir = ((Vector2)transform.position - sourcePosition).normalized;
            if (pushDir.sqrMagnitude < 0.0001f)
            {
                pushDir = Vector2.right; // fallback
            }
            Vector2 newVelocity = rb.linearVelocity;
            newVelocity.x = pushDir.x * knockbackForce;
            // Optionally add a small vertical bump without overriding downward fast falls
            newVelocity.y = Mathf.Max(newVelocity.y, knockbackForce * 0.25f);
            rb.linearVelocity = newVelocity;
        }
    }

    private void StartShake()
    {
        isShaking = true;
        // Don't update originalPosition here - it should track actual movement
    }

    private void StopShake()
    {
        isShaking = false;
        originalPosition = transform.position; // Update original position to current position
    }

    private void UpdateShakeEffect()
    {
        if (!isShaking)
        {
            return;
        }

        // Create shake effect using sine waves
        float shakeX = Mathf.Sin(Time.time * shakeSpeed) * shakeIntensity;
        float shakeY = Mathf.Cos(Time.time * shakeSpeed * 0.7f) * shakeIntensity;
        
        Vector3 shakeOffset = new Vector3(shakeX, shakeY, 0f);
        transform.position = originalPosition + shakeOffset;
    }

    private void UpdateBasePosition()
    {
        // If not shaking, update the base position to track actual movement
        if (!isShaking)
        {
            originalPosition = transform.position;
        }
        // If shaking, keep the original position as the base (don't update it)
        // This way the camera follows the base position while the visual shake happens
    }

    private void UpdateSpriteByHeldFood()
    {
        if (playerRenderer == null)
        {
            return;
        }

        GameObject held = GetCurrentlyHeldFood();
        if (held == null)
        {
            // No food held -> idle
            if (idleSprite != null && playerRenderer.sprite != idleSprite)
            {
                playerRenderer.sprite = idleSprite;
            }
            return;
        }

        // Determine type by held object's name
        string heldName = held.name.ToLowerInvariant();
        Sprite target = null;
        if (heldName.Contains("rectangle"))
        {
            target = rectangleSprite;
        }
        else if (heldName.Contains("triangle"))
        {
            target = triangleSprite;
        }
        else if (heldName.Contains("shit"))
        {
            target = shitSprite;
        }

        if (target != null && playerRenderer.sprite != target)
        {
            playerRenderer.sprite = target;
        }
        else if (target == null)
        {
            // If no target sprite found, default to idle
            if (idleSprite != null && playerRenderer.sprite != idleSprite)
            {
                playerRenderer.sprite = idleSprite;
            }
        }
    }

    private GameObject GetCurrentlyHeldFood()
    {
        // Check if player has remaining poops to spawn (even if no food is physically held)
        if (poopComponent != null && !poopComponent.IsCompletelyDoneWithPoops())
        {
            // Return a dummy object with the name of the last eaten food type
            string foodType = poopComponent.GetLastEatenFoodType();
            if (!string.IsNullOrEmpty(foodType))
            {
                GameObject dummyFood = new GameObject(foodType);
                return dummyFood;
            }
            else
            {
                // If no food type is stored but poops exist, return null to go to idle
                return null;
            }
        }
        
        if (eatComponent == null || eatComponent.holdPoint == null)
        {
            return null;
        }

        Transform holdPoint = eatComponent.holdPoint;
        if (holdPoint.childCount <= 0)
        {
            return null;
        }

        return holdPoint.GetChild(0).gameObject;
    }
}
