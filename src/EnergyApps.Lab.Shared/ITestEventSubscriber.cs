using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Lab.Shared
{
  public interface ITestEventSubscriber : IDisposable
  {
    event EventHandler<TestEventArgs> Update;
  }
}
