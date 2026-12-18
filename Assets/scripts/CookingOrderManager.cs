
using UnityEngine;

public class CookingOrderManager : MonoBehaviour
{
    public static CookingOrderManager Instance;

    public enum CookingStage
    {
        Washing,
        Cutting,
        Cooking,
        Plating,
        Serving,
        Complete
    }

    [Header("Current Order")]
    public CookingStage currentStage = CookingStage.Washing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Debug.Log("NEW ORDER STARTED!");
        Debug.Log("Current station: Sink - Wash the ingredients.");
    }

    // Check whether a station is currently allowed to receive input.
    public bool CanUseStation(CookingStage station)
    {
        return currentStage == station;
    }

    // Called when washing is finished.
    public void CompleteWashing()
    {
        if (!CanUseStation(CookingStage.Washing))
            return;

        AdvanceTo(CookingStage.Cutting);
    }

    // Called when chopping is finished.
    public void CompleteCutting()
    {
        if (!CanUseStation(CookingStage.Cutting))
            return;

        AdvanceTo(CookingStage.Cooking);
    }

    // Called when EITHER the pot OR frying pan is finished.
    public void CompleteCooking()
    {
        if (!CanUseStation(CookingStage.Cooking))
            return;

        AdvanceTo(CookingStage.Plating);
    }

    // Called when the plate is fully loaded.
    public void CompletePlating()
    {
        if (!CanUseStation(CookingStage.Plating))
            return;

        AdvanceTo(CookingStage.Serving);
    }

    // Called when the waiter bell is pressed.
    public void CompleteServing()
    {
        if (!CanUseStation(CookingStage.Serving))
            return;

        AdvanceTo(CookingStage.Complete);
    }

    private void AdvanceTo(CookingStage nextStage)
    {
        currentStage = nextStage;

        Debug.Log("ORDER PROGRESS: " + currentStage);

        switch (currentStage)
        {
            case CookingStage.Cutting:
                Debug.Log("Washing complete! Move to the cutting board.");
                break;

            case CookingStage.Cooking:
                Debug.Log("Cutting complete! Use the pot OR frying pan.");
                break;

            case CookingStage.Plating:
                Debug.Log("Cooking complete! Move to the plate.");
                break;

            case CookingStage.Serving:
                Debug.Log("Plate complete! Ring the waiter bell.");
                break;

            case CookingStage.Complete:
                Debug.Log("ORDER COMPLETE! FOOD SERVED!");
                break;
        }
    }

    // Start a fresh order.
    public void ResetOrder()
    {
        currentStage = CookingStage.Washing;
        Debug.Log("NEW ORDER STARTED! Begin at the sink.");
    }
}
