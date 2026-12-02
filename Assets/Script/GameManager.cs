using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // état de la partie

    public GameState State { get; private set; }

    public enum GameState
    {
        Ready,
        Playing,
        Victory,
        Defeat
    }

    [SerializeField] private List<Objective> _requiredObjectives;

    public UnityEvent onVictory;
    public UnityEvent onDefeat;
    public UnityEvent onObjectivesMissing;

    private void Start()
    {
        State = GameState.Playing;
    }

    public void OnPlayerDetected()
    {
        if (State != GameState.Playing)
            return;

        State = GameState.Defeat;
        Debug.Log("Défaite!");
        onDefeat?.Invoke();
    }

    public void OnExtractionReached()
    {
        Debug.Log("Extraction appelée. État = " + State + ", objectifs = " + _requiredObjectives.Count);

        if (State != GameState.Playing)
            return;

        if (_requiredObjectives.Count == 0 || _requiredObjectives.Any(o => !o.IsCompleted))
        {
            Debug.Log("Objectif non terminé!");
            onObjectivesMissing?.Invoke();
            return;
        }

        State = GameState.Victory;
        Debug.Log("Victoire!");
        onVictory?.Invoke();
    }

    public void RestartGame()
    {
        Debug.Log("Restart cliqué !");

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Update()
    {
        if (State == GameState.Playing) return;
        if (Keyboard.current.rKey.wasPressedThisFrame)
            RestartGame();
    }
}
