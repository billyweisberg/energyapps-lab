using System.Linq;
using System.Text;

namespace EnergyApps.Console.Commands
{
  public class BatchCommand : CommandBase
  {
    public CommandBase[] m_commands;

    public BatchCommand(CommandBase[] commands)
    {
      m_commands = commands;
    }

    public override void Execute()
    {
      foreach (var command in m_commands)
        command.Execute();
    }

    public override void Undo()
    {

    }

    public override string Info()
    {
      var sb = new StringBuilder();
      m_commands.ToList().ForEach(c => sb.AppendLine(c.Info()));
      return sb.ToString();
    }

    public override bool ValidateArgs()
    {
      return true;
    }

    public override bool ValidateRunTime()
    {
      return true;
    }
  }
}
