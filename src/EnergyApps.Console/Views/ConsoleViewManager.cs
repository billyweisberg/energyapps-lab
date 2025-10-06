
using System;

namespace EnergyApps.Console.Views
{
  public class ConsoleViewManager
  {
    readonly IServiceProvider m_services;

    public ConsoleViewManager(IServiceProvider services)
    {
      m_services = services;
    }

    public void ShowView(Type viewType)
    {
      var view = (ConsoleViewBase)m_services.GetService(viewType);
      view.LoadData();
      view.Show();
    }

    public ConsoleViewBase GetView(Type viewType)
    {
      return (ConsoleViewBase)m_services.GetService(viewType);
    }

  }
}
