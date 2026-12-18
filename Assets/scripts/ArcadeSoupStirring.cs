
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArcadeSoupStirring : MonoBehaviour
{
    [Header("Soup Animation")]
    public Animator soupAnimator;

    [Header("Soup Progress")]
    public float soupProgress = 0f;
    public float requiredSoupProgress = 100f;
    public float progressPerRevolution = 10f;

    [Header("Progress Bar")]
    public Slider soupProgressBar;

    [Header("Joystick Settings")]
    [Range(0.1f, 1f)]
    public float inputThreshold = 0.5f;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private int currentDirection = 0;
    private int expectedDirection = 0;

    private bool soupIsComplete = false;

    private const int UP = 0;
    private const int RIGHT = 1;
    private const int DOWN = 2;
    private const int LEFT = 3;

    void Start()
    {
        if (soupProgressBar != null)
        {
            soupProgressBar.minValue = 0;
            soupProgressBar.maxValue = requiredSoupProgress;
            soupProgressBar.value = soupProgress;
        }

        if (soupAnimator != null)
            soupAnimator.SetBool("IsStirring", false);

        Debug.Log("Soup pot ready! Stir UP, RIGHT, DOWN, LEFT.");
    }

    void Update()
    {
        // Only allow stirring during the cooking stage.
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Cooking))
        {
            SetStirringAnimation(false);
            return;
        }

        if (soupIsComplete)
            return;

        int direction = GetStirringDirection();

        SetStirringAnimation(direction != -1);

        // Require the joystick to return to neutral between directions.
        if (direction == -1)
        {
            currentDirection = -1;
            return;
        }

        if (direction == currentDirection)
            return;

        currentDirection = direction;

        if (direction == expectedDirection)
        {
            expectedDirection++;

            if (expectedDirection > LEFT)
            {
                CompleteRevolution();
                expectedDirection = UP;
            }
        }
        else
        {
            // Restart the sequence if the wrong direction is used.
            expectedDirection = direction == UP ? RIGHT : UP;
        }
    }

    int GetStirringDirection()
    {
        Vector2 input = Vector2.zero;

        // Read ONLY the assigned pot joystick.
        if (ControllerManager.Instance != null)
        {
            Gamepad potController =
                ControllerManager.Instance.GetPotGamepad();

            if (potController != null)
            {
                Vector2 stick = potController.leftStick.ReadValue();
                Vector2 dpad = potController.dpad.ReadValue();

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

            else if (Keyboard.current.rightArrowKey.isPressed ||
                     Keyboard.current.dKey.isPressed)
                input = Vector2.right;

            else if (Keyboard.current.downArrowKey.isPressed ||
                     Keyboard.current.sKey.isPressed)
                input = Vector2.down;

            else if (Keyboard.current.leftArrowKey.isPressed ||
                     Keyboard.current.aKey.isPressed)
                input = Vector2.left;
        }

        if (input.magnitude < inputThreshold)
            return -1;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return input.x > 0 ? RIGHT : LEFT;

        return input.y > 0 ? UP : DOWN;
    }

    void CompleteRevolution()
    {
        soupProgress += progressPerRevolution;

        soupProgress = Mathf.Clamp(
            soupProgress, 0f, requiredSoupProgress);

        if (soupProgressBar != null)
            soupProgressBar.value = soupProgress;

        Debug.Log("Soup progress: " + soupProgress + "%");

        if (soupProgress >= requiredSoupProgress)
            FinishSoup();
    }

    void SetStirringAnimation(bool isStirring)
    {
        if (soupAnimator != null)
            soupAnimator.SetBool("IsStirring", isStirring);
    }

    void FinishSoup()
    {
        soupIsComplete = true;

        SetStirringAnimation(false);

        Debug.Log("SOUP IS READY!");

        // Unlock the plate stage.
        CookingOrderManager.Instance.CompleteCooking();
    }

    public void ResetCooking()
    {
        soupProgress = 0f;
        expectedDirection = UP;
        currentDirection = -1;
        soupIsComplete = false;

        if (soupProgressBar != null)
            soupProgressBar.value = 0f;

        SetStirringAnimation(false);

        Debug.Log("Soup cooking reset!");
    }
}
