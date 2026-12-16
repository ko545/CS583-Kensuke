using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Purpose: Handle mouse movement
public class Look : MonoBehaviour
{
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float lookAngleLimit = 90f;

    private Camera mainCamera;
    private float lookAngle = 0.0f;

    private bool IsMainMenuOpen()
    {
        return SceneManager.GetActiveScene().name == "MainMenu";
    }

    private void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();

        // Do not lock the cursor while the main menu is active.
        if (!IsMainMenuOpen())
            LockGameplayCursor();
    }

    private void Update()
    {
        // Ignore mouse input while the main menu is active.
        if (IsMainMenuOpen())
            return;

        if (Mouse.current == null)
            return;

        Vector2 mouseDelta = new Vector2(
            Mouse.current.delta.x.ReadValue(),
            Mouse.current.delta.y.ReadValue()
        );

        HandleLooking(mouseDelta);
    }

    private void HandleLooking(Vector2 mouseDelta)
    {
        lookAngle += -mouseDelta.y * lookSensitivity;
        lookAngle = Mathf.Clamp(
            lookAngle,
            -lookAngleLimit,
            lookAngleLimit
        );

        mainCamera.transform.localRotation =
            Quaternion.Euler(lookAngle, 0, 0);

        transform.rotation *=
            Quaternion.Euler(0, mouseDelta.x * lookSensitivity, 0);
    }

    private void LockGameplayCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}