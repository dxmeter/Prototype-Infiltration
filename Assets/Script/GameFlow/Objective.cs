using UnityEngine;

public class Objective : MonoBehaviour
{
    // mini objectif terminé ?

    public bool IsCompleted { get; private set; }

    public void Complete()
    {
        if (IsCompleted)
            return;

        IsCompleted = true;
        Debug.Log("Objectif terminé : " + name);
    }
}
