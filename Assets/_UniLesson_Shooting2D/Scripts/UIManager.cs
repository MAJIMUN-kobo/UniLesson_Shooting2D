using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("* * * uGUI 設定 * * *")]
    [SerializeField] private TextMeshProUGUI _scoreText;       // スコア表示用のテキストへの参照
    [SerializeField] private TextMeshProUGUI _playerLivesText; // プレイヤー残機表示用のテキストへの参照


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    /// <summary>
    /// スコア表示を設定
    /// </summary>
    /// <param name="score">表示スコア</param>
    public void SetScoreText(string score)
    {
        if(_scoreText == null)
        {
            Debug.LogError($"[UIManager.cs] スコアテキストが設定されていません。");
        }

        // スコア表示用のテキストにスコアを設定
        _scoreText.text = score;
    }


    /// <summary>
    /// プレイヤーの残機数を設定
    /// </summary>
    /// <param name="lives">表示残機数</param>
    public void SetPlayerLivesText(string lives)
    {
        if (_playerLivesText == null)
        {
            Debug.LogError($"[UIManager.cs] プレイヤー残機テキストが設定されていません。");
        }

        // プレイヤー残機表示用のテキストに残機数を設定
        _playerLivesText.text = lives;
    }
}
