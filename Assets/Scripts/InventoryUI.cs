using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public List<GameObject> itemButtons = new List<GameObject>();

    private void OnEnable()
    {
        RefreshInventoryUI();
        if (inventory != null)
            inventory.OnInventoryChanged += RefreshInventoryUI;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshInventoryUI;
    }

    public void RefreshInventoryUI()
    {
        if (inventory == null)
        {
            Debug.LogWarning("InventoryUI: No inventory assigned.");
            return;
        }

        // Disable all buttons first
        foreach (GameObject button in itemButtons)
            button?.SetActive(false);

        int visibleCount = Mathf.Min(inventory.items.Count, itemButtons.Count);

        for (int i = 0; i < visibleCount; i++)
        {
            GameObject button = itemButtons[i];
            if (button == null) continue;

            InventoryUIButton uiButton = button.GetComponent<InventoryUIButton>();
            if (uiButton == null)
            {
                Debug.LogWarning($"InventoryUI: Button at index {i} is missing an InventoryUIButton component.");
                continue;
            }

            button.SetActive(true);
            uiButton.SetButton(inventory.items[i]);
        }
    }

    public void OnInventoryUIButton(int i)
    {
        if (inventory == null || i < 0 || i >= inventory.items.Count)
            return;

        inventory.RemoveItemFromInventory(i);
    }
}

