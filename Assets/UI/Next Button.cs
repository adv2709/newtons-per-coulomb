using UnityEngine;

public class NextButton : MonoBehaviour
{
    public GameObject player;
    private void OnMouseUp()
    {
        Player playerScript = player.GetComponent<Player>();
        if (playerScript.level + 1 == playerScript.Levels.Count)
        {
            playerScript.OpenMainMenu(true);
        }
        else
        {
            playerScript.LoadLevel(playerScript.Levels[playerScript.level + 1].transform.Find("playerLoc").localPosition, playerScript.Levels[playerScript.level + 1].transform.Find("goalLoc").localPosition, playerScript.level + 1, true);
        }
    }

}
