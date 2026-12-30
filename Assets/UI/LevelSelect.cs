using TMPro;
using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    public int level;
    public GameObject player;
    Player playerScript;
    TextMeshProUGUI LevelText;
    void Start()
    {
        LevelText = transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
        playerScript = player.GetComponent<Player>();
        LevelText.text = (level + 1).ToString();
    }

    public void Pressed()
    {
        playerScript.LoadLevel(playerScript.Levels[level].transform.Find("playerLoc").localPosition, playerScript.Levels[level].transform.Find("goalLoc").localPosition, level, true);
    }
}
