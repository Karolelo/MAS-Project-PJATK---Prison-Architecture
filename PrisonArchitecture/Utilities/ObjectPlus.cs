using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrisonArchitecture.Utilities;

[Serializable]
#pragma warning disable SYSLIB0011
public class ObjectPlus
{
    private static Dictionary<Type, List<object>> extent = new Dictionary<Type, List<object>>();
    public const string EXTENT_NAME = "ObjectPlus.extent.json";
    
    public ObjectPlus()
    {
        AddToExtent();
    }
    //Chciałem zrobić za pomocą serializacji, ale się nie da Microsoft wyłączył tą opcje 
    public static void SaveExtent()
    {
        var jso = new JsonSerializerOptions { WriteIndented = true , ReferenceHandler = ReferenceHandler.Preserve};
        var stream = File.Create(EXTENT_NAME);
        JsonSerializer.Serialize(stream, extent);
        
    }
    //Tak samo jak wyżej 
    public static void LoadExtent()
    {
        var jso = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve};
        FileStream stream = File.OpenRead(EXTENT_NAME);
        extent = (Dictionary<Type, List<object>>)JsonSerializer.Deserialize(stream, typeof(Dictionary<Type, List<object>>),jso);
    }

    public static IReadOnlyList<T> GetExtentFromClass<T>()
    {
        var type = typeof(T);
        if (!extent.ContainsKey(type))
        {
            extent[type] = new List<object>();
        }
        return extent[type].Cast<T>().ToList().AsReadOnly();
    }

    public void AddToExtent()
    {
        var type = this.GetType();
        if (!extent.ContainsKey(type))
        {
            extent[type] = new List<object>();
        }
        extent[type].Add(this);
    }

    public void RemoveFromExtent()
    {
        var type = this.GetType();
        if (extent.ContainsKey(type))
        {
            extent[type].Remove(this);
        }
    }
}