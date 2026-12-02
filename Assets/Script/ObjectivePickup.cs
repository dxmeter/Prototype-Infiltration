using UnityEngine;

public class ObjectivePickup : MonoBehaviour
{
    // permet de réaliser l'action de récupérer l'objet et le classe dans sa mémoire

    private Objective _objective;

    void Awake()
    {
        _objective = GetComponent<Objective>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        _objective.Complete();
        gameObject.SetActive(false);
    }
}
