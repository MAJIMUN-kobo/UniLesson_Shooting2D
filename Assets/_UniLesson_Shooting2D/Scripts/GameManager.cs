using UnityEngine;

/// <summary>
/// ゲーム全体の管理クラス
/// --------------------------------------
/// 
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("* * * Manager Settings * * *")]
    [SerializeField] private UIManager _hudCanvas;
    [SerializeField] private ScoreManager _scoreManager;

    [Header("* * * Character Info * * *")]
    [SerializeField] private Player[] _players;     // 操作キャラクターの管理配列
    [SerializeField] private BaseEnemy[] _enemies;  // 敵キャラクターの管理配列
    [SerializeField] private BaseBullet[] _bullets; // 弾丸の管理配列
    [SerializeField] private Spawner[] _spawners;   // スポナーの管理配列


    void Start()
    {
        _players = new Player[2];
        // 操作キャラクターを管理配列に登録
        RegisterPlayer(GameObject.FindObjectsByType<Player>(FindObjectsSortMode.InstanceID));

        _spawners = new Spawner[10];
        // スポナーを管理配列に登録
        RegisterSpawner(GameObject.FindObjectsByType<Spawner>(FindObjectsSortMode.InstanceID));

        _enemies = new BaseEnemy[100];
        _bullets = new BaseBullet[100];
    }


    void Update()
    {
        
    }


    public void AddScore(int addScore)
    {
        if(_scoreManager == null)
        {
            Debug.LogError("[GameManager.cs] インスペクターでScoreManagerを設定してください。");
            return;
        }

        _scoreManager.AddScore(addScore);
        SetScoreText();
    }


    /// <summary>
    /// スコア表示を設定
    /// </summary>
    public void SetScoreText()
    {
        if(_scoreManager == null)
        {
            Debug.LogError("[GameManager.cs] インスペクターでScoreManagerを設定してください。");
            return;
        }

        if(_hudCanvas == null)
        {
            Debug.LogError("[GameManager.cs] インスペクターでUIManagerを設定してください。");
            return;
        }

        // スコアを6桁の文字列に変換して表示
        string score = _scoreManager.Score.ToString("D6");

        // UIManagerにスコアを設定
        _hudCanvas.SetScoreText(score);
    }


    #region オブジェクトの管理（登録・削除）

    /// <summary>
    /// 操作キャラクターを配列の空枠に登録
    /// ------------------------------------------------
    /// オーバーロード：単体の読み込み
    /// </summary>
    /// <param name="player">登録するプレイヤー</param>
    public void RegisterPlayer(Player player)
    {
        for(int i = 0; i < _players.Length; i++)
        {
            if (_players[i] == null)
            {
                _players[i] = player;
                _players[i].GameManager = this;  // GameManagerをPlayerに設定
                break;
            }
        }
    }


    /// <summary>
    /// 操作キャラクターの配列を空枠に登録
    /// ----------------------------------------------
    /// オーバーロード：配列単位の読み込み
    /// </summary>
    /// <param name="players">登録するプレイヤーの配列</param>
    public void RegisterPlayer(Player[] players)
    {
        for(int i = 0; i < players.Length; i++)
        {
            RegisterPlayer(players[i]);
        }
    }



    /// <summary>
    /// 操作キャラクターを配列から削除
    /// </summary>
    /// <param name="player">削除するプレイヤー</param>
    public void ReleasePlayer(Player player)
    {
        for(int i = 0; i < _players.Length; i++)
        {
            if (_players[i] == player)
            {
                _players[i] = null;
                break;
            }
        }
    }


    /// <summary>
    /// 敵キャラクターを管理配列に登録
    /// </summary>
    /// <param name="enemy"></param>
    public void RegisterEnemy(BaseEnemy enemy)
    {
        for (int i = 0; i < _enemies.Length; i++)
        {
            if (_enemies[i] == null)
            {
                _enemies[i] = enemy;
                _enemies[i].GameManager = this;  // GameManagerをBaseEnemyに設定
                break;
            }
        }
    }


    /// <summary>
    /// 敵キャラクターを管理配列から削除
    /// </summary>
    /// <param name="enemy"></param>
    public void ReleaseEnemy(BaseEnemy enemy)
    {
        for (int i = 0; i < _enemies.Length; i++)
        {
            if (_enemies[i] == enemy)
            {
                _enemies[i] = null;
                break;
            }
        }
    }


    /// <summary>
    /// スポナーの配列の空枠に登録
    /// --------------------------------------------------
    /// オーバーロード：単体登録
    /// </summary>
    /// <param name="spawner"></param>
    public void RegisterSpawner(Spawner spawner)
    {
        for(int i = 0; i < _spawners.Length; i++)
        {
            if (_spawners[i] == null)
            {
                _spawners[i] = spawner;
                _spawners[i].GameManager = this;  // GameManagerをSpawnerに設定
                break;
            }
        }
    }


    /// <summary>
    /// スポナーの配列の空枠に登録
    /// --------------------------------------------------
    /// オーバーロード：配列単位の登録
    /// </summary>
    /// <param name="spawners"></param>
    public void RegisterSpawner(Spawner[] spawners)
    {
        for (int i = 0; i < spawners.Length; i++)
        {
            RegisterSpawner(spawners[i]);
        }
    }


    /// <summary>
    /// スポナーを管理配列から削除
    /// </summary>
    /// <param name="spawner"></param>
    public void ReleaseSpawner(Spawner spawner)
    {
        for (int i = 0; i < _spawners.Length; i++)
        {
            if (_spawners[i] == spawner)
            {
                _spawners[i] = null;
                break;
            }
        }
    }


    #endregion
}
