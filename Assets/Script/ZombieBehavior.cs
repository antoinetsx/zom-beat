using UnityEngine;

public class ZombieBehavior : MonoBehaviour
{
    private float moveSpeed;
    private Vector3 combatPosition;
    private bool isInCombat = false;
    private float attackTimer = 0f;
    private float attackDelay = 2.0f;

    public void Setup(float speed, Vector3 cPos)
    {
        moveSpeed = speed;
        combatPosition = cPos;
    }

    void Update()
    {
        if (!isInCombat)
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackDelay)
            {
                GameManager.instance.TakeDamage();
                attackTimer = 0f;
                Debug.Log("Le zombie inflige 1 dégât !");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("endPoint") && !isInCombat)
        {
            isInCombat = true;
            transform.position = combatPosition;
            transform.rotation = Quaternion.identity;
        }
    }

    public void Die()
    {
        GameManager.instance.AddKill();
        Destroy(gameObject);
    }
}