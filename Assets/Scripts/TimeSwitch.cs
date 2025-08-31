using UnityEngine;
using UnityEngine.UI;

public class TimeSwitch : MonoBehaviour
{
    public Image Icon;

    public Sprite IconPlay;

    public Sprite IconPause;

    public void ToggleTimeSwitch()
    {
        Time.timeScale = Mathf.Approximately(Time.timeScale, 0) ? 1 : 0;
        Icon.sprite = Mathf.Approximately(Time.timeScale, 0) ? IconPlay : IconPause;
    }

    private void Start()
    {
        Time.timeScale = 1;
        Icon.sprite = IconPause;
    }
}