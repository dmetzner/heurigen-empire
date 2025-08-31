using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class Saves : MonoBehaviour
{
    public GameObject Parent;
    public GameObject PreFab;
    private float x;
    private float y;
    private float z;
    private float offx;
    private float offy;
    // Start is called before the first frame update
    void Start()
    {
        x = 150f; //10 +-790
        y = 150f; //-10-764
        z = -1f;
        offx = 810f;
        offy = 744f;
    }
    public void placeThumbnails()
    {
        print("Started place thumbnails!");
        BrotoBase.UpdateBroteBase();
        List<Brot> Brote = BrotoBase.GetBrote();
        int i = 0;
        foreach (Brot brot in Brote)
        {
            GameObject Save;

            float helpery = offy;
            Save = Instantiate(PreFab, Parent.transform.position, transform.rotation);
            RectTransform r = (RectTransform)Save.GetComponent<RectTransform>();
            r.SetParent(Parent.transform);
            r.transform.position = new Vector3(((i % 2 == 0) ? (offx) : (offx + x)), (helpery), z);
            Image newPic = Save.AddComponent<Image>();
            newPic.sprite = brot.GetSprite();
            SaveStateValues s = Save.GetComponent<SaveStateValues>() as SaveStateValues;
            s.setName(brot.GetName());
            i++;
            if (i % 2 == 0)
            {
                helpery -= y;
            }
        }
    }
    
}

