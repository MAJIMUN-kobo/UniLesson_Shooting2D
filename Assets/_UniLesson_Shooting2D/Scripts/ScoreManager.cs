using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int _score = 0; // スコアの初期値を0に設定


    public int Score { get { return _score; } }


    /// <summary>
    /// 初期化
    /// </summary>
    public void Initialize()
    {
        _score = 0; // スコアを初期化
    }


    /// <summary>
    /// スコア加算
    /// </summary>
    /// <param name="addScore">加算するスコア</param>
    public void AddScore(int addScore)
    {
        _score += addScore;
    }
}
