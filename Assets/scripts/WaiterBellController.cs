
using UnityEngine;
using UnityEngine.InputSystem;

public class WaiterBellController : MonoBehaviour
{
    [Header("Waiter Bell Animation")]
    public Animator bellAnimator;

    [Header("Button Settings")]
    public int arcadeButtonNumber = 6;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private bool previousButtonState = false;

    void Start()
    {
        if (bellAnimator != null)
            bellAnimator.SetBool("IsRinging", false);

        Debug.Log("Waiter bell ready! Press arcade button 6.");
    }

    void Update()
    {
        bool buttonPressed = GetWaiterBellButton();

        if (buttonPressed && !previousButtonState)
        {
            RingBell();
        }

        // Return to idle when the button is released
        if (!buttonPressed && previousButtonState)
        {
            StopRinging();
        }

        previousButtonState = buttonPressed;
    }

    bool GetWaiterBellButton()
    {
        bool pressed = false;

        Gamepad gamepad = Gamepad.current;

        if (gamepad != null)
        {
            switch (arcadeButtonNumber)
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

        if (allowKeyboardTesting &&
            Keyboard.current != null &&
            Keyboard.current.bKey.isPressed)
        {
            pressed = true;
        }

        return pressed;
    }

    void RingBell()
    {
        if (bellAnimator != null)
            bellAnimator.SetBool("IsRinging", true);

        Debug.Log("WAITER BELL RUNG!");
    }

    void StopRinging()
    {
        if (bellAnimator != null)
            bellAnimator.SetBool("IsRinging", false);
    }
}
