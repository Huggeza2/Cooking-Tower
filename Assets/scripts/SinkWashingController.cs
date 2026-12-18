
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SinkWashingController : MonoBehaviour
{
    [Header("Washing Animation")]
    public Animator washingAnimator;

    [Header("Washing Settings")]
    public float washingDuration = 5f;

    [Header("Progress Bar")]
    public Slider washingProgressBar;

    [Header("Arcade Button")]
    public int arcadeButtonNumber = 2;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private float washingTimer = 0f;
    private bool washingComplete = false;

    private bool previousButtonState = false;

    void Start()
    {
        if (washingProgressBar != null)
        {
            washingProgressBar.minValue = 0f;
            washingProgressBar.maxValue = washingDuration;
            washingProgressBar.value = 0f;
        }

        if (washingAnimator != null)
            washingAnimator.SetBool("IsWashing", false);

        Debug.Log("Sink ready! Wash the ingredients.");
    }

    void Update()
    {
        // Only allow washing during the washing stage.
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Washing))
        {
            SetWashingAnimation(false);
            return;
        }

        if (washingComplete)
            return;

        bool buttonPressed = GetWashingButtonPressed();

        if (buttonPressed)
        {
            washingTimer += Time.deltaTime;

            if (washingProgressBar != null)
                washingProgressBar.value = washingTimer;

            SetWashingAnimation(true);

            if (washingTimer >= washingDuration)
                FinishWashing();
        }
        else
        {
            // Releasing early resets washing progress.
            washingTimer = 0f;

            if (washingProgressBar != null)
                washingProgressBar.value = 0f;

            SetWashingAnimation(false);
        }

        previousButtonState = buttonPressed;
    }

    bool GetWashingButtonPressed()
    {
        bool pressed = false;

        Gamepad gamepad = Gamepad.current;

        if (gamepad != null)
        {
            switch (arcadeButtonNumber)
            {
                case 0: pressed = gamepad.buttonSouth.isPressed; break;
                case 1: pressed = gamepad.buttonEast.isPressed; break;
                case 2: pressed = gamepad.buttonWest.isPressed; break;
                case 3: pressed = gamepad.buttonNorth.isPressed; break;
                case 4: pressed = gamepad.leftShoulder.isPressed; break;
                case 5: pressed = gamepad.rightShoulder.isPressed; break;
                case 6: pressed = gamepad.startButton.isPressed; break;
                case 7: pressed = gamepad.selectButton.isPressed; break;
            }
        }

        if (allowKeyboardTesting &&
            Keyboard.current != null &&
            Keyboard.current.spaceKey.isPressed)
        {
            pressed = true;
        }

        return pressed;
    }

    void SetWashingAnimation(bool isWashing)
    {
        if (washingAnimator != null)
            washingAnimator.SetBool("IsWashing", isWashing);
    }

    void FinishWashing()
    {
        washingComplete = true;
        washingTimer = washingDuration;

        if (washingProgressBar != null)
            washingProgressBar.value = washingDuration;

        SetWashingAnimation(false);

        Debug.Log("WASHING COMPLETE!");

        // Unlock the cutting board.
        CookingOrderManager.Instance.CompleteWashing();
    }

    public void ResetWashing()
    {
        washingTimer = 0f;
        washingComplete = false;
        previousButtonState = false;

        if (washingProgressBar != null)
            washingProgressBar.value = 0f;

        SetWashingAnimation(false);

        Debug.Log("Washing reset!");
    }
}
