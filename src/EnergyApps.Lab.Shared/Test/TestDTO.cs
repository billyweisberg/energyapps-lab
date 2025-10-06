using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace EnergyApps.Lab.Shared
{
  [ProtoContract(Name = "TestDTO")]
  public class TestDTO
  {
    [ProtoMember(1)]
    public string PartitionKey { get; set; }

    [ProtoMember(2)]
    public string RowKey { get; set; }

    [ProtoMember(3, DataFormat = DataFormat.WellKnown)]
    public DateTimeOffset Timestamp { get; set; }

    [ProtoMember(4)]
    public string Test { get; set; }

    [ProtoMember(5, DataFormat = DataFormat.WellKnown)]
    public DateTime TestDate { get; set; }

    [ProtoMember(6)]
    public int TestInt { get; set; }

    [ProtoMember(7)]
    public long TestLong { get; set; }

    [ProtoMember(8)]
    public double TestDouble { get; set; }

    [ProtoMember(9)]
    public byte[] TestBytes { get; set; }

    [ProtoMember(10)]
    public bool TestBool { get; set; }

    [ProtoMember(11)]
    public bool IsActive { get; set; }

    [ProtoMember(12)]
    public string CreatedBy { get; set; }

    [ProtoMember(13, DataFormat = DataFormat.WellKnown)]
    public DateTime CreatedDate { get; set; }

    [ProtoMember(14)]
    public string EditedBy { get; set; }

    [ProtoMember(15, DataFormat = DataFormat.WellKnown)]
    public DateTime EditedDate { get; set; }

  }
}
