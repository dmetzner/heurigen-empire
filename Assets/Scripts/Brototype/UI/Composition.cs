using UnityEngine;

public class Composition : MonoBehaviour
{
    public static Composition Instance;

    public int CheeseVal { get; private set; }
    public int MeatVal { get; private set; }
    public int VegiVal { get; private set; }
    public int Sourness { get; private set; }

    private void UpdateCompositionValues()
    {
        var ingredients = GameObject.FindObjectsOfType<ingredients>();
        foreach (var o in ingredients)
        {
            CheeseVal += o.cheesiness;
            MeatVal += o.meatiness;
            VegiVal += o.vegetable;
            Sourness += o.sourness;
        }
    }

    private void Reset()
    {
        CheeseVal = 0;
        MeatVal = 0;
        VegiVal = 0;
        Sourness = 0;
    }

    #region UnityEvents

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Reset();
    }

    private void Update()
    {
        Reset();
        UpdateCompositionValues();
    }

    #endregion UnityEvents
}