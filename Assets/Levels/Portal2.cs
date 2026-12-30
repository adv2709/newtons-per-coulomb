using UnityEngine;

public class Portal2 : MonoBehaviour
{
    public GameObject portal1;
    public GameObject player;
    float playerVel;

 private void Update()
    {
        if (GetComponent<BoxCollider2D>().bounds.Intersects(player.GetComponent<CircleCollider2D>().bounds))
        {
            playerVel = player.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
            ShootThroughPortal();
        }

    }


    void ShootThroughPortal()
    {
        player.transform.position = portal1.transform.position;
        player.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(playerVel * Mathf.Cos(portal1.transform.eulerAngles.z * (Mathf.PI / 180)),
                                                                           playerVel * Mathf.Sin(portal1.transform.eulerAngles.z * (Mathf.PI / 180)));
        if(player.GetComponent<Rigidbody2D>().linearVelocity.x < 0.05 && player.GetComponent<Rigidbody2D>().linearVelocity.y < 0.05)
        {

            player.GetComponent<Rigidbody2D>().AddForce(new Vector2(0.5f * Mathf.Cos(portal1.transform.eulerAngles.z * (Mathf.PI / 180)),
                                                                           0.5f * Mathf.Sin(portal1.transform.eulerAngles.z * (Mathf.PI / 180))), ForceMode2D.Impulse);
        }

    }
}
