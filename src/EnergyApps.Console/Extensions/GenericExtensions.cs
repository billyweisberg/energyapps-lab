using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;

namespace System
{
  public static class GenericExtensions
  {
    /// <summary>
    /// Performs a deep copy using DatacontractSerializer.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="obj">Entity object</param>
    /// <returns>Cloned entity</returns>
    public static T CloneData<T>(this T obj)
    {
      T copy;
      using (var stream = new MemoryStream())
      {
        var ser = new DataContractSerializer(typeof(T));
        ser.WriteObject(stream, obj);
        stream.Position = 0;
        copy = (T)ser.ReadObject(stream);
      }
      return copy;
    }

    public static T CloneBinary<T>(this T obj)
    {
      T copy;
      using (var stream = new MemoryStream())
      {
        var ser = new BinaryFormatter();
        ser.Serialize(stream, obj);
        stream.Position = 0;
        copy = (T)ser.Deserialize(stream);
      }
      return copy;
    }

    public static T CloneJson<T>(this T obj)
    {
      T copy;
      string json;
      json = JsonSerializer.Serialize<T>(obj);
      copy = JsonSerializer.Deserialize<T>(json);
      return copy;
    }

  }
}
