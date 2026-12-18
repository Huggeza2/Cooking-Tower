
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArcadeFryingPan : MonoBehaviour
{
    [Header("Frying Pan Animation")]
    public Animator fryingPanAnimator;

    [Header("Frying Progress")]
    public float fryingProgress = 0f;
    public float requiredFryingProgress = 100f;
    public float progressPerMovement = 10f;

    [Header("Progress Bar")]
    public Slider fryingProgressBar;

    [Header("Joystick Settings")]
    [Range(0.1f, 1f)]
    public float inputThreshold = 0.5f;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private bool forwardRegistered = false;
    private bool fryingIsComplete = false;

    private const int NEUTRAL = -1;
    private const int FORWARD = 0;
    private const int BACKWARD = 2;

    void Start()
    {
        if (fryingProgressBar != null)
        {
            fryingProgressBar.minValue = 0;
            fryingProgressBar.maxValue = requiredFryingProgress;
            fryingProgressBar.value = fryingProgress;
        }

        if (fryingPanAnimator != null)
            fryingPanAnimator.SetBool("IsFrying", false);

        Debug.Log("Frying pan ready! Move forward and backward.");
    }

    void Update()
    {
        // Only allow frying during the cooking stage.
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Cooking))
        {
            SetFryingAnimation(false);
            return;
        }

        if (fryingIsComplete)
            return;

        int direction = GetFryingDirection();

        SetFryingAnimation(direction != NEUTRAL);

        if (direction == FORWARD)
        {
            if (!forwardRegistered)
            {
                forwardRegistered = true;
                Debug.Log("Forward movement registered!");
            }
        }
        else if (direction == BACKWARD)
        {
            if (forwardRegistered)
            {
                CompleteFryingMovement();
                forwardRegistered = false;
            }
        }
    }

    int GetFryingDirection()
    {
        Vector2 input = Vector2.zero;

        // Read ONLY the assigned frying pan joystick.
        if (ControllerManager.Instance != null)
        {
            Gamepad fryingPanController =
                ControllerManager.Instance.GetFryingPanGamepad();

            if (fryingPanController != null)
            {
                Vector2 stick = fryingPanController.leftStick.ReadValue();
                Vector2 dpad = fryingPanController.dpad.ReadValue();

                input = stick.magnitude > dpad.magnitude
                    ? stick
                    : dpad;
            }
        }

        // Keyboard testing.
        if (allowKeyboardTesting &&
            input.magnitude < inputThreshold &&
            Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.isPressed ||
                Keyboard.current.wKey.isPressed)
                input = Vector2.up;

            else if (Keyboard.current.downArrowKey.isPressed ||
                     Keyboard.current.sKey.isPressed)
                input = Vector2.down;
        }

        if (input.magnitude < inputThreshold)
            return NEUTRAL;

        if (input.y > 0)
            return FORWARD;

        if (input.y < 0)
            return BACKWARD;

        return NEUTRAL;
    }

    void CompleteFryingMovement()
    {
        fryingProgress += progressPerMovement;

        fryingProgress = Mathf.Clamp(
            fryingProgress, 0f, requiredFryingProgress);

        if (fryingProgressBar != null)
            fryingProgressBar.value = fryingProgress;

        Debug.Log("Frying progress: " + fryingProgress + "%");

        if (fryingProgress >= requiredFryingProgress)
            FinishFrying();
    }

    void SetFryingAnimation(bool isFrying)
    {
        if (fryingPanAnimator != null)
            fryingPanAnimator.SetBool("IsFrying", isFrying);
    }

    void FinishFrying()
    {
        fryingIsComplete = true;

        SetFryingAnimation(false);

        Debug.Log("FOOD IS READY!");

        // Unlock the plate stage.
        CookingOrderManager.Instance.CompleteCooking();
    }

    public void ResetFrying()
    {
        fryingProgress = 0f;
        forwardRegistered = false;
        fryingIsComplete = false;

        if (fryingProgressBar != null)
            fryingProgressBar.value = 0f;

        SetFryingAnimation(false);

        Debug.Log("Frying reset!");
    }
}
