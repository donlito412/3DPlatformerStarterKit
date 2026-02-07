using UnityEngine;

/// <summary>
/// DeathZone - Instant kill zone (for falling off map)
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null) player = other.GetComponentInParent<PlatformerPlayer>();
        
        if (player != null)
        {
            player.TakeDamage();
        }
    }
}
