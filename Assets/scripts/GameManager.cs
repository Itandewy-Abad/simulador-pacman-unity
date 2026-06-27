using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public Button restartButton;
    public GameObject winPanel;
    public Button winRestartButton;

    [Header("Spawn")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int maxTotalEnemies = 7;          // total de enemigos que aparecerán
    public float spawnInterval = 10f;

    private int totalSpawned = 0;            // cuántos han aparecido en total
    private int enemiesAlive = 0;            // cuántos están vivos ahora
    private float spawnTimer = 0f;
    private bool gameOver = false;
    private bool gameWon = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        restartButton.onClick.AddListener(RestartGame);
        winRestartButton.onClick.AddListener(RestartGame);

        // Detectar enemigos ya existentes en la escena
        EnemyMovement[] existing = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);
        enemiesAlive = existing.Length;

        if (enemiesAlive == 0)
        {
            // No hay ninguno, lo creamos
            SpawnEnemy();
            enemiesAlive = 1;
            totalSpawned = 1;
        }
        else
        {
            // Ya hay al menos uno, usamos ese contador
            totalSpawned = enemiesAlive;
            // Nota: si hay más de uno, totalSpawned será ese número, pero queremos que el máximo sea 7,
            // así que si hay más de 7 (caso raro) lo limitamos.
            if (totalSpawned > maxTotalEnemies)
                totalSpawned = maxTotalEnemies;
        }

        spawnTimer = 0f; // comienza a contar desde 0
        Debug.Log($"Inicio: enemigos vivos = {enemiesAlive}, total spawn = {totalSpawned}");
    }

    void Update()
    {
        if (gameOver || gameWon) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval && totalSpawned < maxTotalEnemies)
        {
            SpawnEnemy();
            totalSpawned++;
            enemiesAlive++;
            spawnTimer = 0f;
            Debug.Log($"Spawn nuevo: total={totalSpawned}, vivos={enemiesAlive}");
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Falta asignar enemyPrefab o spawnPoints en GameManager");
            return;
        }
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    public void EnemyDestroyed()
    {
        enemiesAlive--;
        Debug.Log($"Enemigo muerto, vivos restantes = {enemiesAlive}");
        if (enemiesAlive <= 0 && !gameOver && !gameWon)
        {
            WinGame();
        }
    }

    public void GameOver()
    {
        gameOver = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        Debug.Log("Game Over");
    }

    public void WinGame()
    {
        gameWon = true;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        Debug.Log("¡Victoria!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}