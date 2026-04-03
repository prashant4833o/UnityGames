using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    public float moveSpeed = 5f;

    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float enemyFallSpeed = 3f;

    public TextMeshProUGUI gameOverText;

    private bool gameOver = false;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy),1f,spawnInterval);
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOver)
        { MovePlayer(); }
        else
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
    void MovePlayer()
    {
        float move = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector2.right * move * moveSpeed * Time.deltaTime);

        //optional wrap
        Vector3 pos = transform.position;
        float screenWidth = Camera.main.orthographicSize * Camera.main.aspect;

        if (pos.x > screenWidth)
        {
            pos.x = -screenWidth;
        }
        else if (pos.x < -screenWidth)
        {
            pos.x = screenWidth;
        }
        transform.position = pos;
    }
    void SpawnEnemy()
    {
        if (gameOver) return;

        float screenWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float randomX = Random.Range(-screenWidth, screenWidth);
        Vector3 spawnPosition = new Vector3(randomX, Camera.main.orthographicSize + 1f, 0f);
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.tag = "Enemy";
        EnemyMover mover = enemy.AddComponent<EnemyMover>();
        mover.speed = enemyFallSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            gameOver = true;
            CancelInvoke(nameof(SpawnEnemy));
            foreach (var m in FindObjectsOfType<EnemyMover>())
                m.enabled = false;

            if (gameOverText != null)
            {
                gameOverText.gameObject.SetActive(true);
            }
        }
    }
}
public class EnemyMover : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
        if (transform.position.y < -Camera.main.orthographicSize - 2f)
        {
            Destroy(gameObject);
        }
    }
}