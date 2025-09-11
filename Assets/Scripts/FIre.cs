using UnityEngine;

public class FIre : MonoBehaviour
{
    [Header("Damage Settings")]
    public float injuredDuration = 1f;
    public float knockbackForce = 10f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryInjure(collision.collider);
        TryDestroyIfPoop(collision.collider);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryInjure(other);
        TryDestroyIfPoop(other);
    }

    void TryInjure(Collider2D col)
    {
        PlayerState playerState = col.GetComponentInParent<PlayerState>();
        if (playerState == null)
        {
            playerState = col.GetComponent<PlayerState>();
        }
        if (playerState == null)
        {
            return;
        }

        Vector2 sourcePos = transform.position;
        float duration = playerState != null ? Mathf.Max(injuredDuration, 0f) : injuredDuration;
        float force = knockbackForce;
        playerState.ApplyInjury(sourcePos, duration, force);
    }

    void TryDestroyIfPoop(Collider2D col)
    {
        // Detect by common poop naming (prefab/sprite likely named with "poop" or "shit")
        string nameLower = col.gameObject.name.ToLowerInvariant();
        string parentLower = col.transform.parent != null ? col.transform.parent.name.ToLowerInvariant() : string.Empty;
        if (nameLower.Contains("poop") || nameLower.Contains("shit") || parentLower.Contains("poop") || parentLower.Contains("shit"))
        {
            Destroy(gameObject);
        }
    }
}
