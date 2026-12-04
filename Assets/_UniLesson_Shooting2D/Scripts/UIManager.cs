using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("* * * uGUI 設定 * * *")]
    [SerializeField] private TextMeshProUGUI _scoreText;  // スコア表示用のテキストへの参照


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void SetScoreText(string score)
    {
        _scoreText.text = score;
    }
}
