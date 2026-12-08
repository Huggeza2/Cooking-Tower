
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SinkWashingController : MonoBehaviour
{
    [Header("Sink Animation")]
    public Animator sinkAnimator;

    [Header("Washing Settings")]
    public float washingDuration = 5f;
    public float washingProgress = 0f;

    [Header("Progress Bar")]
    public Slider washingProgressBar;

    [Header("Button Settings")]
    public int arcadeButtonIndex = 2;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private float washingTimer = 0f;
    private bool vegetablesAreWashed = false;

    void Start()
    {
        if (washingProgressBar != null)
        {
            washingProgressBar.minValue = 0f;
            washingProgressBar.maxValue = washingDuration;
            washingProgressBar.value = 0f;
        }

        if (sinkAnimator != null)
            sinkAnimator.SetBool("IsWashing", false);

        Debug.Log("Sink washing system ready! Hold button index 2 for 5 seconds.");
    }

    void Update()
    {
        if (vegetablesAreWashed)
            return;

        bool buttonHeld = GetSinkButton();

        if (buttonHeld)
        {
            washingTimer += Time.deltaTime;

            if (sinkAnimator != null)
                sinkAnimator.SetBool("IsWashing", true);

            if (washingProgressBar != null)
                washingProgressBar.value = washingTimer;

            if (washingTimer >= washingDuration)
                FinishWashing();
        }
        else
        {
            washingTimer = 0f;

            if (sinkAnimator != null)
                sinkAnimator.SetBool("IsWashing", false);

            if (washingProgressBar != null)
                washingProgressBar.value = 0f;
        }
    }

    bool GetSinkButton()
    {
        bool pressed = false;

        // Read button index 2 from the arcade encoder gamepad
        Gamepad gamepad = Gamepad.current;

        if (gamepad != null)
        {
            switch (arcadeButtonIndex)
            {
                case 0:
                    pressed = gamepad.buttonSouth.isPressed;
                    break;

                case 1:
                    pressed = gamepad.buttonEast.isPressed;
                    break;

                case 2:
                    pressed = gamepad.buttonWest.isPressed;
                    break;

                case 3:
                    pressed = gamepad.buttonNorth.isPressed;
                    break;

                case 4:
                    pressed = gamepad.leftShoulder.isPressed;
                    break;

                case 5:
                    pressed = gamepad.rightShoulder.isPressed;
                    break;

                case 6:
                    pressed = gamepad.startButton.isPressed;
                    break;

                case 7:
                    pressed = gamepad.selectButton.isPressed;
                    break;
            }
        }

        // Space bar for keyboard testing
        if (allowKeyboardTesting &&
            Keyboard.current != null &&
            Keyboard.current.spaceKey.isPressed)
        {
            pressed = true;
        }

        return pressed;
    }

    void FinishWashing()
    {
        washingTimer = washingDuration;
        washingProgress = 100f;
        vegetablesAreWashed = true;

        if (washingProgressBar != null)
            washingProgressBar.value = washingDuration;

        if (sinkAnimator != null)
            sinkAnimator.SetBool("IsWashing", false);

        Debug.Log("VEGETABLES ARE WASHED!");
    }

    public void ResetWashing()
    {
        washingTimer = 0f;
        washingProgress = 0f;
        vegetablesAreWashed = false;

        if (washingProgressBar != null)
            washingProgressBar.value = 0f;

        if (sinkAnimator != null)
            sinkAnimator.SetBool("IsWashing", false);

        Debug.Log("Sink washing reset!");
    }
}
