using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FryingPanStirring : MonoBehaviour
{
    [Header("Pan Animation")]
    public Animator panAnimator;
    [Tooltip("Duration in seconds to keep IsFrying active per valid stir")]
    public float fryingAnimDuration = 0.25f;

    [Header("Stirring Progress")]
    public float stirProgress = 0f;
    public float requiredProgress = 100f;
    public float progressPerStir = 10f;

    [Header("Progress Bar (Optional)")]
    public Slider progressBar;

    [Header("Input Settings")]
    [Range(0.1f, 1f)]
    public float inputThreshold = 0.5f;

    public float sequenceTimeout = 2f;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    // 0 = Up, 2 = Down
    private int expectedDirection = 0;
    private int previousDirection = -1;
    private float lastInputTime = 0f;
    private float fryingAnimTimer = 0f;
    private bool isComplete = false;

    void Start()
    {
        if (progressBar != null)
        {
            progressBar.minValue = 0;
            progressBar.maxValue = requiredProgress;
            progressBar.value = stirProgress;
        }

        if (panAnimator != null)
        {
            panAnimator.SetBool("IsFrying", false);
        }

        Debug.Log("Frying pan stirring system ready!");
    }

    void Update()
    {
        if (isComplete)
        {
            if (panAnimator != null)
                panAnimator.SetBool("IsFrying", false);
            return;
        }

        int newDirection = GetNewlyTriggeredDirection();

        if (newDirection != -1)
        {
            if (newDirection == expectedDirection)
            {
                RegisterCorrectDirection(newDirection);
                fryingAnimTimer = fryingAnimDuration;
            }
            else if (newDirection == 0 || newDirection == 2)
            {
                // Wrong direction resets to Up; only count Up if Up was newly pressed
                ResetSequence();
                if (newDirection == 0)
                {
                    RegisterCorrectDirection(0);
                    fryingAnimTimer = fryingAnimDuration;
                }
            }
        }

        if (isComplete)
        {
            if (panAnimator != null)
                panAnimator.SetBool("IsFrying", false);
            return;
        }

        if (fryingAnimTimer > 0f)
        {
            fryingAnimTimer -= Time.deltaTime;
        }

        if (panAnimator != null)
        {
            panAnimator.SetBool("IsFrying", fryingAnimTimer > 0f);
        }

        if (Time.time - lastInputTime > sequenceTimeout && stirProgress > 0f)
        {
            ResetSequence();
        }
    }

    int GetNewlyTriggeredDirection()
    {
        int triggered = -1;

        if (allowKeyboardTesting && Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
                triggered = 0;
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
                triggered = 2;
        }

        if (triggered != -1)
            return triggered;

        Vector2 input = Vector2.zero;

        if (Gamepad.current != null)
        {
            Vector2 dpad = Gamepad.current.dpad.ReadValue();
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            input = dpad.magnitude > stick.magnitude ? dpad : stick;
        }
        else if (Joystick.current != null)
        {
            input = Joystick.current.stick.ReadValue();
        }

        int currentHeldDirection = -1;
        if (input.magnitude >= inputThreshold && Mathf.Abs(input.y) > Mathf.Abs(input.x))
        {
            currentHeldDirection = input.y > 0 ? 0 : 2;
        }

        // Only trigger when transitioning from neutral (-1) or opposite direction into a new direction
        if (currentHeldDirection != -1 && currentHeldDirection != previousDirection)
        {
            triggered = currentHeldDirection;
        }

        previousDirection = currentHeldDirection;
        return triggered;
    }

    void RegisterCorrectDirection(int direction)
    {
        lastInputTime = Time.time;

        stirProgress += progressPerStir;
        stirProgress = Mathf.Clamp(stirProgress, 0f, requiredProgress);

        if (progressBar != null)
            progressBar.value = stirProgress;

        Debug.Log("Stir direction correct: " + (direction == 0 ? "Up" : "Down"));
        Debug.Log("Stir progress: " + stirProgress + "%");

        if (stirProgress >= requiredProgress)
        {
            FinishStirring();
        }
        else
        {
            expectedDirection = (direction == 0) ? 2 : 0;
        }
    }

    void ResetSequence()
    {
        expectedDirection = 0;
        lastInputTime = Time.time;
        Debug.Log("Sequence reset. Start again with Up.");
    }

    void FinishStirring()
    {
        isComplete = true;
        fryingAnimTimer = 0f;

        if (panAnimator != null)
        {
            panAnimator.SetBool("IsFrying", false);
        }

        Debug.Log("FRYING PAN STIRRING COMPLETE!");
    }

    public void ResetCooking()
    {
        stirProgress = 0f;
        expectedDirection = 0;
        previousDirection = -1;
        fryingAnimTimer = 0f;
        isComplete = false;

        if (progressBar != null)
            progressBar.value = 0;

        if (panAnimator != null)
        {
            panAnimator.SetBool("IsFrying", false);
        }

        Debug.Log("Cooking reset!");
    }
}