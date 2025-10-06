using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Lab.Shared
{

  public class TestEventSubscriberFactory : ITestEventSubscriberFactory
  {
    public ITestEventSubscriber GetSubscriber(string[] eventNames)
    {
      return new TestEventSubscriber(eventNames);
    }
  }
}
