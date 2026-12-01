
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
    public float progressPerRevolution = 10f;

    [Header("Frying Progress Bar")]
    public Slider fryingProgressBar;

    [Header("Frying Pan Joystick Settings")]
    [Range(0.1f, 1f)]
    public float inputThreshold = 0.5f;

    public float sequenceTimeout = 2f;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private int sequenceStep = 0;
    private int completedRevolutions = 0;
    private int previousDirection = -1;
    private float lastSequenceTime = 0f;
    private bool fryingIsComplete = false;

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

        Debug.Log("Frying pan system ready!");
    }

    void Update()
    {
        if (fryingIsComplete)
            return;

        int direction = GetFryingPanJoystickDirection();
        bool isFrying = direction != -1;

        if (fryingPanAnimator != null)
            fryingPanAnimator.SetBool("IsFrying", isFrying);

        if (direction != previousDirection)
        {
            if (direction != -1)
                RegisterFryingDirection(direction);

            previousDirection = direction;
        }

        if (sequenceStep > 0 &&
            Time.time - lastSequenceTime > sequenceTimeout)
        {
            sequenceStep = 0;
            Debug.Log("Frying sequence timed out. Start again!");
        }
    }

    int GetFryingPanJoystickDirection()
    {
        Vector2 input = Vector2.zero;

        // Read ONLY the joystick assigned to the frying pan
        if (ControllerManager.Instance != null)
        {
            Gamepad fryingPanController =
                ControllerManager.Instance.GetFryingPanGamepad();

            if (fryingPanController != null)
            {
                Vector2 dpad = fryingPanController.dpad.ReadValue();
                Vector2 stick = fryingPanController.leftStick.ReadValue();

                input = dpad.magnitude > stick.magnitude
                    ? dpad
                    : stick;
            }
        }

        // Keyboard testing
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
            return input.x > 0 ? 1 : 3;

        return input.y > 0 ? 0 : 2;
    }

    void RegisterFryingDirection(int direction)
    {
        lastSequenceTime = Time.time;

        if (sequenceStep == 0)
        {
            if (direction == 0)
            {
                sequenceStep = 1;
                Debug.Log("Frying started!");
            }

            return;
        }

        if (direction == sequenceStep)
        {
            sequenceStep++;

            if (sequenceStep == 4)
            {
                CompleteFryingRevolution();
                sequenceStep = 0;
            }
        }
        else if (direction == 0)
        {
            sequenceStep = 1;
        }
        else
        {
            sequenceStep = 0;
            Debug.Log("Frying sequence reset!");
        }
    }

    void CompleteFryingRevolution()
    {
        completedRevolutions++;

        fryingProgress += progressPerRevolution;
        fryingProgress = Mathf.Clamp(
            fryingProgress, 0f, requiredFryingProgress);

        if (fryingProgressBar != null)
            fryingProgressBar.value = fryingProgress;

        Debug.Log("Frying revolutions: " + completedRevolutions);
        Debug.Log("Frying progress: " + fryingProgress + "%");

        if (fryingProgress >= requiredFryingProgress)
            FinishFrying();
    }

    void FinishFrying()
    {
        fryingIsComplete = true;

        if (fryingPanAnimator != null)
            fryingPanAnimator.SetBool("IsFrying", false);

        Debug.Log("FOOD IS READY!");
    }

    public void ResetFrying()
    {
        fryingProgress = 0f;
        completedRevolutions = 0;
        sequenceStep = 0;
        previousDirection = -1;
        fryingIsComplete = false;

        if (fryingProgressBar != null)
            fryingProgressBar.value = 0;

        if (fryingPanAnimator != null)
            fryingPanAnimator.SetBool("IsFrying", false);

        Debug.Log("Frying reset!");
    }
}
