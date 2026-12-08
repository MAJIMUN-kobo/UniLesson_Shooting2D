using UnityEngine;

/// <summary>
/// 弾丸の基底クラス
/// ------------------------------------------------
/// - 移動
/// - 破棄
/// 
/// </summary>
public class BaseBullet : MonoBehaviour
{
    [Header("* * * GameManager Info * * *")]
    [SerializeField] private GameManager _gameManager;  // ゲームマネージャーへの参照

    public GameManager GameManager { get { return _gameManager; } set { _gameManager = value; } }

    [Header(">> Base Settings")]
    private GameObject _owner;    // 弾丸の発射者
    public float shotPower;     // 弾丸の発射威力
    public float attack;        // 弾丸の攻撃力
    public float lifeTime;      // 弾丸の寿命(秒)
    public Vector3 direction;   // 弾丸の進行方向(ベクトル)
    public Transform target;    // 弾丸のターゲット

    protected Vector2 velocity; // 弾丸の速度ベクトル
    protected float lifeTimer;  // 弾丸の寿命タイマー

    // 弾丸の状態遷移番号
    public int statePattern { get; protected set; }

    /// <summary>
    /// 初期化メソッド
    /// </summary>
    /// <param name="owner">管理者</param>
    /// <param name="shotPower">発射威力</param>
    /// <param name="attack">攻撃力</param>
    /// <param name="lifeTime">生存時間</param>
    /// <param name="direction">向き</param>
    /// <param name="target">ターゲット</param>
    public void Initialize( GameObject owner, float shotPower, float attack, float lifeTime, Vector3 direction, Transform target)
    {
        this._owner = owner;
        this.shotPower = shotPower;
        this.attack = attack;
        this.lifeTime = lifeTime;
        this.direction = direction;
        this.target = target;
    }


    /// <summary>
    /// 毎フレーム更新
    /// </summary>
    protected virtual void Update()
    {
        Movement();
    }


    /// <summary>
    /// 移動
    /// </summary>
    protected virtual void Movement()
    {
        transform.Translate(direction.normalized * shotPower * Time.deltaTime);
    }


    /// <summary>
    /// オブジェクトの破棄
    /// </summary>
    protected virtual void OnDead()
    {
        Destroy(gameObject);
    }


    /// <summary>
    /// 画面外判定：マージン設定
    /// </summary>
    /// <returns></returns>
    protected bool OutOfScreenCheck(Rect margin)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.x < margin.x || screenPos.x > Screen.width - margin.width || screenPos.y < margin.y || screenPos.y > Screen.height - margin.height)
        {
            return true;
        }

        return false;
    }


    /// <summary>
    /// 画面外判定：マージンなし
    /// </summary>
    /// <returns></returns>
    protected bool OutOfScreenCheck()
    {
        return OutOfScreenCheck(new Rect(0, 0, 0, 0));
    }
}
