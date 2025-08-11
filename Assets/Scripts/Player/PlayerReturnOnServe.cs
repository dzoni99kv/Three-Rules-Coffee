using UnityEngine;

public class PlayerReturnOnServe : MonoBehaviour
{
    [Header("Who to move and where")]
    public Transform player;       
    public Transform startPoint;   

    [Header("Optional")]
    public bool zeroVelocity = true;

    Vector3 recordedStartPos;

    
    void Awake()
    {
        
        if (!player) player = transform;                  
        if (!startPoint) recordedStartPos = player.position; 
        else recordedStartPos = startPoint.position;
    }

    public void ReturnPlayer()
    {
        if (!player) return;
        player.position = startPoint ? startPoint.position : recordedStartPos;

        if (zeroVelocity)
        {
            var rb2d = player.GetComponent<Rigidbody2D>();
            if (rb2d)
            {
                rb2d.linearVelocity = Vector2.zero;  
                rb2d.angularVelocity = 0f;
            }

            var rb3d = player.GetComponent<Rigidbody>();
            if (rb3d)
            {
                rb3d.linearVelocity = Vector3.zero;
                rb3d.angularVelocity = Vector3.zero;
            }
        }
    }
}
