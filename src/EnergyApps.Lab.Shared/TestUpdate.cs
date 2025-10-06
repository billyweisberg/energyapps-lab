using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Lab.Shared
{
  internal class TestUpdate : IEquatable<TestUpdate>
  {
    public string EventName { get; }

    public Int32 EventValue { get; set; }

    public TestUpdate(string name, Int32 value)
    {
      EventName = name;
      EventValue = value;
    }

    public bool Equals(TestUpdate other)
    {
      if (ReferenceEquals(null, other)) return false;
      if (ReferenceEquals(this, other)) return true;
      return string.Equals(EventName, other.EventName, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object obj)
    {
      if (ReferenceEquals(null, obj)) return false;
      if (ReferenceEquals(this, obj)) return true;
      if (obj.GetType() != this.GetType()) return false;
      return Equals((TestUpdate)obj);
    }

    public override int GetHashCode()
    {
      return (EventName != null ? StringComparer.OrdinalIgnoreCase.GetHashCode(EventName) : 0);
    }

    public static bool operator ==(TestUpdate left, TestUpdate right)
    {
      return Equals(left, right);
    }

    public static bool operator !=(TestUpdate left, TestUpdate right)
    {
      return !Equals(left, right);
    }
  }
}
