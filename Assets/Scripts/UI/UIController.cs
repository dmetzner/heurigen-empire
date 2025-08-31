using BuildEditor;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public GameObject BuildEditorToolbar;

    public GameObject EmployeeManagerToolbar;

    public GameObject SettingsCanvas;

    public GameObject MainCamera;

    private GameObject cookingEditor;
    private Creator creator;

    public void ToggleBuildEditor()
    {
        if (BuildEditorToolbar.activeSelf)
        {
            creator.Reset();
        }
        ToggleVisibility(BuildEditorToolbar);
    }

    public void ToggleEmployeeEditor()
    {
        ToggleVisibility(EmployeeManagerToolbar);
    }

    public void ToggleSettingsEditor()
    {
        Time.timeScale = SettingsCanvas.activeSelf ? 1 : 0;
        SettingsCanvas.SetActive(!SettingsCanvas.activeSelf);
    }

    public void ToggleBrototypeEditor()
    {
        // brototype uses its own cam
        ToggleVisibility(cookingEditor);
        MainCamera.SetActive(!cookingEditor.activeSelf);
    }

    public void LoadMainMap()
    {
        SceneManager.LoadScene("MainMap");
    }

    private void Reset()
    {
        MainCamera.SetActive(true);
        if (BuildEditorToolbar.activeSelf)
        {
            creator.Reset();
        }
        BuildEditorToolbar.SetActive(false);
        EmployeeManagerToolbar.SetActive(false);
        SettingsCanvas.SetActive(false);
        cookingEditor.SetActive(false);
    }

    private void ToggleVisibility(GameObject canvas)
    {
        var oldState = canvas.activeSelf;
        Reset();
        canvas.SetActive(!oldState);
    }

    #region UnityEvents

    private void Awake()
    {
        BuildEditorToolbar.SetActive(false);
        EmployeeManagerToolbar.SetActive(false);
        SettingsCanvas.SetActive(false);
    }

    private void Start()
    {
        creator = Creator.GetInstance();
        StartCoroutine(LoadAdditiveCookingScene());
    }

    private IEnumerator LoadAdditiveCookingScene()
    {
        var asyncOperation = SceneManager.LoadSceneAsync("Brototype", LoadSceneMode.Additive);
        while (!asyncOperation.isDone)
        {
            yield return null;
        }
        cookingEditor = SceneManager.GetSceneByName("Brototype").GetRootGameObjects()[0];
        cookingEditor.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleSettingsEditor();
        }
    }

    #endregion UnityEvents
}