using TMPro;
using UnityEngine;

public class InventoryUIButton : MonoBehaviour
{
    public TMP_Text text;

    public void SetButton(ItemObject item)
    {
        if (text == null)
        {
            Debug.LogWarning($"InventoryUIButton: TMP_Text reference is not assigned on {gameObject.name}.");
            return;
        }

        text.text = item != null && !string.IsNullOrEmpty(item.itemName)
            ? item.itemName
            : "Unnamed Item";
    }
}

