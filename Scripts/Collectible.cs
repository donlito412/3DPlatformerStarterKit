using UnityEngine;

/// <summary>
/// Collectible - Coins, Gems, and Pickups
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class Collectible : MonoBehaviour
{
    public enum CollectibleType { Coin, Gem, Life, PowerUp }
    
    [Header("Settings")]
    public CollectibleType type = CollectibleType.Coin;
    public int scoreValue = 10;
    public bool giveExtraLife = false;
    
    [Header("Animation")]
    public float rotateSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.3f;
    
    [Header("Effects")]
    public GameObject collectEffect;
    public AudioClip collectSound;
    
    private Vector3 startPosition;
    private AudioSource audioSource;
    
    void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    void Update()
    {
        // Rotate
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        
        // Bob up and down
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
    
    void OnTriggerEnter(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null) player = other.GetComponentInParent<PlatformerPlayer>();
        
        if (player != null)
        {
            Collect(player);
        }
    }
    
    void Collect(PlatformerPlayer player)
    {
        // Add score
        player.AddScore(scoreValue);
        
        // Give extra life if applicable
        if (giveExtraLife || type == CollectibleType.Life)
        {
            player.currentLives++;
            player.OnLivesChanged?.Invoke(player.currentLives);
        }
        
        // Play effects
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }
        
        // Destroy collectible
        Destroy(gameObject);
    }
}
