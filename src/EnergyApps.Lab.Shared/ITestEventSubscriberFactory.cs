using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Lab.Shared
{
  public interface ITestEventSubscriberFactory
  {
    ITestEventSubscriber GetSubscriber(string[] eventNames);
  }
}
