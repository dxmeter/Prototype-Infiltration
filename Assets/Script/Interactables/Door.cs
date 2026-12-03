using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    // la porte doit être débloquée à l'aide d'une clé, valable une fois par porte

    private int RequiredKeyCard = 1;
    private bool _isOpen;

    public bool canInteract(GameObject interactor)
    {
        return !_isOpen;
    }

    public void interact(GameObject interactor)
    {
        if (_isOpen)
            return;

        Inventory inventory = interactor.GetComponentInParent<Inventory>();

        if (inventory != null && inventory.UseKeyCards(RequiredKeyCard))
        {
            _isOpen = true;
            Debug.Log("La porte s'ouvre !");
            gameObject.SetActive(false);
        }
    }
}