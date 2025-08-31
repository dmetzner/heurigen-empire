using UnityEngine;

public class InterfaceManager : MonoBehaviour
{
    #region Singleton

    private static InterfaceManager _instance;

    public static InterfaceManager GetInstance()
    {
        return _instance;
    }

    #endregion Singleton

    public bool MouseOverUiElement { get; private set; }

    public void OnPointerEnter()
    {
        MouseOverUiElement = true;
    }

    public void OnPointerExit()
    {
        MouseOverUiElement = false;
    }

    #region UnityEvents

    private void Awake()
    {
        _instance = this;
    }

    #endregion UnityEvents
}