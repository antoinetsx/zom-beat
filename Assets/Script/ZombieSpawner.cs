using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] pathStartPoints;
    public Transform[] pathEndPoints;
    public Transform[] platformCenters;

    [Header("Settings")]
    public float initialSpawnRate = 3f;
    public float minSpawnRate = 0.5f;
    public float difficultyFactor = 0.01f;

    [Tooltip("Distance entre le zombie et le centre de la plateforme après TP")]
    public float combatDistance = 4f;

    public float zombieSpeed = 2f;
    private float nextSpawnTime;

    void Update()
    {
        float currentSpawnRate = Mathf.Max(minSpawnRate, initialSpawnRate - (Time.timeSinceLevelLoad * difficultyFactor));

        if (Time.time >= nextSpawnTime)
        {
            Spawn();
            nextSpawnTime = Time.time + currentSpawnRate;
        }
    }

    void Spawn()
    {
        if (pathStartPoints.Length == 0) return;

        int i = Random.Range(0, pathStartPoints.Length);

        Vector3 combatPos = platformCenters[i].position + Vector3.up;
        int side = Random.Range(0, 4);

        if (side == 0) combatPos.x -= combatDistance;
        else if (side == 1) combatPos.x += combatDistance;
        else if (side == 2) combatPos.z -= combatDistance;
        else combatPos.z += combatDistance;

        GameObject go = Instantiate(zombiePrefab, pathStartPoints[i].position, Quaternion.identity);

        Vector3 lookTarget = platformCenters[i].position;
        lookTarget.y = go.transform.position.y;
        go.transform.LookAt(lookTarget);

        ZombieBehavior zb = go.GetComponent<ZombieBehavior>();
        if (zb != null)
        {
            zb.Setup(zombieSpeed, pathEndPoints[i].position.x, combatPos, platformCenters[i].position, go.transform.rotation);
        }
    }
}