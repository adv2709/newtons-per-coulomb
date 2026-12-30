using Unity.VisualScripting;
using UnityEngine;

public class BoostPad : MonoBehaviour
{
    public GameObject player;
    bool hasShot;
    void Update()
    {
        if(GetComponent<CircleCollider2D>().bounds.Intersects(player.GetComponent<CircleCollider2D>().bounds) && !hasShot)
        {
            player.GetComponent<Rigidbody2D>().linearVelocity *= 2f;
            hasShot = true;
        }
        if(!GetComponent<CircleCollider2D>().bounds.Intersects(player.GetComponent<CircleCollider2D>().bounds))
        {
            hasShot = false;
        }
    }

}
