using EnergyApps.Console.Views;
using lab.Test;
using System;

namespace lab
{
  public class MainView : ConsoleViewBase
  {
    readonly ViewHub m_viewHub;

    public MainView(IUserInterface ui, ViewHub viewHub) : base(ui)
    {
      m_viewHub = viewHub;

      Header = "Main Menu";
      Menu.Add(new MenuCommand("Test", "", ShowTestView));
      Menu.Add(new MenuCommand("Code First Test", "", ShowCodeFirstTestView));
      Menu.Add(new MenuCommand("Force GC", "", ForceGC));

    }

    public override void LoadData()
    {

    }

    void ShowTestView()
    {
      m_viewHub.ShowTestView();
    }

    void ShowCodeFirstTestView()
    {
      try
      {
        m_viewHub.ShowView<CodeFirstTestView>();
      }
      catch (System.Exception ex)
      {
        UI.Notify(ex.Message);
      }
      
    }

    void ForceGC()
    {
      GC.Collect();
    }
  }
}
