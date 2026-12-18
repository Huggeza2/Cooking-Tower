
using UnityEngine;
using UnityEngine.InputSystem;

public class PlateLoadingController : MonoBehaviour
{
    [Header("Plate Sprites")]
    public SpriteRenderer plateSpriteRenderer;

    [Tooltip("Add 4 sprites in order: Empty, Stage 1, Stage 2, Full Plate.")]
    public Sprite[] plateStages = new Sprite[4];

    [Header("Arcade Button")]
    public int arcadeButtonNumber = 3;

    [Header("Keyboard Testing")]
    public bool allowKeyboardTesting = true;
    public Key testKey = Key.E;

    private int currentStage = 0;
    private bool previousButtonState = false;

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

        Debug.Log("Plate ready! Press its dedicated button to add food.");
    }

    void Update()
    {
        bool buttonPressed = GetPlateButtonPressed();

        // Register only the initial press, not a held button.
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

        if (allowKeyboardTesting && Keyboard.current != null)
        {
            if (Keyboard.current[testKey].isPressed)
                pressed = true;
        }

        return pressed;
    }

    void AddFoodToPlate()
    {
        if (currentStage >= 3)
        {
            Debug.Log("Plate is already full!");
            return;
        }

        currentStage++;

        UpdatePlateSprite();

        Debug.Log("Plate loading stage: " + currentStage + "/3");

        if (currentStage == 3)
        {
            Debug.Log("PLATE IS READY!");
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

    public void ResetPlate()
    {
        currentStage = 0;
        previousButtonState = false;

        UpdatePlateSprite();

        Debug.Log("Plate reset!");
    }
}
