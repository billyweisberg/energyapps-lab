using EnergyApps.Console.Views;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace labclient
{
  public class MainView : ConsoleViewBase
  {
    ViewHub m_viewHub;

    public MainView(IConsole console, ViewHub viewHub) : base(console)
    {
      m_viewHub = viewHub;

      Header = "Main Menu";
      Menu.Add(new MenuCommand("Test", "", ShowTestView));
      
    }

    public override void LoadData()
    {
      
    }

    void ShowTestView()
    {
      m_viewHub.ShowTestView();
    }
  }
}
