using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Configuration")]
    public Transform[] platforms;
    public float attackRange = 5f;
    public LayerMask zombieLayer;

    [Header("Audio")]
    public AudioSource playerAudioSource;
    public AudioClip[] attackSFX;

    public void On1(InputAction.CallbackContext context)
    {
        if (context.performed) TeleportTo(0);
    }
    public void On2(InputAction.CallbackContext context)
    {
        if (context.performed) TeleportTo(1);
    }
    public void On3(InputAction.CallbackContext context)
    {
        if (context.performed) TeleportTo(2);
    }

    public void OnFront(InputAction.CallbackContext context)
    {
        if (context.performed) ExecuteAttack(Vector3.left);
    }
    public void OnBack(InputAction.CallbackContext context)
    {
        if (context.performed) ExecuteAttack(Vector3.right);
    }
    public void OnLeft(InputAction.CallbackContext context)
    {
        if (context.performed) ExecuteAttack(Vector3.back);
    }
    public void OnRight(InputAction.CallbackContext context)
    {
        if (context.performed) ExecuteAttack(Vector3.forward);
    }

    public void TeleportTo(int index)
    {
        if (platforms != null && index >= 0 && index < platforms.Length)
        {
            // move player slightly above platform surface
            transform.position = platforms[index].position + Vector3.up * 1f;
        }
    }

    public void ExecuteAttack(Vector3 direction)
    {
        if (playerAudioSource && attackSFX.Length > 0)
        {
            int randomIndex = Random.Range(0, attackSFX.Length);
            playerAudioSource.PlayOneShot(attackSFX[randomIndex]);
        }

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, attackRange, zombieLayer))
        {
            ZombieBehavior zombie = hit.transform.GetComponent<ZombieBehavior>();
            if (zombie != null) zombie.Die();
        }
    }
}