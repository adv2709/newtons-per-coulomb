using TMPro;
using UnityEngine;

public class ToggleActivity : MonoBehaviour
{
    public GameObject TextT;
    public void Toggle()
    {
        TextMeshProUGUI text = TextT.GetComponent<TextMeshProUGUI>();
        if (text.color.a == 0f)
        {
            text.color = new Color(255, 255, 255, 1f);
        }
        else
        {
            text.color = new Color(255, 255, 255, 0f);
        }
    }
}
