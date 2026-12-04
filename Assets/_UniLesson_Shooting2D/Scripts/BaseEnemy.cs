using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    [Header("* * * GameManager Info * * *")]
    [SerializeField] protected GameManager _gameManager;  // ゲームマネージャーへの参照

    public GameManager GameManager { get { return _gameManager; } set { _gameManager = value; } }

    public float health = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // ダメージを受けたときに呼ばれる関数
    public virtual void OnDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            OnDeath();
        }
    }

    // 死亡したときに呼ばれる関数
    public virtual void OnDeath()
    {
        Destroy(gameObject);
    }
    

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
