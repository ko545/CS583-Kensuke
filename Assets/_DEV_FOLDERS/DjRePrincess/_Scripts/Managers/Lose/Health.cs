using UnityEngine;

// Purpose: Keep track of the player's health.
public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float playerHealth = 100f;
    [SerializeField] private float damage = 10f;

<<<<<<< HEAD
    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        playerHealth = Mathf.Clamp(playerHealth, 0f, maxHealth);
    }

    public void SetHealth(float health)
    {
        playerHealth = Mathf.Clamp(health, 0f, maxHealth);
        CheckIfPlayerDead();
=======
    public void SetHealth(float h)
    {
        playerHealth = h;
>>>>>>> 7866a06 (WIP main menu)
    }

    public float GetHealth()
    {
        return playerHealth;
    }

<<<<<<< HEAD
    public float GetMaxHealth()
    {
        return maxHealth;
    }

=======
>>>>>>> 7866a06 (WIP main menu)
    public void Heal(int healAmount)
    {
        playerHealth = Mathf.Clamp(
            playerHealth + healAmount,
            0f,
            maxHealth
        );

        PrintPlayerHealth();
    }

    public void TakeDamage()
    {
        playerHealth = Mathf.Max(0f, playerHealth - damage);
        PrintPlayerHealth();
        CheckIfPlayerDead();
    }

    private void PrintPlayerHealth()
    {
        print("Player Health: " + playerHealth);
    }

    private void CheckIfPlayerDead()
    {
        if (playerHealth <= 0f)
            UpdateGameStateToLose();
    }

    private void UpdateGameStateToLose()
    {
        GameManager.Instance.UpdateGameState(GameState.Lose);
    }
}

