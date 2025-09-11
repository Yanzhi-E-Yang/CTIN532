using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Poop : MonoBehaviour
{
    [Header("Poop Settings")]
    public GameObject poopSpritePrefab; // Prefab for the poop sprite that will be spawned
    public float poopSpawnDistance = 0.5f; // Distance behind player to spawn poop
    public int totalPoopCount = 10; // Total number of poops to spawn from one food
    
    [Header("UI Settings")]
    public TextMeshProUGUI poopCountText; // TextMeshPro component to display remaining poop count
    
    private Eat eatComponent;
    private SpriteRenderer spriteRenderer;
    private int remainingPoopsToSpawn = 0; // Track how many poops are left to spawn
    private string lastEatenFoodType = ""; // Track the type of food that was last eaten
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eatComponent = GetComponent<Eat>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdatePoopCountText();
    }

    // Update is called once per frame
    void Update()
    {
        // Check for F key press
        if (Input.GetKeyDown(KeyCode.F))
        {
            TryTransformFoodToPoop();
        }
        
    }
    
    private void TryTransformFoodToPoop()
    {
        // Check if player is holding food
        if (eatComponent == null || eatComponent.holdPoint == null || eatComponent.holdPoint.childCount == 0)
        {
            // Check if player has remaining poops to spawn
            if (remainingPoopsToSpawn > 0)
            {
                SpawnSinglePoop();
                return;
            }
            
            Debug.Log("No food held to transform into poop!");
            return;
        }
        
        // Get the held food
        GameObject heldFood = eatComponent.holdPoint.GetChild(0).gameObject;
        
        // Store the type of food that was eaten
        lastEatenFoodType = heldFood.name.ToLowerInvariant();
        
        // Initialize poop spawning
        remainingPoopsToSpawn = totalPoopCount;
        
        // Update the UI text
        UpdatePoopCountText();
        
        // Spawn first poop
        SpawnSinglePoop();
        
        // Remove the held food
        Destroy(heldFood);
        
        // Clear the held food reference in Eat component
        eatComponent.heldFood = null;
        
        Debug.Log($"Food transformation started! {remainingPoopsToSpawn} poops remaining to spawn. Food type: {lastEatenFoodType}");
    }
    
    private void SpawnSinglePoop()
    {
        if (poopSpritePrefab == null)
        {
            Debug.LogWarning("Poop sprite prefab not assigned!");
            return;
        }
        
        if (remainingPoopsToSpawn <= 0)
        {
            Debug.Log("No more poops to spawn!");
            return;
        }
        
        // Determine player facing direction
        int facing = (spriteRenderer != null && spriteRenderer.flipX) ? 1 : -1;
        
        // Calculate spawn position behind player with some random variation
        Vector3 baseOffset = new Vector3(-facing * poopSpawnDistance, 0f, 0f);
        Vector3 randomOffset = new Vector3(
            Random.Range(-0.2f, 0.2f),
            Random.Range(-0.1f, 0.1f),
            0f
        );
        
        Vector3 spawnPosition = transform.position + baseOffset + randomOffset;
        
        // Instantiate poop sprite
        GameObject poopSprite = Instantiate(poopSpritePrefab, spawnPosition, Quaternion.identity);
        
        // Make sure the poop sprite is facing the same direction as the player
        SpriteRenderer poopRenderer = poopSprite.GetComponent<SpriteRenderer>();
        if (poopRenderer != null)
        {
            poopRenderer.flipX = spriteRenderer.flipX;
        }
        
        // Decrease remaining poops to spawn
        remainingPoopsToSpawn--;
        
        // Update the UI text
        UpdatePoopCountText();
        
        Debug.Log($"Poop spawned! {remainingPoopsToSpawn} poops remaining to spawn.");
        
        // If this was the last poop to spawn, clear the food type immediately
        if (remainingPoopsToSpawn == 0)
        {
            lastEatenFoodType = "";
            Debug.Log("All poops spawned - clearing food type and returning to idle");
        }
    }
    
    
    // Get the number of remaining poops to spawn
    public int GetRemainingPoopsToSpawn()
    {
        return remainingPoopsToSpawn;
    }
    
    // Get the type of food that was last eaten
    public string GetLastEatenFoodType()
    {
        return lastEatenFoodType;
    }
    
    // Check if player is completely done with poops (no more to spawn)
    public bool IsCompletelyDoneWithPoops()
    {
        return remainingPoopsToSpawn == 0;
    }
    
    // Update the UI text to show remaining poop count
    private void UpdatePoopCountText()
    {
        if (poopCountText != null)
        {
            if (remainingPoopsToSpawn > 0)
            {
                poopCountText.text = $"Poops remaining: {remainingPoopsToSpawn}";
                poopCountText.gameObject.SetActive(true);
            }
            else
            {
                poopCountText.gameObject.SetActive(false);
            }
        }
    }
}
