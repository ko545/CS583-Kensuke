using UnityEngine;

// Purpose: Keep track of Player's health. Will change the Gamestate to "Lose" if playerHealth < 0
public class Health : MonoBehaviour
{
    [SerializeField] private float playerHealth = 100f;
    [SerializeField] private float damage = 10f;

    public void SetHealth(float h)
    {
        playerHealth = h;
    }

    public float GetHealth()
    {
        return playerHealth;
    }

    public void Heal(int healAmount)
    {
        playerHealth += healAmount;
        PrintPlayerHealth();
    }
    
    public void TakeDamage()
    {
        playerHealth -= damage;
        PrintPlayerHealth();

        CheckIfPlayerDead();
    }

    private void PrintPlayerHealth()
    {
        print("Player Health: " + playerHealth);
    }

    private void CheckIfPlayerDead()
    {
        if (playerHealth <= 0)
        {
            UpdateGameStateToLose();
        }
    }

    private void UpdateGameStateToLose()
    {
        GameManager.Instance.UpdateGameState(GameState.Lose);
    }
}
