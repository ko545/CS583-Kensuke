using System.Collections;
using UnityEngine;

public class WinManager : MonoBehaviour
{
    private VictoryScreen victoryScreen;
    private bool hasWon;

    private void Awake()
    {
        GameManager.OnGameStateChanged += GameManagerOnGameStateChanged;
        victoryScreen = FindAnyObjectByType<VictoryScreen>();
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnGameStateChanged;
    }

    private void GameManagerOnGameStateChanged(GameState state)
    {
        if (state == GameState.Win && !hasWon)
        {
            hasWon = true;
            StartCoroutine(WinSequence());
        }
    }

    private IEnumerator WinSequence()
    {
        Debug.Log("Player Wins");

        if (victoryScreen != null)
        {
            victoryScreen.ShowVictoryScreen();
        }
        else
        {
            Debug.LogWarning("No VictoryScreen found in the scene.");
        }

        yield return null;
    }
}