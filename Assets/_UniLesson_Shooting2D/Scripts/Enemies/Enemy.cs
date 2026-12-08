using UnityEngine;

public class Enemy : BaseEnemy
{
    public GameObject damageParticle;  // ダメージエフェクト

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        MoveToWave(new Vector3(-1, 0.2f, 0), 2.0f, 1f, 3f);

        base.Update();
    }

    public void Move()
    {
        transform.Translate(-5 * Time.deltaTime, 0, 0);
    }
    
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        // 弾丸(タグが Bullet のオブジェクト)に当たったら消える
        if (collision.transform.tag.Contains("Bullet"))
        {
            OnDamage(10);                   // 自身にダメージ
            Destroy(collision.gameObject);  // 弾丸を消す

            _gameManager.ReleaseEnemy(this);  // GameManagerから敵を削除
            _gameManager.AddScore(10);

            // ダメージエフェクトを生成
            GameObject effect = Instantiate(damageParticle, transform.position, transform.rotation);
            Destroy( effect, 5.0f );
        }

        base.OnTriggerEnter2D(collision);
    }
}
