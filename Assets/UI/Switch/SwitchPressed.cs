using UnityEngine;

public class SwitchPressed : MonoBehaviour
{
    public GameObject player;
    private void Start()
    {
        player.GetComponent<Player>().isClickingOnBoard = true;
    }
    private void OnMouseUp()
    {
        player.GetComponent<Player>().SwitchClicked();
    }
    private void OnMouseOver()
    {
        player.GetComponent<Player>().isClickingOnBoard = false;
    }
    private void OnMouseExit()
    {
        player.GetComponent<Player>().isClickingOnBoard = true;
    }
}
