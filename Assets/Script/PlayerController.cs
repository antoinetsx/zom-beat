using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Configuration")]
    public Transform[] platforms;
    public float attackRange = 5f;
    public LayerMask zombieLayer;

    public void On1(InputAction.CallbackContext context) { if (context.performed) TeleportTo(0); }
    public void On2(InputAction.CallbackContext context) { if (context.performed) TeleportTo(1); }
    public void On3(InputAction.CallbackContext context) { if (context.performed) TeleportTo(2); }

    public void OnFront(InputAction.CallbackContext context) { if (context.performed) ExecuteAttack("front"); }
    public void OnBack(InputAction.CallbackContext context) { if (context.performed) ExecuteAttack("back"); }
    public void OnLeft(InputAction.CallbackContext context) { if (context.performed) ExecuteAttack("left"); }
    public void OnRight(InputAction.CallbackContext context) { if (context.performed) ExecuteAttack("right"); }

    public void TeleportTo(int index)
    {
        if (platforms != null && index >= 0 && index < platforms.Length)
        {
            transform.position = platforms[index].position + Vector3.up * 1f;
            Debug.Log("TP plateforme " + (index + 1));
        }
    }

    public void ExecuteAttack(string directionName)
    {
        Vector3 direction = Vector3.zero;

        switch (directionName.ToLower())
        {
            case "front":
                direction = Vector3.left;
                break;
            case "back":
                direction = Vector3.right;
                break;
            case "left":
                direction = Vector3.back;
                break;
            case "right":
                direction = Vector3.forward;
                break;
        }

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, attackRange, zombieLayer))
        {
            ZombieBehavior zombie = hit.transform.GetComponent<ZombieBehavior>();
            if (zombie != null) zombie.Die();
        }

        Debug.DrawRay(transform.position, direction * attackRange, Color.blue, 1f);
    }
}