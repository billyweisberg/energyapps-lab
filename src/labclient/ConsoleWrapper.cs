using EnergyApps.Console.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace labclient
{
  public class ConsoleWrapper : IConsole
  {
    public void Clear()
    {
      Console.Clear();
    }

    public string ReadLine()
    {
      return Console.ReadLine();
    }

    public void Write(string value)
    {
      Console.Write(value);
    }

    public void WriteLine()
    {
      Console.WriteLine();
    }

    public void WriteLine(string value)
    {
      Console.WriteLine(value);
    }
  }
}
