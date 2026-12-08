using JetBrains.Annotations;
using UnityEngine;

public class BaseEnemy : BaseCharacter
{
    [Header("* * * GameManager Info * * *")]
    [SerializeField] protected GameManager _gameManager;  // ゲームマネージャーへの参照

    public GameManager GameManager { get { return _gameManager; } set { _gameManager = value; } }


    /// <summary>
    /// 直線的な移動
    /// </summary>
    public void MoveToStraight(Vector3 direction, float speed, Space space = Space.World)
    {
        transform.Translate(direction * speed * Time.deltaTime, space);
    }


    /// <summary>
    /// 波打つ移動
    /// </summary>
    public void MoveToWave(Vector3 direction, float speed, float amplitude, float frequency, Space space = Space.World)
    {
        var t = Time.time;
        var perpendicular = new Vector3(direction.y, direction.x, 0);

        var offset = Mathf.Sin(t * frequency * Mathf.PI * 2f) * amplitude;

        transform.Translate((direction + (perpendicular * offset)) * speed * Time.deltaTime, space);
    }


    /// <summary>
    /// 追跡移動
    /// </summary>
    public void MoveToChase(Vector3 targetPoint, float speed, Space space = Space.World)
    {
        var diff = targetPoint - transform.position;

        var radian = Mathf.Atan2(diff.y, diff.x);

        var sx = Mathf.Cos(radian);
        var sy = Mathf.Sin(radian);

        var dir = new Vector3(sx, sy, 0);
        transform.Translate(dir * speed * Time.deltaTime, space);
    }


    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
