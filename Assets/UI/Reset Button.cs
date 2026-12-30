using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public GameObject player;
    private void OnMouseUp()
    {
        player.GetComponent<Player>().ResetSimulation();
    }
}
