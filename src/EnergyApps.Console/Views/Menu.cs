using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnergyApps.Console.Views
{
  public abstract class MenuComponent
  {
    protected Action m_command;

    public MenuComponent(string name, string description, Action command)
    {
      Name = name;
      Description = description;
      m_command = command;
    }

    public MenuComponent(MenuComponent parent, string name, string description, Action command) : this(name, description, command)
    {
      Parent = parent;
    }

    public string Name { get; set; }

    public string Description { get; set; }

    public MenuComponent Parent { get; set; }

    public List<MenuComponent> Children { get; set; }

    public override string ToString()
    {
      return string.Join("|", Name.PadRight(30, ' '), Description);
    }
  }

  public class Menu : MenuComponent
  {
    public Menu(string name, string description, Action command) : base(name, description, command) { }

    public Menu(MenuComponent parent, string name, string description, Action command) : base(name, description, command) { }
  }

  public class MenuItem : MenuComponent
  {
    public MenuItem(MenuComponent parent, string name, string description, Action command) : base(name, description, command) { }

    public void Execute()
    {
      m_command();
    }

    public override string ToString()
    {
      return string.Join("|", Name.PadRight(30, ' '), Description);
    }
  }

  public class MenuCommand
  {
    Action m_command;

    public MenuCommand(string name, string description, Action command)
    {
      Flags = string.Empty;
      Name = name;
      Description = description;
      m_command = command;
    }

    public string Flags { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public void Execute()
    {
      m_command();
    }

    public override string ToString()
    {
      return string.Join("|", Name.PadRight(30, ' '), Description);
    }
  }

  public class AsyncMenuCommand
  {
    Task m_command;

    public AsyncMenuCommand(string name, string description, Task command)
    {
      Flags = string.Empty;
      Name = name;
      Description = description;
      m_command = command;
    }

    public string Flags { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public void Execute()
    {
      m_command.RunSynchronously();
    }

    public override string ToString()
    {
      return string.Join("|", Name.PadRight(30, ' '), Description);
    }
  }
}
