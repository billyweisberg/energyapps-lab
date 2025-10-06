using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Shared
{
  [DataContract(Name = nameof(DateTimeOffset))]
  public class DateTimeOffsetSurrogate
  {
    [DataMember(Order = 1)]
    public long? Value { get; set; }

    public static implicit operator DateTimeOffset(DateTimeOffsetSurrogate surrogate)
    {
      return DateTimeOffset.FromUnixTimeMilliseconds(surrogate.Value.Value);
    }

    public static implicit operator DateTimeOffset?(DateTimeOffsetSurrogate surrogate)
    {
      return surrogate != null ? DateTimeOffset.FromUnixTimeMilliseconds(surrogate.Value.Value) : (DateTimeOffset?)null;
    }

    public static implicit operator DateTimeOffsetSurrogate(DateTimeOffset source)
    {
      return new DateTimeOffsetSurrogate
      {
        Value = source.ToUnixTimeMilliseconds()
      };
    }

    public static implicit operator DateTimeOffsetSurrogate(DateTimeOffset? source)
    {
      return new DateTimeOffsetSurrogate
      {
        Value = source?.ToUnixTimeMilliseconds()
      };
    }
  }
}
