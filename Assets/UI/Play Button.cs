using UnityEngine;

public class PlayButton : MonoBehaviour
{
    public GameObject player;
    private void OnMouseUp()
    {
        player.GetComponent<Player>().StartSimulation();
    }
}
