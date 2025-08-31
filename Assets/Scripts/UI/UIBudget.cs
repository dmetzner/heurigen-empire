using UnityEngine;
using UnityEngine.UI;

public class UIBudget : MonoBehaviour
{
    public Text Text;

    private FinancialManager financialManager;

    private void UpdateText()
    {
        Text.text = Utils.FormatString((financialManager.Budget / 100).ToString(), ' ', 7)
                    + ","
                    + (financialManager.Budget % 100).ToString()
                    + "€";
    }

    #region UnityEvents

    public void Update()
    {
        UpdateText();
    }

    private void Start()
    {
        financialManager = FinancialManager.GetInstance();
    }

    #endregion UnityEvents
}