using UnityEngine;
using UnityEngine.Events;

public class ExtractionZone : MonoBehaviour
{
    // entrée dans la zone de récupération, prévient que quelqu'un entre dans la zone pour récupéré la pièce

    public UnityEvent onPlayerEntered;

    public void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        onPlayerEntered?.Invoke();
    }
}
