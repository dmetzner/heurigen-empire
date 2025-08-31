using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Required when Using UI elements.

public class SaveLoadHelper : MonoBehaviour
{
    public GameObject PreFab0;
    public GameObject PreFab1;
    public GameObject PreFab2;
    public GameObject PreFab3;
    public Text text;
    public static Camera Cam;
    public void Save()
    {
        if (!text.text.Equals(""))
        {

            SaveSystem.SaveBrot(text.text);
            
        }
        else
        {
            Debug.LogError("No Name for your bread!");
        }
    }

    public void Load()
    {
        if (!text.text.Equals(""))
        {

            SaveClass oldBrot = SaveSystem.LoadBrot(text.text);
            if(oldBrot != null)
            { 

                int elements = oldBrot.IdList.Count;
                for (int i = 0; i < elements; i++ )
                {
                    GameObject spawn;
                    switch(oldBrot.IdList[i]) //Switching over the different prefabs that are spwanable via the load and save functions. values here are coresponding to the ID value of the prefabs
                    {
                        case 0:
                            spawn = PreFab0;
                            break;
                        case 1:
                            spawn = PreFab1;
                            break;
                        case 2:
                            spawn = PreFab2;
                            break;
                        case 3:
                            spawn = PreFab3;
                            break;
                        default:
                            spawn = null;
                            break;
                    }
                    Vector3 pos = new Vector3();
                    pos.x = oldBrot.PositionList[i][0];
                    pos.y = oldBrot.PositionList[i][1];
                    pos.z = oldBrot.PositionList[i][2] - 1; // -1 is added to place the ingrediants infront of the bread and to be dragable again 
                    Instantiate(spawn, pos , transform.rotation);
                }
            }
        }
        else
        {
            Debug.LogError("No Name for your bread!");
        }
    }
}
