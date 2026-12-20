using System.Runtime.Serialization.Formatters.Binary;
using SerializableCollections;

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HideInInspector : Attribute
    {
    }
}

[Serializable]
public class StringIntSerializableDictionary : SerializableDictionary<string, int>
{
}

[Serializable]
public sealed class SaveData
{
    public StringIntSerializableDictionary Numbers { get; } = new();
    public StringIntSerializableDictionary More { get; } = new();
}

public static class Program
{
    public static int Main()
    {
        var data = new SaveData();
        data.Numbers["one"] = 1;
        data.More["two"] = 2;

        // Populate the lazy caches before serializing, as application code often does.
        _ = data.Numbers.Keys;
        _ = data.More.Values;

        var formatter = new BinaryFormatter();
        using var stream = new MemoryStream();
        formatter.Serialize(stream, data);
        stream.Position = 0;

        var copy = (SaveData)formatter.Deserialize(stream);
        if (copy.Numbers["one"] != 1 || copy.More["two"] != 2)
        {
            Console.Error.WriteLine("Round-trip values do not match.");
            return 1;
        }

        if (copy.Numbers.Keys.Count != 1 || copy.More.Values.Count != 1)
        {
            Console.Error.WriteLine("Round-trip collections are incomplete.");
            return 1;
        }

        Console.WriteLine("Round-trip serialization passed.");
        return 0;
    }
}
