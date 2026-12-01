
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerManager : MonoBehaviour
{
    public static ControllerManager Instance;

    [Header("Assigned Controllers")]
    public Gamepad potGamepad;
    public Gamepad fryingPanGamepad;

    [Header("Calibration Settings")]
    public float inputThreshold = 0.6f;

    private bool assigningPot = false;
    private bool assigningFryingPan = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Debug.Log("CONTROLLER MANAGER READY!");
        Debug.Log("Press P to assign the POT joystick.");
        Debug.Log("Press F to assign the FRYING PAN joystick.");
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Start pot calibration
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            assigningPot = true;
            assigningFryingPan = false;

            Debug.Log("Move the POT joystick now!");
        }

        // Start frying pan calibration
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            assigningFryingPan = true;
            assigningPot = false;

            Debug.Log("Move the FRYING PAN joystick now!");
        }

        if (!assigningPot && !assigningFryingPan)
            return;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            Vector2 stick = gamepad.leftStick.ReadValue();
            Vector2 dpad = gamepad.dpad.ReadValue();

            Vector2 input = stick.magnitude > dpad.magnitude
                ? stick
                : dpad;

            if (input.magnitude < inputThreshold)
                continue;

            // Assign pot controller
            if (assigningPot)
            {
                if (gamepad == fryingPanGamepad)
                {
                    Debug.LogWarning(
                        "That controller is already assigned to the frying pan!");
                    continue;
                }

                potGamepad = gamepad;
                assigningPot = false;

                Debug.Log("POT CONTROLLER ASSIGNED: " +
                          gamepad.displayName);

                break;
            }

            // Assign frying pan controller
            if (assigningFryingPan)
            {
                if (gamepad == potGamepad)
                {
                    Debug.LogWarning(
                        "That controller is already assigned to the pot!");
                    continue;
                }

                fryingPanGamepad = gamepad;
                assigningFryingPan = false;

                Debug.Log("FRYING PAN CONTROLLER ASSIGNED: " +
                          gamepad.displayName);

                break;
            }
        }
    }

    public Gamepad GetPotGamepad()
    {
        return potGamepad;
    }

    public Gamepad GetFryingPanGamepad()
    {
        return fryingPanGamepad;
    }

    public void ResetAssignments()
    {
        potGamepad = null;
        fryingPanGamepad = null;

        assigningPot = false;
        assigningFryingPan = false;

        Debug.Log("Controller assignments cleared!");
    }
}
