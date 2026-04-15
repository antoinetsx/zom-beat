using UnityEngine;

public class ZombieBehavior : MonoBehaviour
{
    private float baseSpeed;
    private float xLimit;
    private Vector3 combatPos;
    private Vector3 target;
    private bool isTeleported = false;
    private Quaternion originalRotation;

    private float lastAttackTime;
    private float baseAttackCooldown = 2.0f;
    private float minAttackCooldown = 0.5f;
    private float maxSpeedMultiplier = 3.0f;

    private Vector3 moveTarget;
    private Animator anim;

    [Header("Visual Effects")]
    public GameObject deathEffectPrefab;

    [Header("Audio")]
    public AudioSource zombieAudioSource;
    public AudioClip[] ambientSounds;
    public AudioClip[] attackSounds;
    public AudioClip[] deathSounds;

    private float nextAmbientTime;

    public void Setup(float s, float limit, Vector3 cPos, Vector3 center, Quaternion spawnRotation)
    {
        baseSpeed = s;
        xLimit = limit;
        combatPos = cPos;
        target = center;
        originalRotation = spawnRotation;
        moveTarget = new Vector3(xLimit, transform.position.y, transform.position.z);

        anim = GetComponentInChildren<Animator>();
        // schedule first random groan
        nextAmbientTime = Time.time + Random.Range(2f, 10f);
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Time.time > nextAmbientTime)
        {
            if (zombieAudioSource && ambientSounds.Length > 0)
            {
                int randomIndex = Random.Range(0, ambientSounds.Length);
                zombieAudioSource.PlayOneShot(ambientSounds[randomIndex]);
            }
            nextAmbientTime = Time.time + Random.Range(1f, 5f);
        }

        // scale speed based on time passed
        float timeFactor = Time.timeSinceLevelLoad * 0.01f;

        if (!isTeleported)
        {
            float currentSpeed = baseSpeed * Mathf.Min(maxSpeedMultiplier, 1.0f + timeFactor);
            transform.position = Vector3.MoveTowards(transform.position, moveTarget, currentSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, moveTarget) < 0.1f)
            {
                transform.position = combatPos;

                Vector3 lookAtPoint = target;
                lookAtPoint.y = transform.position.y;
                transform.LookAt(lookAtPoint);
                // flip to face the center correctly
                transform.Rotate(0, 180f, 0);

                isTeleported = true;
                lastAttackTime = Time.time;

                if (anim != null) anim.SetBool("isCombat", true);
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

            if (zombieAudioSource && attackSounds.Length > 0)
            {
                int randomIndex = Random.Range(0, attackSounds.Length);
                zombieAudioSource.PlayOneShot(attackSounds[randomIndex]);
            }
        }
    }

    public void Die()
    {
        if (GameManager.instance != null) GameManager.instance.AddKill();

        if (deathSounds != null && deathSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, deathSounds.Length);
            // play sound at location before destroying object
            AudioSource.PlayClipAtPoint(deathSounds[randomIndex], transform.position);
        }

        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}