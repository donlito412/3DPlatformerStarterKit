using UnityEngine;

/// <summary>
/// Checkpoint - Save Player Progress
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Header("Settings")]
    public bool isActive = false;
    public bool oneTimeUse = false;
    
    [Header("Visuals")]
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;
    public Renderer flagRenderer;
    
    [Header("Effects")]
    public GameObject activateEffect;
    public AudioClip activateSound;
    
    private static Checkpoint currentCheckpoint;
    
    void Start()
    {
        UpdateVisual();
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (isActive && oneTimeUse) return;
        
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null) player = other.GetComponentInParent<PlatformerPlayer>();
        
        if (player != null)
        {
            Activate(player);
        }
    }
    
    void Activate(PlatformerPlayer player)
    {
        // Deactivate previous checkpoint
        if (currentCheckpoint != null && currentCheckpoint != this)
        {
            currentCheckpoint.isActive = false;
            currentCheckpoint.UpdateVisual();
        }
        
        // Activate this checkpoint
        currentCheckpoint = this;
        isActive = true;
        UpdateVisual();
        
        // Set player respawn
        player.SetCheckpoint(transform.position + Vector3.up * 0.5f, transform.rotation);
        
        // Effects
        if (activateEffect != null)
        {
            Instantiate(activateEffect, transform.position, Quaternion.identity);
        }
        
        if (activateSound != null)
        {
            AudioSource.PlayClipAtPoint(activateSound, transform.position);
        }
    }
    
    void UpdateVisual()
    {
        if (flagRenderer != null)
        {
            flagRenderer.material.color = isActive ? activeColor : inactiveColor;
        }
    }
}
