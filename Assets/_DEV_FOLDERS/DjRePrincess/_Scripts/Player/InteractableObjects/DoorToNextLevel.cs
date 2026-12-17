using UnityEngine;

public class DoorToNextLevel : Interactable
{
    protected override void Interact()
    {
        //print("player touched me");
        UpdateGameStateToNextLevel();
    }

    private void UpdateGameStateToNextLevel()
    {
        GameManager.Instance.UpdateGameState(GameState.NextLevel);
    }
}
