using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Self-contained main menu using Unity's built-in immediate-mode GUI.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "blender_test";

    [Header("Logo")]
    [SerializeField] private Texture2D logoTexture;

    [Header("Background")]
    [SerializeField] private bool showGameplaySceneBackground = true;
    [SerializeField] private string menuCameraName = "MenuCamera";
    [SerializeField] private bool disableGameplayScriptsWhileMenuOpen = true;

    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;

    private void Start()
    {
        UnlockMenuCursor();

        if (showGameplaySceneBackground)
            StartCoroutine(LoadGameplayBackground());
    }

    private static void UnlockMenuCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void LockGameplayCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private IEnumerator LoadGameplayBackground()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
            yield break;

        Scene backgroundScene = SceneManager.GetSceneByName(gameplaySceneName);

        if (!backgroundScene.isLoaded)
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(
                gameplaySceneName,
                LoadSceneMode.Additive);

            if (loadOperation == null)
            {
                Debug.LogError("MainMenuController: Could not load the gameplay scene as a background. " +
                               "Make sure it is included in Build Settings.");
                yield break;
            }

            yield return loadOperation;
            backgroundScene = SceneManager.GetSceneByName(gameplaySceneName);
        }
        Camera menuCamera = null;

        foreach (GameObject rootObject in backgroundScene.GetRootGameObjects())
        {
            Camera[] cameras = rootObject.GetComponentsInChildren<Camera>(true);
            foreach (Camera camera in cameras)
            {
                if (camera.name == menuCameraName)
                    menuCamera = camera;
            }
        }

        if (menuCamera != null)
        {
            // The camera may be disabled in the gameplay scene by default.
            // Enable its GameObject as well as its Camera component.
            menuCamera.gameObject.SetActive(true);

            foreach (GameObject rootObject in backgroundScene.GetRootGameObjects())
            {
                Camera[] cameras = rootObject.GetComponentsInChildren<Camera>(true);
                foreach (Camera camera in cameras)
                    camera.enabled = camera == menuCamera;
            }
        }
        else
        {
            Debug.LogWarning("MainMenuController: No camera named '" + menuCameraName +
                             "' was found. The gameplay scene's existing cameras remain enabled.");
        }

        if (disableGameplayScriptsWhileMenuOpen)
            DisableGameplayScripts(backgroundScene);

        UnlockMenuCursor();

        Debug.Log("MainMenuController: Gameplay scene loaded as the menu background.");
    }

    private static void DisableGameplayScripts(Scene scene)
    {
        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            MonoBehaviour[] scripts = rootObject.GetComponentsInChildren<MonoBehaviour>(true);
            foreach (MonoBehaviour script in scripts)
            {
                if (script != null)
                    script.enabled = false;
            }
        }
    }

    private void OnGUI()
    {
        EnsureStyles();

        float menuWidth = Mathf.Min(420f, Screen.width - 40f);
        float left = (Screen.width - menuWidth) * 0.5f;
        float centerY = Screen.height * 0.5f;

        Rect logoRect = new Rect(left, centerY - 190f, menuWidth, 120f);
        if (logoTexture != null)
        {
            GUI.DrawTexture(logoRect, logoTexture, ScaleMode.ScaleToFit, true);
        }
        else
        {
            GUI.Box(logoRect, "DROP GAME LOGO PNG HERE", titleStyle);
        }

        if (GUI.Button(new Rect(left, centerY - 45f, menuWidth, 60f), "PLAY", buttonStyle))
            PlayGame();

        if (GUI.Button(new Rect(left, centerY + 35f, menuWidth, 60f), "QUIT", buttonStyle))
            QuitGame();
    }

    private void EnsureStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22
        };
        titleStyle.normal.textColor = Color.white;
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 22 };
    }

    public void PlayGame()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("MainMenuController: Gameplay Scene Name is empty.");
            return;
        }

        LockGameplayCursor();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game.");
        Application.Quit();
    }
}
