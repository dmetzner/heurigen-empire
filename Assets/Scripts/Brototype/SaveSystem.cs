using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    private static string Path = Application.dataPath + "/save\\"; // Application.persistentDataPath + "\\" ;
    private static string name;

    public static void SaveBrot(string Name)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        SetName(Name);
        //string path = "C:\\Users\\lumpi\\Desktop\\brote" + "\\" + Name + ".brot";
        FileStream stream = new FileStream(GetBrotPath(), FileMode.Create);

        SaveClass data = new SaveClass();
        formatter.Serialize(stream, data);
        stream.Close();
    }
    public static SaveClass LoadBrot(string Name)
    {
        SetName(Name);
        //string path = "C:\\Users\\lumpi\\Desktop\\brote" + "\\" + Name + ".brot";
        if (File.Exists(GetBrotPath()))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(GetBrotPath(), FileMode.Open);

            SaveClass data = formatter.Deserialize(stream) as SaveClass;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Couldnt find this Bread!");
            return null;
        }
    }
    public static string GetBrotPath()
    {
        return Path + "/" + name +".brot";
    }
    public static string GetThumbnailPath()
    {
        return Path + "/" + name + ".png";
    }
    public static void SetName(string Name)
    {
        name = Name;
        Debug.Log("Changed Path to : " + Path);
    }
}
