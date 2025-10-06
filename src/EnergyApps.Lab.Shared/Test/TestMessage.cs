using System.Runtime.Serialization;

namespace EnergyApps.Lab.Shared
{
  [DataContract]
  public class TestMessage
  {
    [DataMember(Order = 1)]
    public string Message { get; set; }
  }
}
