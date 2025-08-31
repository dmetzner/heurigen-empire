using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public static class BrotoBase
{
    public static List<Brot> brote = new List<Brot>();
    private static float TopOfBrot = -1f;
    // Update is called once per frame
    public static void UpdateBroteBase()
    {
        //var textures = Resources.LoadAll<Sprite>("Assets/Save");
        //print("Our textures have a size of: " + textures.Length.ToString());
        var info = new DirectoryInfo("Assets/Save");
        var fileInfo = info.GetFiles();
        foreach (var file in fileInfo)
        {
            if (file.Extension.Equals(".png"))
            {
                Brot brot = new Brot()
                {
                    Name = Path.GetFileNameWithoutExtension(file.FullName),
                    sprite = LoadSprite(file.FullName)
                };
                brote.Add(brot.GetBrot());
            }

        }
    }
    public static List<Brot> GetBrote()
    {
        return brote;
    }
    private static Sprite LoadSprite(string FileName)
    {
        byte[] bytesPNG = System.IO.File.ReadAllBytes(FileName);
        Texture2D texture = new Texture2D(512, 512);
        texture.LoadImage(bytesPNG);
        return Sprite.Create(texture, new Rect(0, 0, 512, 512), new Vector2(0f, 0f)); ;
    }
    private static void LoadData(Brot brot)
    {
        SaveClass b = SaveSystem.LoadBrot(brot.GetSaveName());
        
    }
    public static float GetTopOfBrot()
    {
        float RetVal = TopOfBrot;
        TopOfBrot = TopOfBrot - 0.1f;
        return RetVal;
    }
}
