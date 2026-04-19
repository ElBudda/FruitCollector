using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public string itemId;
    public string itemName;
    public int amount;
    public int maxStack;

    public InventorySlot() { }
    public InventorySlot(string id, string name, int maxStackLimit)
    {
        itemId = id;
        itemName = name;
        amount = 1;
        maxStack = maxStackLimit;
    }
}

[DisallowMultipleComponent]
public sealed class PlayerInventory : MonoBehaviour, IStorable
{

    public int maxSlots = 10;
    public int defaultMaxStack = 5;

    public List<InventorySlot> slots = new List<InventorySlot>();


    public void Store(IPickable item)
    {

        foreach (var slot in slots)
        {
            if (slot.itemId == item.Id && slot.amount < slot.maxStack)
            {
                slot.amount++;
                Debug.Log($"Apilado: {item.DisplayName}. Tienes: {slot.amount}");
                return; 
            }
        }

        if (slots.Count < maxSlots)
        {
            slots.Add(new InventorySlot(item.Id, item.DisplayName, defaultMaxStack));
            Debug.Log($"Añadido al nuevo hueco: {item.DisplayName}");
            return;
        }

        Debug.LogWarning("Inventario lleno. No tienes espacio para: " + item.DisplayName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        if (!other.TryGetComponent<IPickable>(out var pickable))
            return;
        pickable.Pick(this);
    }
}
