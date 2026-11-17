using UnityEngine;

public interface IInteractable
{
    bool canInteract(GameObject interactor);
    void interact(GameObject interactor);

}