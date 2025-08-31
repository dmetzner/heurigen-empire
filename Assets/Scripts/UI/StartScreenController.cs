using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenController : MonoBehaviour
{
    public GameObject LoadingScreenCanvas;

    public void LoadMainMap()
    {
        UILoadingScreen.Instance.Show(SceneManager.LoadSceneAsync("MainMap"));
    }

    #region UnityEvents

    private void Awake()
    {
    }

    private void Update()
    {
    }

    #endregion UnityEvents
}