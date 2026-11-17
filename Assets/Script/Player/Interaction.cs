using UnityEngine;

public class Interaction : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, transform.forward, out hit, 3f))
            {
                IInteractable target = hit.collider.GetComponentInParent<IInteractable>();

                if (target != null && target.canInteract(gameObject))
                {
                    target.interact(gameObject);
                }
            }
        }
    }
}