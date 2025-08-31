using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class Serializer
{
    public static void Save(string filePath, object objToSerialize)
    {
        try
        {
            using (Stream stream = File.Open(filePath, FileMode.Create))
            {
                var bin = new BinaryFormatter();
                bin.Serialize(stream, objToSerialize);
            }
        }
        catch (IOException)
        {
        }
    }

    public static T Load<T>(string filePath) where T : new()
    {
        var rez = new T();

        try
        {
            using (Stream stream = File.Open(filePath, FileMode.Open))
            {
                var bin = new BinaryFormatter();
                rez = (T)bin.Deserialize(stream);
            }
        }
        catch (IOException)
        {
        }

        return rez;
    }
}