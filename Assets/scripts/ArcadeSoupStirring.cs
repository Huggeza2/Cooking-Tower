
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArcadeSoupStirring : MonoBehaviour
{
    [Header("Pot Animation")]
    public Animator potAnimator;

    [Header("Soup Progress")]
    public float soupProgress = 0f;
    public float requiredProgress = 100f;
    public float progressPerRevolution = 10f;

    [Header("Progress Bar")]
    public Slider progressBar;

    [Header("Joystick Settings")]
    [Range(0.1f, 1f)]
    public float inputThreshold = 0.5f;

    public float sequenceTimeout = 2f;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private int sequenceStep = 0;
    private int completedRevolutions = 0;
    private int previousDirection = -1;
    private float lastSequenceTime = 0f;
    private bool isComplete = false;

    void Start()
    {
        if (progressBar != null)
        {
            progressBar.minValue = 0;
            progressBar.maxValue = requiredProgress;
            progressBar.value = soupProgress;
        }

        if (potAnimator != null)
            potAnimator.SetBool("IsStirring", false);

        Debug.Log("Soup stirring system ready!");
    }

    void Update()
    {
        if (isComplete)
            return;

        int direction = GetJoystickDirection();
        bool isMoving = direction != -1;

        if (potAnimator != null)
            potAnimator.SetBool("IsStirring", isMoving);

        if (direction != previousDirection)
        {
            if (direction != -1)
                RegisterDirection(direction);

            previousDirection = direction;
        }

        if (sequenceStep > 0 &&
            Time.time - lastSequenceTime > sequenceTimeout)
        {
            sequenceStep = 0;
        }
    }

    int GetJoystickDirection()
    {
        Vector2 input = Vector2.zero;

        // Read ONLY the controller assigned to the pot
        if (ControllerManager.Instance != null)
        {
            Gamepad potController =
                ControllerManager.Instance.GetPotGamepad();

            if (potController != null)
            {
                Vector2 dpad = potController.dpad.ReadValue();
                Vector2 stick = potController.leftStick.ReadValue();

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

    void RegisterDirection(int direction)
    {
        lastSequenceTime = Time.time;

        if (sequenceStep == 0)
        {
            if (direction == 0)
            {
                sequenceStep = 1;
                Debug.Log("Stirring started!");
            }

            return;
        }

        if (direction == sequenceStep)
        {
            sequenceStep++;

            if (sequenceStep == 4)
            {
                CompleteRevolution();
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
            Debug.Log("Sequence reset!");
        }
    }

    void CompleteRevolution()
    {
        completedRevolutions++;

        soupProgress += progressPerRevolution;
        soupProgress = Mathf.Clamp(
            soupProgress, 0f, requiredProgress);

        if (progressBar != null)
            progressBar.value = soupProgress;

        Debug.Log("Revolutions: " + completedRevolutions);
        Debug.Log("Soup progress: " + soupProgress + "%");

        if (soupProgress >= requiredProgress)
            FinishCooking();
    }

    void FinishCooking()
    {
        isComplete = true;

        if (potAnimator != null)
            potAnimator.SetBool("IsStirring", false);

        Debug.Log("SOUP IS READY!");
    }

    public void ResetCooking()
    {
        soupProgress = 0f;
        completedRevolutions = 0;
        sequenceStep = 0;
        previousDirection = -1;
        isComplete = false;

        if (progressBar != null)
            progressBar.value = 0;

        if (potAnimator != null)
            potAnimator.SetBool("IsStirring", false);

        Debug.Log("Cooking reset!");
    }
}
