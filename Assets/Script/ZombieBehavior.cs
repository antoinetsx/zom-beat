using UnityEngine;

public class ZombieBehavior : MonoBehaviour
{
    private float baseSpeed;
    private float xLimit;
    private Vector3 combatPos;
    private Vector3 target;
    private bool isTeleported = false;

    private float lastAttackTime;
    private float baseAttackCooldown = 2.0f;
    private float minAttackCooldown = 0.5f;

    private float maxSpeedMultiplier = 3.0f; 

    public void Setup(float s, float limit, Vector3 cPos, Vector3 center)
    {
        baseSpeed = s; xLimit = limit; combatPos = cPos; target = center;
    }

    void Update()
    {
        float timeFactor = Time.timeSinceLevelLoad * 0.01f;

        if (!isTeleported)
        {
            float currentSpeed = baseSpeed * Mathf.Min(maxSpeedMultiplier, 1.0f + timeFactor);

            transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);

            if (transform.position.x >= xLimit)
            {
                transform.position = combatPos;
                transform.LookAt(new Vector3(target.x, transform.position.y, target.z));
                isTeleported = true;
                lastAttackTime = Time.time;
            }
        }
        else
        {
            HandleCombat(timeFactor);
        }
    }

    void HandleCombat(float timeFactor)
    {
        float currentCooldown = Mathf.Max(minAttackCooldown, baseAttackCooldown - timeFactor);

        if (Time.time >= lastAttackTime + currentCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    void Attack()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.TakeDamage();
        }
    }

    public void Die()
    {
        if (GameManager.instance != null) GameManager.instance.AddKill();
        Destroy(gameObject);
    }
}