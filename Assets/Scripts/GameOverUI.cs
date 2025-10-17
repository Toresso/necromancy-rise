using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    void Start()
    {
        GameObject textObj = new GameObject("GameOverText");
        textObj.transform.SetParent(transform);
        TMP_Text text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "Game Over! Altar destroyed.";
        text.fontSize = 48;
        text.alignment = TextAlignmentOptions.Center;
        text.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        text.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        text.rectTransform.anchoredPosition = Vector2.zero;
    }
}