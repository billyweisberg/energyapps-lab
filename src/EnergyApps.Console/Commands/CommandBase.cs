namespace EnergyApps.Console.Commands
{
  public abstract class CommandBase
  {
    public string Name { get; set; }

    public CommandBase()
    {
      Name = string.Empty;
    }

    public abstract bool ValidateArgs();

    public abstract bool ValidateRunTime();

    public abstract void Execute();

    public abstract void Undo();

    public abstract string Info();

  }

}
