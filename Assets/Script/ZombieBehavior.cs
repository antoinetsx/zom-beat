using UnityEngine;

public class ZombieBehavior : MonoBehaviour
{
    private float baseSpeed; // Changé en baseSpeed pour le calcul
    private float xLimit;
    private Vector3 combatPos;
    private Vector3 target;
    private bool isTeleported = false;

    private float lastAttackTime;
    private float baseAttackCooldown = 2.0f;
    private float minAttackCooldown = 0.5f;

    // --- Paramètres de vitesse évolutive ---
    private float maxSpeedMultiplier = 3.0f; // Les zombies peuvent aller jusqu'à 3x plus vite

    public void Setup(float s, float limit, Vector3 cPos, Vector3 center)
    {
        baseSpeed = s; xLimit = limit; combatPos = cPos; target = center;
    }

    void Update()
    {
        // Calcul du facteur d'accélération basé sur le temps de jeu
        // On utilise la même logique que pour le cooldown : +0.01 par seconde
        float timeFactor = Time.timeSinceLevelLoad * 0.01f;

        if (!isTeleported)
        {
            // La vitesse augmente avec le temps, plafonnée par maxSpeedMultiplier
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
        // Utilisation du timeFactor calculé dans Update pour la cohérence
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