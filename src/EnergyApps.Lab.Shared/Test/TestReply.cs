using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Shared
{
  [DataContract]
  public class TestReply
  {
    [DataMember(Order = 1)]
    public string Response { get; set; }
  }
}
