using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Wave Settings")]
    [SerializeField] private int baseSpawnAmount = 5;
    [SerializeField] private int spawnIncreasePerWave = 2;
    [SerializeField] private float nextWaveDelay = 3f;

    [Header("UI")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text enemyCountText;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private Image TimeUi;

    private int currentWave = 0;
    private int aliveEnemies = 0;

    private void Start()
    {
        SetCountdownVisible(false);
        StartNextWave();
    }

    private void StartNextWave()
    {
        currentWave++;

        int spawnAmount = baseSpawnAmount +
            (currentWave - 1) * spawnIncreasePerWave;

        Debug.Log("Starting Wave: " + currentWave);

        aliveEnemies = 0;

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnEnemy();
        }

        UpdateWaveUI();
        UpdateEnemyCountUI();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
            return;

        GameObject randomEnemy = enemyPrefabs[
            Random.Range(0, enemyPrefabs.Length)
        ];

        Transform randomPoint = spawnPoints[
            Random.Range(0, spawnPoints.Length)
        ];

        GameObject enemy = Instantiate(
            randomEnemy,
            randomPoint.position,
            randomPoint.rotation
        );

        EnemyWaveMember member = enemy.GetComponent<EnemyWaveMember>();

        if (member != null)
        {
            member.Initialize(this);
            aliveEnemies++;
        }
        else
        {
            Debug.LogError("Enemy Prefab missing EnemyWaveMember!");
            Destroy(enemy);
        }
    }

    public void EnemyDied()
    {
        aliveEnemies--;

        Debug.Log("Enemies Remaining: " + aliveEnemies);

        UpdateEnemyCountUI();

        if (aliveEnemies <= 0)
        {
            StartCoroutine(WaitForNextWave());
        }
    }

    private IEnumerator WaitForNextWave()
    {
        Debug.Log("Wave Completed!");

        SetCountdownVisible(true);
        float timeLeft = nextWaveDelay;

        while (timeLeft > 0f)
        {
            if (countdownText != null)
                countdownText.text = "Next Wave in: " + Mathf.CeilToInt(timeLeft);

            timeLeft -= Time.deltaTime;
            yield return null;
        }

        SetCountdownVisible(false);

        StartNextWave();
    }

    // ---------- UI ----------

    private void UpdateWaveUI()
    {
        if (waveText != null)
            waveText.text = currentWave.ToString();
    }

    private void UpdateEnemyCountUI()
    {
        if (enemyCountText != null)
            enemyCountText.text = aliveEnemies.ToString();
    }

    private void SetCountdownVisible(bool visible)
    {
        if (TimeUi != null)
            TimeUi.enabled = visible;
    }
}