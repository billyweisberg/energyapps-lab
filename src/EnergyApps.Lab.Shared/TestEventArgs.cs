using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Lab.Shared
{
  public class TestEventArgs : EventArgs
  {

    public string EventName { get; }

    public Int32 EventValue { get; }

    public TestEventArgs(string name, Int32 value)
    {
      EventName = name;
      EventValue = value;
    }

  }
}
