using System.Collections.Generic;

namespace EnergyApps.Console.Commands
{
  public class CommandEngine
  {
    public CommandEngine()
    {
      CreateCommands = new List<CommandBase>();
      PreCommands = new List<CommandBase>();
      JobCommands = new List<CommandBase>();
      PostCommands = new List<CommandBase>();
    }

    public List<CommandBase> CreateCommands { get; set; }

    public List<CommandBase> PreCommands { get; set; }

    public List<CommandBase> JobCommands { get; set; }

    public List<CommandBase> PostCommands { get; set; }

    public void Run()
    {
      RunCreateCommands();
      RunPreCommands();
      RunJobCommands();
      RunPostCommands();
    }

    void RunCreateCommands()
    {
      foreach (var command in CreateCommands)
      {
        command.Execute();
      }
    }

    void RunPreCommands()
    {
      foreach (var command in PreCommands)
      {
        command.Execute();
      }
    }

    void RunJobCommands()
    {
      foreach (var command in JobCommands)
      {
        command.Execute();
      }
    }

    void RunPostCommands()
    {
      foreach (var command in PostCommands)
      {
        command.Execute();
      }
    }
  }
}
