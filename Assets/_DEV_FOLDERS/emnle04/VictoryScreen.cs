using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private string mainMenuScene = "MainMenu";
    private AudioSource winSound;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        ShowVictoryScreen();
    }

    public void ShowVictoryScreen()
    {
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
        winSound.PlayOneShot(SoundManager.sfx.sounds[13], 0.5f);
        
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void OnEnable()
    {
        winSound = victoryPanel.AddComponent<AudioSource>();
    }
}