using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private int RequiredKeyCard = 1;

    public bool canInteract(GameObject interactor)
    {
        return true;
    }

    public void interact(GameObject interactor)
    {
        Inventory inventory = interactor.GetComponentInParent<Inventory>();

        if (inventory != null && inventory.GetKeyCardCount() >= RequiredKeyCard)
        {
            Debug.Log("La porte s'ouvre !");
            transform.Translate(0f, 0f, 4.5f);
        }
    }
}

