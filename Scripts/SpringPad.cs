using UnityEngine;

/// <summary>
/// SpringPad - Bounces the player upward
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class SpringPad : MonoBehaviour
{
    [Header("Settings")]
    public float bounceForce = 20f;
    public bool resetDoubleJump = true;
    
    [Header("Animation")]
    public float compressAmount = 0.3f;
    public float compressSpeed = 10f;
    
    [Header("Effects")]
    public AudioClip bounceSound;
    public GameObject bounceEffect;
    
    private Vector3 originalScale;
    private bool isCompressed = false;
    
    void Start()
    {
        originalScale = transform.localScale;
    }
    
    void Update()
    {
        if (isCompressed)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, compressSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.localScale, originalScale) < 0.01f)
            {
                transform.localScale = originalScale;
                isCompressed = false;
            }
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        TryBounce(other);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        TryBounce(collision.collider);
    }
    
    void TryBounce(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null) player = other.GetComponentInParent<PlatformerPlayer>();
        
        if (player != null)
        {
            Bounce(player);
        }
    }
    
    void Bounce(PlatformerPlayer player)
    {
        // Apply bounce via reflection (accessing private velocity)
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null)
        {
            // Use SendMessage to trigger a method on the player
            player.SendMessage("Jump", bounceForce, SendMessageOptions.DontRequireReceiver);
        }
        
        // Compress animation
        transform.localScale = new Vector3(
            originalScale.x * 1.2f,
            originalScale.y * (1 - compressAmount),
            originalScale.z * 1.2f
        );
        isCompressed = true;
        
        // Effects
        if (bounceSound != null)
        {
            AudioSource.PlayClipAtPoint(bounceSound, transform.position);
        }
        
        if (bounceEffect != null)
        {
            Instantiate(bounceEffect, transform.position, Quaternion.identity);
        }
    }
}
