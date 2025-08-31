using UnityEngine;

public class BrototypeUIController : MonoBehaviour
{
    public GameObject VegetableCategoryCanvas;
    public GameObject CheeseCategoryCanvas;
    public GameObject MeatCategoryCanvas;

    public void SwitchToMeatCategory()
    {
        Reset();
        MeatCategoryCanvas.SetActive(true);
    }

    public void SwitchToCheeseCategory()
    {
        Reset();
        CheeseCategoryCanvas.SetActive(true);
    }

    public void SwitchToVegetableCategory()
    {
        Reset();
        VegetableCategoryCanvas.SetActive(true);
    }

    private void Reset()
    {
        VegetableCategoryCanvas.SetActive(false);
        CheeseCategoryCanvas.SetActive(false);
        MeatCategoryCanvas.SetActive(false);
    }

    #region UnityEvents

    private void Awake()
    {
        VegetableCategoryCanvas.SetActive(true);
        CheeseCategoryCanvas.SetActive(false);
        MeatCategoryCanvas.SetActive(false);
    }

    #endregion UnityEvents
}