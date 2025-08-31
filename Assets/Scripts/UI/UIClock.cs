using UnityEngine;
using UnityEngine.UI;

public class UIClock : MonoBehaviour
{
    public Text Text;

    public Image Icon;

    public Sprite SunImageSource;
    public Sprite MoonImageSource;

    private TimeSystem timeSystem;

    private void UpdateText()
    {
        Text.text = Utils.LeadingZero(timeSystem.DayTime.Hours)
                    + ":"
                    + Utils.LeadingZero(timeSystem.DayTime.Minutes);
    }

    private void UpdateIcon()
    {
        Icon.sprite = timeSystem.IsNight() ? MoonImageSource : SunImageSource;
    }

    #region UnityEvents

    public void Update()
    {
        UpdateText();
        UpdateIcon();
    }

    private void Start()
    {
        timeSystem = TimeSystem.GetInstance();
    }

    #endregion UnityEvents
}