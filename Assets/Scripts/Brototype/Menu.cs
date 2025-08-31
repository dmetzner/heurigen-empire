using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject MenuCanvas;
    public GameObject Brototype;

    private bool Visible;
    // Start is called before the first frame update
    void Start()
    {
        Visible = false;
        MenuCanvas.SetActive(false); // used to deactivate the menu while working on it in the editor! (can be replaced in the finished product! 
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            MenuCanvas.SetActive(false);
        }
    }
    public void LoadMainMap()
    {
       // SceneManager.LoadScene("MainMap");
          Brototype.SetActive(false);
    }
    public void ShowMenu()
    {
        MenuCanvas.SetActive(true);
    }
    public void loadThumbs()
    {

    }
}
