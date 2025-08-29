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
    private bool wasEating = false; // Track previous eating state
    private Vector3 originalPosition; // Store original position for shake effect
    private bool isShaking = false; // Track if currently shaking
    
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
        originalPosition = transform.position; // Store initial position
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpriteByInput();
        UpdateShakeEffect();
        UpdateBasePosition();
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

    private void StartShake()
    {
        isShaking = true;
        // Don't update originalPosition here - it should track actual movement
    }

    private void StopShake()
    {
        isShaking = false;
        transform.position = originalPosition; // Return to original position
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
    }

    private GameObject GetCurrentlyHeldFood()
    {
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
