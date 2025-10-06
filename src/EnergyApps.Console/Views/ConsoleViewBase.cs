using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Console.Views
{
  public abstract class ConsoleViewBase
  {
    public List<MenuCommand> Menu { get; set; }

    public string Header { get; set; }

    public bool ClearOnCommand { get; set; }

    public IUserInterface UI { get; set; }

    public ConsoleViewBase(IUserInterface ui)
    {
      Menu = new List<MenuCommand>();
      Header = "Commands";
      ClearOnCommand = true;
      UI = ui;
    }

    public virtual void LoadData()
    {

    }

    public virtual void Show()
    {
      string command = "";
      do
      {
        UI.Clear();
        UI.WriteLine();
        UI.WriteLine($"= {Header} =");
        UI.WriteLine();
        Menu.ForEach(m => UI.WriteLine(m.Flags.PadRight(2, ' ') + (Menu.IndexOf(m) + ".").PadRight(4, ' ') + m.Name));
        UI.WriteLine();
        UI.Write("Command> ");
        command = UI.ReadLine();

        if (int.TryParse(command, out int index) && index < Menu.Count)
        {
          if (ClearOnCommand)
          {
            UI.Clear();
          }

          Menu[index].Flags = "-";
          Menu[index].Execute();
        }
      }
      while (command != "exit");
    }
  }
}
