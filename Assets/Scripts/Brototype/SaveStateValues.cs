using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SaveStateValues : MonoBehaviour, IPointerEnterHandler
{
    public InputField InFi;
    private string Name;
    public float Cost;
    private int Weight;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setName(string NewName)
    {
        Name = NewName;
        var Object = GameObject.Find("InputField");
        InFi = Object.GetComponent<InputField>();
        SetBrotDaten();
    }
    void SetBrotDaten()
    {
        SaveClass Brot = SaveSystem.LoadBrot(Name);
        Cost = Brot.Cost;

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!InFi.text.Equals(name))
        {
            print("Trying to write on the text field!");
            InFi.text = Name;
        } 
    }
}
