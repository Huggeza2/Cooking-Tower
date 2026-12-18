
using UnityEngine;
using UnityEngine.InputSystem;

public class PlateLoadingController : MonoBehaviour
{
    [Header("Plate Sprites")]
    public SpriteRenderer plateSpriteRenderer;

    [Tooltip("4 sprites: Empty, Stage 1, Stage 2, Full Plate.")]
    public Sprite[] plateStages = new Sprite[4];

    [Header("Arcade Button")]
    public int arcadeButtonNumber = 3;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;
    public Key testKey = Key.E;

    private int currentStage = 0;
    private int buttonPresses = 0;
    private bool previousButtonState = false;
    private bool plateComplete = false;

    private const int REQUIRED_PRESSES = 3;

    void Start()
    {
        if (plateStages == null || plateStages.Length != 4)
        {
            Debug.LogError("Plate needs exactly 4 sprites!");
            return;
        }

        if (plateSpriteRenderer == null)
        {
            Debug.LogError("Plate Sprite Renderer is missing!");
            return;
        }

        UpdatePlateSprite();

        Debug.Log("Plate ready! It needs 3 button presses.");
    }

    void Update()
    {
        if (CookingOrderManager.Instance == null ||
            !CookingOrderManager.Instance.CanUseStation(
                CookingOrderManager.CookingStage.Plating))
        {
            previousButtonState = GetPlateButtonPressed();
            return;
        }

        if (plateComplete)
            return;

        bool buttonPressed = GetPlateButtonPressed();

        if (buttonPressed && !previousButtonState)
        {
            AddFoodToPlate();
        }

        previousButtonState = buttonPressed;
    }

    bool GetPlateButtonPressed()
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

    void AddFoodToPlate()
    {
        if (buttonPresses >= REQUIRED_PRESSES)
            return;

        buttonPresses++;
        currentStage = buttonPresses;

        UpdatePlateSprite();

        Debug.Log("Plate button presses: " +
                  buttonPresses + "/" + REQUIRED_PRESSES);

        if (buttonPresses >= REQUIRED_PRESSES)
        {
            FinishPlate();
        }
    }

    void UpdatePlateSprite()
    {
        if (plateSpriteRenderer != null &&
            plateStages != null &&
            currentStage < plateStages.Length &&
            plateStages[currentStage] != null)
        {
            plateSpriteRenderer.sprite = plateStages[currentStage];
        }
    }

    void FinishPlate()
    {
        plateComplete = true;

        Debug.Log("PLATE IS READY!");

        CookingOrderManager.Instance.CompletePlating();
    }

    public void ResetPlate()
    {
        currentStage = 0;
        buttonPresses = 0;
        previousButtonState = false;
        plateComplete = false;

        UpdatePlateSprite();

        Debug.Log("Plate reset!");
    }
}
