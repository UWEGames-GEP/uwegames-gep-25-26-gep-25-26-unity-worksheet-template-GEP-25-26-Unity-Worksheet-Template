using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameManager;

public class Inventory : MonoBehaviour
{
    public GameManager gameManager;
    public List<ItemObject> items = new(); // List to hold inventory items

    [SerializeField] private Transform worldItemsParent;

    public event System.Action OnInventoryChanged;

    private void Start()
    {
        items = items.Where(x => x != null).ToList();

        if (gameManager == null)
            gameManager = FindAnyObjectByType<GameManager>();
    }

    public void AddItem(ItemObject item)
    {
        if (item == null) return;

        items.Add(item);
        OnInventoryChanged?.Invoke();
        Debug.Log("Added item: " + item.itemName);
    }

    public void RemoveItemFromInventory(ItemObject item)
    {
        if (gameManager.currentState == GameState.Gameplay && items.Count > 0) // Ensure we are in gameplay state and have items
        {
            Vector3 newPosition = transform.position + transform.forward + new Vector3(0, 1, 0); // Position in front of player
            Quaternion newRotation = transform.rotation * Quaternion.Euler(0, 0, 180); // Rotate to face player

            GameObject newItem = Instantiate(item.gameObject, newPosition, newRotation, worldItemsParent); // Instantiate item in the world
            newItem.SetActive(true); // Activate the item

            items.Remove(item); // Remove item from inventory
            Destroy(item.gameObject); // Destroy the inventory item object

            OnInventoryChanged?.Invoke(); // Notify player of inventory change
        }
    }

    public void RemoveItemFromInventory()
    {
        if (gameManager.currentState == GameState.Gameplay && items.Count > 0)
        {
            ItemObject item = items[0];
            RemoveItemFromInventory(item);
        }
    }

    public void RemoveItemFromInventory(int i)
    {
        if (i >= 0 && i < items.Count)
        {
            items.RemoveAt(i);
            OnInventoryChanged?.Invoke();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (gameManager.currentState != GameState.Gameplay)
            return;

        ItemObject collisionItem = hit.gameObject.GetComponent<ItemObject>();
        if (collisionItem != null)
        {
            AddItem(collisionItem);
            collisionItem.gameObject.SetActive(false);
            Debug.Log("Picked up item: " + collisionItem.itemName);
        }
    }
}



/*
private void Update()
{
    if (gameManager.currentState != GameManager.GameState.Gameplay)
        return;

    if (Input.GetKeyDown(KeyCode.Alpha1))
        AddItem("Sword");

    if (Input.GetKeyDown(KeyCode.Alpha2))
        AddItem("Shield");

    if (Input.GetKeyDown(KeyCode.Alpha3))
        RemoveItem("Sword");

    if (Input.GetKeyDown(KeyCode.Alpha4))
        RemoveItem("Shield");
}
*/

