using UnityEngine;

/// <summary>
/// Hazard - Spikes, Lava, and Damage Zones
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class Hazard : MonoBehaviour
{
    public enum HazardType { Instant, Damage, Knockback }
    
    [Header("Settings")]
    public HazardType type = HazardType.Instant;
    public bool instantKill = false;
    public float damageInterval = 1f;
    
    [Header("Knockback")]
    public float knockbackForce = 10f;
    public Vector3 knockbackDirection = Vector3.up;
    
    [Header("Effects")]
    public GameObject hitEffect;
    public AudioClip hitSound;
    
    private float lastDamageTime;
    
    void OnTriggerEnter(Collider other)
    {
        if (type == HazardType.Instant)
        {
            TryDamage(other);
        }
    }
    
    void OnTriggerStay(Collider other)
    {
        if (type == HazardType.Damage && Time.time > lastDamageTime + damageInterval)
        {
            TryDamage(other);
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (type == HazardType.Instant)
        {
            TryDamage(collision.collider);
        }
    }
    
    void TryDamage(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null) player = other.GetComponentInParent<PlatformerPlayer>();
        
        if (player != null)
        {
            ApplyDamage(player);
        }
    }
    
    void ApplyDamage(PlatformerPlayer player)
    {
        lastDamageTime = Time.time;
        
        if (instantKill)
        {
            player.Die();
        }
        else
        {
            player.TakeDamage();
        }
        
        // Play effects
        if (hitEffect != null)
        {
            Instantiate(hitEffect, player.transform.position, Quaternion.identity);
        }
        
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }
    }
}
