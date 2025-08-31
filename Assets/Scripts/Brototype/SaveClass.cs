using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 [System.Serializable]

public class SaveClass
{
    public List<int> IdList = new List<int>();
    public List<float[]> PositionList = new List<float[]>();
    public float Cost = 0f;
    public float Price = 0f;
    public float WorkEffort = 0f;
    public SaveClass()
    {
        var ings = GameObject.FindObjectsOfType<ingredients>();
        foreach (ingredients o in ings)
        {
            IdList.Add(o.ingredientsID);
            float[] helper = new float[3];
            helper[0] = o.transform.position.x;
            helper[1] = o.transform.position.y;
            helper[2] = o.transform.position.z;
            Cost += 1.5f;
            PositionList.Add(helper);
            Debug.Log("Added entry nr");
        }
    }
}
