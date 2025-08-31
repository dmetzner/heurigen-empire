using UnityEngine;
using UnityEngine.UI;

public class LightSwitch : MonoBehaviour
{
    public GameObject Lights;

    public Image Icon;

    public Sprite IconLightOff;

    public Sprite IconLightOn;

    public void ToggleLightSwitch()
    {
        Lights.SetActive(!Lights.activeSelf);
        Icon.sprite = Lights.activeSelf ? IconLightOff : IconLightOn;
    }

    private void Start()
    {
        Lights.SetActive(false);
        Icon.sprite = IconLightOn;
    }
}