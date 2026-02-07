using UnityEngine;

/// <summary>
/// MovingPlatform - Platforms that move between waypoints
/// Part of the 3D Platformer Starter Kit
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    public enum MoveType { Loop, PingPong, Once }
    
    [Header("Movement")]
    public MoveType moveType = MoveType.PingPong;
    public float speed = 3f;
    public float waitTime = 1f;
    
    [Header("Waypoints")]
    public Transform[] waypoints;
    public bool useLocalPositions = false;
    
    private int currentWaypoint = 0;
    private int direction = 1;
    private float waitTimer = 0;
    private Vector3[] waypointPositions;
    
    void Start()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            // Create default waypoints
            waypointPositions = new Vector3[]
            {
                transform.position,
                transform.position + Vector3.right * 5
            };
        }
        else
        {
            waypointPositions = new Vector3[waypoints.Length];
            for (int i = 0; i < waypoints.Length; i++)
            {
                waypointPositions[i] = waypoints[i].position;
            }
        }
    }
    
    void Update()
    {
        if (waypointPositions.Length < 2) return;
        
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }
        
        Vector3 target = waypointPositions[currentWaypoint];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            ReachedWaypoint();
        }
    }
    
    void ReachedWaypoint()
    {
        waitTimer = waitTime;
        
        switch (moveType)
        {
            case MoveType.Loop:
                currentWaypoint = (currentWaypoint + 1) % waypointPositions.Length;
                break;
                
            case MoveType.PingPong:
                currentWaypoint += direction;
                if (currentWaypoint >= waypointPositions.Length - 1 || currentWaypoint <= 0)
                {
                    direction *= -1;
                }
                break;
                
            case MoveType.Once:
                if (currentWaypoint < waypointPositions.Length - 1)
                {
                    currentWaypoint++;
                }
                break;
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlatformerPlayer>() != null)
        {
            collision.transform.SetParent(transform);
        }
    }
    
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlatformerPlayer>() != null)
        {
            collision.transform.SetParent(null);
        }
    }
    
    void OnDrawGizmos()
    {
        if (waypoints != null && waypoints.Length > 1)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
                    if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
                    {
                        Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                    }
                }
            }
        }
    }
}
