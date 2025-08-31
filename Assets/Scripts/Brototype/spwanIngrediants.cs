using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spwanIngrediants : MonoBehaviour
{
    public GameObject Ingrediant;
    private GameObject newIngrediant;
    public GameObject Parent;
    public static int CallCount;
    // Start is called before the first frame update
    void Start()
    {
        CallCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnIngrediant()
    {
        //print("Button pressed!");
        //TODO probably change the position where we spawn the new ingrediant!
        Vector3 pos = new Vector3(0, 0, BrotoBase.GetTopOfBrot());
        newIngrediant = Instantiate(Ingrediant, pos, transform.rotation) as GameObject;
        newIngrediant.transform.SetParent(Parent.transform);
        CallCount++;
    }
}
