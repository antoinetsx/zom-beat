using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float[] zPositions;
    private int currentIndex = 1;

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Vector2 input = context.ReadValue<Vector2>();

            if (input.x > 0)
            {
                currentIndex++;
                if (currentIndex >= zPositions.Length)
                {
                    currentIndex = 0;
                }
            }
            else if (input.x < 0)
            {
                currentIndex--;
                if (currentIndex < 0)
                {
                    currentIndex = zPositions.Length - 1;
                }
            }

            transform.position = new Vector3(transform.position.x, transform.position.y, zPositions[currentIndex]);
        }
    }
}