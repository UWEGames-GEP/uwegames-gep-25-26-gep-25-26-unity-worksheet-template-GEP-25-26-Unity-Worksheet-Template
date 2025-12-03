using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState { Gameplay, Pause }
    public GameState currentState = GameState.Gameplay;

    [Header("UI References")]
    public GameObject inventoryUI;

    private void Awake()
    {
        SetGameplayState(); 
    }

    public void HandlePause()
    {
        if (currentState == GameState.Gameplay) // Toggle between states gameplay <-> pause
        {
            SetPauseState();
        }
        else
        {
            SetGameplayState();
        }
    }

    private void SetPauseState()
    {
        currentState = GameState.Pause; // Switch to pause state 
        Time.timeScale = 0f; // Freeze game time
        ShowInventoryUI(true); // Show inventory UI
    }

    private void SetGameplayState()
    {
        currentState = GameState.Gameplay; // Switch to gameplay state
        Time.timeScale = 1f; // Resume game time
        ShowInventoryUI(false); // Hide inventory UI
    }

    private void ShowInventoryUI(bool show)
    {
        if (inventoryUI != null) // Toggle inventory UI visibility
            inventoryUI.SetActive(show);

        Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked; // Lock or unlock cursor
        Cursor.visible = show;
    }
}
