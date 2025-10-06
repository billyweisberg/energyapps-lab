using System;
using System.Collections.Generic;
using System.Text;

namespace EnergyApps.Console.Views
{
  public interface IConsole
  {
    void Clear();

    string ReadLine();

    void Write(string value);

    void WriteLine();

    void WriteLine(string value);

  }
}
