using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D), typeof(Animator))]
public sealed class Chest : MonoBehaviour, IInteractable
{
    public static readonly int ANIMATOR_OPENED_HASH = Animator.StringToHash("Opened");

    [SerializeField] private string chestId = "chest_01";

    [Header("Inventario del Cofre")]
    public int maxSlots = 15;
    public List<InventorySlot> slots = new List<InventorySlot>();

    private EInteractionState InteractionState;
    private Collider2D triggerCollider;
    private Animator animator;

    public string ChestId => chestId;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        triggerCollider.isTrigger = true;
        animator = GetComponent<Animator>();
    }

    public void Interact(IInteractor interactor)
    {
        if (interactor == null) return;

        PlayerInventory playerInv = interactor.Transform.GetComponent<PlayerInventory>();

        if (!animator.GetBool(ANIMATOR_OPENED_HASH))
        {
            Open(playerInv);
        }
        else
        {
            Close();
        }
    }

    private void Open(PlayerInventory playerInv)
    {
        InteractionState = EInteractionState.INTERACTING;
        animator.SetBool(ANIMATOR_OPENED_HASH, true);

        if (playerInv != null && playerInv.slots.Count > 0)
        {
            foreach (var slot in playerInv.slots)
            {

                if (slots.Count < maxSlots)
                {
                    slots.Add(new InventorySlot(slot.itemId, slot.itemName, slot.maxStack) { amount = slot.amount });
                }
            }

            playerInv.slots.Clear();

            Debug.Log($"¡El cofre '{chestId}' te ha robado las frutas! Revisa el Inspector.");
        }
    }

    private void Close()
    {
        InteractionState = EInteractionState.FINISHED;
        animator.SetBool(ANIMATOR_OPENED_HASH, false);
    }

    public EInteractionState GetInteractionState()
    {
        return InteractionState;
    }
}