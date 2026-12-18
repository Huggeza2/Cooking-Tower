
using UnityEngine;
using UnityEngine.InputSystem;

public class CuttingBoardController : MonoBehaviour
{
    [Header("Cutting Board Animation")]
    public Animator cuttingBoardAnimator;

    [Header("Cutting Settings")]
    public int requiredChops = 10;

    [Header("Arcade Button")]
    public int arcadeButtonNumber = 0;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;

    private int currentChops = 0;
    private bool previousButtonState = false;
    private bool cuttingComplete = false;

    void Start()
    {
        if (cuttingBoardAnimator != null)
            cuttingBoardAnimator.Play("CuttingBoardIDLE");

        Debug.Log("Cutting board ready! Chop 10 times.");
    }

    void Update()
    {
        bool buttonPressed = GetCuttingButtonPressed();

        // Only allow chopping after washing is complete.
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Cutting))
        {
            previousButtonState = buttonPressed;
            return;
        }

        if (cuttingComplete)
            return;

        // Count one chop for each new button press.
        if (buttonPressed && !previousButtonState)
        {
            ChopVegetable();
        }

        previousButtonState = buttonPressed;
    }

    bool GetCuttingButtonPressed()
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

    void ChopVegetable()
    {
        currentChops++;

        Debug.Log("Chop " + currentChops + "/" + requiredChops);

        // Restart the cutting animation for each individual chop.
        if (cuttingBoardAnimator != null)
        {
            cuttingBoardAnimator.Play(
                "CuttingBoardCutting", 0, 0f);
        }

        if (currentChops >= requiredChops)
        {
            FinishCutting();
        }
    }

    void FinishCutting()
    {
        cuttingComplete = true;

        if (cuttingBoardAnimator != null)
        {
            cuttingBoardAnimator.Play("CuttingBoardIDLE");
        }

        Debug.Log("CUTTING COMPLETE!");

        // Unlock the cooking stage.
        CookingOrderManager.Instance.CompleteCutting();
    }

    public void ResetCutting()
    {
        currentChops = 0;
        previousButtonState = false;
        cuttingComplete = false;

        if (cuttingBoardAnimator != null)
            cuttingBoardAnimator.Play("CuttingBoardIDLE");

        Debug.Log("Cutting board reset!");
    }
}
