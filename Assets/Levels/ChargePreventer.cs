using UnityEngine;

public class ChargePreventer : MonoBehaviour
{
    public GameObject player;

    // Update is called once per frame
    void Update()
    {
     if(isActiveAndEnabled)
        {
            Player playerScript = player.GetComponent<Player>();
            if(playerScript.positiveCharge1.transform.position != playerScript.P1Pos
                || playerScript.positiveCharge2.transform.position != playerScript.P2Pos
                || playerScript.negativeCharge1.transform.position != playerScript.N1Pos
                || playerScript.negativeCharge2.transform.position != playerScript.N2Pos)
            {
                playerScript.AllChargesOff();
            }
        }
    }
}
