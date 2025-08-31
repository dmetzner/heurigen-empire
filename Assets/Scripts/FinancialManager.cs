using UnityEngine;

public class FinancialManager : MonoBehaviour
{
    #region Singleton

    private static FinancialManager _instance;

    public static FinancialManager GetInstance()
    {
        return _instance;
    }

    #endregion Singleton

    public int StartBudget;

    [Range(0, float.MaxValue)]
    public float PurchaseRate = 1f;

    [Range(0, float.MaxValue)]
    public float SellingRate = 0.7f;

    private TimeSystem timeSystem;
    public int Budget { get; private set; }

    public void Purchase(int price)
    {
        ChangeBudget(Mathf.RoundToInt(-1 * price * PurchaseRate));
    }

    public void Sell(int price)
    {
        ChangeBudget(Mathf.RoundToInt(price * SellingRate));
    }

    public bool HasEnoughBudget(int price)
    {
        return Budget - price >= 0;
    }

    public void ChangeBudget(int amount)
    {
        Budget += amount;

        if (Budget <= 0)
        {
            Debug.Log("In terms of money, we have no money");
        }
    }

    private void Initialize()
    {
        Budget = StartBudget;
        timeSystem = TimeSystem.GetInstance();
        timeSystem.SubscribeToNewDayEvent(DailyCostBilling);
    }

    private void DailyCostBilling()
    {
        // ToDo fancy calculations
        ChangeBudget(-100);
    }

    #region UnityEvents

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        Initialize();
    }

    #endregion UnityEvents
}