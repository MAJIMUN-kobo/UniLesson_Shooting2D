using UnityEngine;

/// <summary>
/// キャラクターの基底クラス
/// </summary>
public abstract class BaseCharacter : MonoBehaviour
{
    #region ========== フィールド ==========

    protected Vector3 _moveVelocity = Vector3.zero;     // 移動速度
    protected Vector3 _direction = Vector3.zero;        // キャラクターの向き
    protected bool _isAlive = false;                    // 生存フラグ
    protected float _helth = 10;                        // 耐久値

    #endregion


    #region ========== プロパティ ==========

    public Vector3 MoveVelocity { get { return _moveVelocity; } protected set { _moveVelocity = value; } }
    public Vector3 Direction { get { return _direction; } protected set { _direction = value; } }
    public bool IsAlive { get { return _isAlive; } protected set { _isAlive = value; } }

    #endregion


    #region ========== Unity Events ==========

    protected virtual void Start()
    {

    }


    protected virtual void Update()
    {

    }

    #endregion


    public virtual void Initialize()
    {

    }


    public virtual void OnDamage(float damage)
    {
        // ダメージ計算
        var d = damage;

        // 計算結果の反映
        _helth -= d;

        // 限定処理
        if (_helth <= 0) _helth = 0;
    }


    public virtual void OnDead()
    {
        // 生存フラグを変更
        _isAlive = false;
    }
}
