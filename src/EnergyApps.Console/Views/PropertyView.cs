namespace EnergyApps.Console.Views
{
  public class PropertyView
  {

    public PropertyView(string name, string value)
    {
      Name = name;
      Value = value;
    }

    public string Name { get; set; }

    public string Value { get; set; }
  }
}
