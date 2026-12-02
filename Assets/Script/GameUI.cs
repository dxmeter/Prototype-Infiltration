using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject _startText;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _goalText;

    private void Awake()
    {
        _victoryPanel.SetActive(false);
        _defeatPanel.SetActive(false);
        _goalText.SetActive(false);
    }

    private void Start()
    {
        Invoke(nameof(HideStartText), 4f);
    }

    public void HideStartText()
    {
        _startText.SetActive(false);
    }

    public void ShowVictory()
    {
        _victoryPanel.SetActive(true);
    }

    public void ShowDefeat()
    {
        _defeatPanel.SetActive(true);
    }

    public void ShowObjectivesMissing()
    {
        _goalText.SetActive(true);
        Invoke(nameof(HideObjectivesMissing),2f);
    }

    public void HideObjectivesMissing()
    {
        _goalText.SetActive(false);
    }
}

