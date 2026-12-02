using UnityEngine;

public class KeyCard : MonoBehaviour, IInteractable
{
    // clé récupérée pour bloquer une porte 

    public bool canInteract(GameObject interactor)
    {
        return true;
    }

    public void interact(GameObject interactor)
    {
        Inventory inventory = interactor.GetComponentInParent<Inventory>();

        if(inventory != null)
        {
            Debug.Log("Clé récupérée!");
            inventory.AddKeyCard();
            Destroy(gameObject);
        }

    }
}
