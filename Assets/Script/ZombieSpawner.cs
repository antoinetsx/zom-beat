using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] pathStartPoints;
    public Transform[] pathEndPoints;
    public Transform[] platformCenters;

    [Header("Settings")]
    public float initialSpawnRate = 3f;
    public float minSpawnRate = 0.5f; // Cap pour ne pas être submergé instantanément
    public float difficultyFactor = 0.01f; // Doit être identique au ZombieBehavior (0.01)

    public float zombieSpeed = 2f;
    private float nextSpawnTime;

    void Update()
    {
        // Calcul du spawn rate dynamique basé sur le temps
        float currentSpawnRate = Mathf.Max(minSpawnRate, initialSpawnRate - (Time.timeSinceLevelLoad * difficultyFactor));

        if (Time.time >= nextSpawnTime)
        {
            Spawn();
            nextSpawnTime = Time.time + currentSpawnRate;
        }
    }

    void Spawn()
    {
        int i = Random.Range(0, pathStartPoints.Length);

        Vector3 combatPos = platformCenters[i].position + Vector3.up;
        int side = Random.Range(0, 4);
        float dist = 3f;
        if (side == 0) combatPos.x -= dist;
        else if (side == 1) combatPos.x += dist;
        else if (side == 2) combatPos.z -= dist;
        else combatPos.z += dist;

        GameObject go = Instantiate(zombiePrefab, pathStartPoints[i].position, pathStartPoints[i].rotation);
        ZombieBehavior zb = go.GetComponent<ZombieBehavior>();

        if (zb != null)
        {
            // On passe la vitesse de base, le comportement gérera l'accélération
            zb.Setup(zombieSpeed, pathEndPoints[i].position.x, combatPos, platformCenters[i].position);
        }
    }
}