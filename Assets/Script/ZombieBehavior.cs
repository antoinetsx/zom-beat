using UnityEngine;

public class ZombieBehavior : MonoBehaviour
{
    private float moveSpeed;
    private Vector3 combatPosition;
    private bool isInCombat = false;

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
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("endPoint") && !isInCombat)
        {
            TeleportToCombat();
        }
    }

    void TeleportToCombat()
    {
        isInCombat = true;
        transform.position = combatPosition;
        transform.rotation = Quaternion.identity;
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}