using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]

public class SnapShotCam : MonoBehaviour
{
    Camera cam;
    int ResHeight = 256;
    int ResWitdh = 256;

    // Start is called before the first frame update
    void Awake()
    {
        cam = GetComponent<Camera>();
        if(cam.targetTexture == null)
        {
            cam.targetTexture = new RenderTexture(ResWitdh, ResHeight, 24);
        }
        else
        {
            ResHeight = cam.targetTexture.height;
            ResWitdh = cam.targetTexture.width;
        }
        cam.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeSnapShot()
    {
        cam.gameObject.SetActive(true);
    }
    private void LateUpdate()
    {
        if(cam.gameObject.activeInHierarchy)
        {
            Texture2D snapshot = new Texture2D(ResWitdh,ResHeight,TextureFormat.RGB24,false);
            cam.Render();
            RenderTexture.active = cam.targetTexture;
            snapshot.ReadPixels(new Rect(0, 0, ResWitdh, ResHeight),0,0);
            byte[] bytes = snapshot.EncodeToPNG();
            //string filename = "C:\\Users\\lumpi\\Desktop\\brote\\test.png";
            string filename = SaveSystem.GetThumbnailPath();
            System.IO.File.WriteAllBytes(filename, bytes);
            cam.gameObject.SetActive(false);
        }
    }
}
