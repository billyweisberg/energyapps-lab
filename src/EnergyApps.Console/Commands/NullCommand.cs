namespace EnergyApps.Console.Commands
{
  public class NullCommand : CommandBase
  {
    public NullCommand()
    { 
    
    }

    public override void Execute()
    {
      
    }

    public override void Undo()
    {

    }

    public override string Info()
    {
      return nameof(NullCommand);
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
