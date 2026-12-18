
using UnityEngine;
using UnityEngine.InputSystem;

public class WaiterBellController : MonoBehaviour
{
    [Header("Waiter Bell Animation")]
    public Animator waiterBellAnimator;

    [Header("Arcade Button")]
    public int arcadeButtonNumber = 1;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;
    public Key testKey = Key.E;

    private bool previousButtonState = false;
    private bool orderServed = false;

    void Start()
    {
        if (waiterBellAnimator != null)
            waiterBellAnimator.SetBool("IsRinging", false);

        Debug.Log("Waiter bell ready! Waiting for the plate.");
    }

    void Update()
    {
        // Only allow ringing during the serving stage.
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Serving))
        {
            SetRingingAnimation(false);
            previousButtonState = GetWaiterButtonPressed();
            return;
        }

        if (orderServed)
            return;

        bool buttonPressed = GetWaiterButtonPressed();

        SetRingingAnimation(buttonPressed);

        // Complete the order on the initial button press.
        if (buttonPressed && !previousButtonState)
        {
            FinishServing();
        }

        previousButtonState = buttonPressed;
    }

    bool GetWaiterButtonPressed()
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
            Keyboard.current[testKey].isPressed)
        {
            pressed = true;
        }

        return pressed;
    }

    void SetRingingAnimation(bool isRinging)
    {
        if (waiterBellAnimator != null)
            waiterBellAnimator.SetBool("IsRinging", isRinging);
    }

    void FinishServing()
    {
        orderServed = true;

        Debug.Log("ORDER SERVED! COOKING SEQUENCE COMPLETE!");

        // Finish the entire cooking order.
        CookingOrderManager.Instance.CompleteServing();
    }

    public void ResetWaiterBell()
    {
        orderServed = false;
        previousButtonState = false;

        SetRingingAnimation(false);

        Debug.Log("Waiter bell reset!");
    }
}
