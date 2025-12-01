using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerChatacterController : ThirdPersonController
{
    private GameManager gameManager;

    private void OnEnable()
    {
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    private void OnPause(InputValue value)
    {
        if (value.isPressed && gameManager != null)
        {
            Debug.Log("Pause Game.");
            gameManager.HandlePause();
        }
    }

    private void OnRemoveItem(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Remove Item");
            Inventory inventory = GetComponent<Inventory>();
            if (inventory != null)
            {
                inventory.RemoveItemFromInventory();
            }
        }
    }
}


