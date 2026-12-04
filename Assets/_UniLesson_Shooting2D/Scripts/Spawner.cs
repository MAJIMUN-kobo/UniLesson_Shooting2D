using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("* * * GameManager Info * * *")]
    [SerializeField] private GameManager _gameManager;  // ゲームマネージャーへの参照

    public GameManager GameManager { get { return _gameManager; } set { _gameManager = value; } }

    [Header("=== Spawn Setting")]
    public GameObject enemyPrefab;

    [Header("=== Spawn Timer")]
    public float timeLimit = 1.0f;
    public float timer = 0.0f;

    void Start()
    {
        
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeLimit)
        {
            Vector3 randomPosition = transform.position;
            randomPosition.x += 0;
            randomPosition.y += Random.Range(-5.0f, 5.0f);

            GameObject clone = Instantiate(enemyPrefab, randomPosition, Quaternion.identity);
            BaseEnemy enemy = clone.GetComponent<BaseEnemy>();
            _gameManager.RegisterEnemy(enemy);  // GameManagerに登録

            timer = 0.0f;

        }
    }
}
