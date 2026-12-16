using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Displays the player's health in the top-left corner of the screen.
/// Attach this to the player or another object in the gameplay scene.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health playerHealth;

    [Header("Health Bar Size")]
    [SerializeField] private int barWidth = 300;
    [SerializeField] private int barHeight = 28;
    [SerializeField] private int screenMargin = 24;

    private GUIStyle labelStyle;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponentInParent<Health>();
    }

    private void OnGUI()
    {
        // Do not display the gameplay HUD while the main menu is active.
        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;

        if (playerHealth == null || playerHealth.GetMaxHealth() <= 0f)
            return;

        EnsureStyle();

        float currentHealth = Mathf.Clamp(
            playerHealth.GetHealth(),
            0f,
            playerHealth.GetMaxHealth()
        );

        float healthPercent =
            currentHealth / playerHealth.GetMaxHealth();

        Rect backgroundRect = new Rect(
            screenMargin,
            screenMargin,
            barWidth,
            barHeight
        );

        Rect healthRect = new Rect(
            screenMargin,
            screenMargin,
            barWidth * healthPercent,
            barHeight
        );

        GUI.color = new Color(0.12f, 0.02f, 0.02f, 0.95f);
        GUI.DrawTexture(backgroundRect, Texture2D.whiteTexture);

        GUI.color = GetHealthColor(healthPercent);
        GUI.DrawTexture(healthRect, Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(
            new Rect(
                screenMargin,
                screenMargin,
                barWidth,
                barHeight
            ),
            Mathf.CeilToInt(currentHealth) + " / " +
            Mathf.CeilToInt(playerHealth.GetMaxHealth()),
            labelStyle
        );

        GUI.color = Color.white;
    }

    private Color GetHealthColor(float healthPercent)
    {
        if (healthPercent <= 0.25f)
            return new Color(0.85f, 0.05f, 0.03f, 1f);

        if (healthPercent <= 0.5f)
            return new Color(0.95f, 0.55f, 0.03f, 1f);

        return new Color(0.1f, 0.75f, 0.2f, 1f);
    }

    private void EnsureStyle()
    {
        if (labelStyle != null)
            return;

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 24
        };

        labelStyle.normal.textColor = Color.white;
    }
}
