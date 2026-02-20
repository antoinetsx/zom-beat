using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;

    [Header("Points de Départ (Path)")]
    public Transform[] spawnPoints;

    [Header("Points de Combat")]
    public Transform[] combatPoints;

    [Header("Paramètres de Difficulté")]
    public float initialSpawnRate = 3f;
    public float initialMoveSpeed = 2f;
    public float initialAttackDelay = 2f;

    public float difficultyMultiplier = 0.05f;
    public float maxDifficultyLimit = 5f;

    private float timer;
    private int totalSpawns = 0;

    void Update()
    {
        timer += Time.deltaTime;

        float currentSpawnRate = Mathf.Max(0.5f, initialSpawnRate - (totalSpawns * difficultyMultiplier));

        if (timer >= currentSpawnRate)
        {
            SpawnZombie();
            timer = 0;
        }
    }

    void SpawnZombie()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        GameObject newZombie = Instantiate(zombiePrefab, spawnPoints[randomIndex].position, spawnPoints[randomIndex].rotation);

        float currentSpeed = Mathf.Min(10f, initialMoveSpeed + (totalSpawns * difficultyMultiplier));
        float currentDelay = Mathf.Max(0.5f, initialAttackDelay - (totalSpawns * difficultyMultiplier));

        ZombieBehavior script = newZombie.GetComponent<ZombieBehavior>();
        script.Setup(currentSpeed, combatPoints[randomIndex].position);

        totalSpawns++;
    }
}