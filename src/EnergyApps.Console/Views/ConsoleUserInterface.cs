using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace EnergyApps.Console.Views
{
  public class ConsoleUserInterface : IUserInterface
  {
    readonly int menuItemMagrin = 4;

    public ConsoleUserInterface()
    {
    }

    public void Clear()
    {
      System.Console.Clear();
    }

    //Output

    public void Message(string text)
    {
      System.Console.WriteLine(text);
    }

    public void Message(string header, string text)
    {
      WriteHeader(header);
      System.Console.WriteLine(text);
    }

    public void TimestampMessage(string text)
    {
      System.Console.WriteLine(DateTime.Now.ToString("g") + "\t" + text);
    }

    public void Notify(string text)
    {
      System.Console.Clear();
      System.Console.WriteLine();
      System.Console.WriteLine(text);
      System.Console.WriteLine();
      System.Console.WriteLine("Press [Enter] to continue");
      System.Console.ReadLine();
    }

    public void Notify(string header, string text)
    {
      System.Console.Clear();
      WriteHeader(header);
      System.Console.WriteLine();
      System.Console.WriteLine(text);
      System.Console.WriteLine();
      System.Console.WriteLine("Press [Enter] to continue");
      System.Console.ReadLine();
    }

    public void Log(string text)
    {
      System.Console.WriteLine(DateTime.Now.ToString("g") + "\t" + text);
    }

    public void Write(string text)
    {
      System.Console.Write(text);
    }

    public void WriteLine()
    {
      System.Console.WriteLine();
    }

    public void WriteLine(string text)
    {
      System.Console.WriteLine(text);
    }

    public void WriteHeader(string text)
    {
      System.Console.WriteLine();
      System.Console.WriteLine(text);
      System.Console.WriteLine(new String('=', text.Length));
    }

    //Input
    public bool Confirm(string text)
    {
      System.Console.WriteLine(text + " [Y/n] ");
      string response = System.Console.ReadLine();
      System.Console.WriteLine();

      if (response.ToUpper() == "Y")
        return true;

      return false;
    }

    public bool Confirm(string header, string text)
    {
      WriteHeader(header);
      return Confirm(text);
    }

    public bool YesNo(string prompt)
    {
      return Confirm(prompt);
    }

    public string GetInput(string prompt)
    {
      System.Console.Write(prompt + " ");
      System.Console.WriteLine();
      string input = System.Console.ReadLine();
      return input;
    }

    public int GetIntegerInput(string prompt)
    {
      System.Console.Write(prompt + " ");
      string input = System.Console.ReadLine();
      System.Console.WriteLine();

      if (Int32.TryParse(input, out int number))
      {
        return number;
      }
      return 0;
    }

    public T GetInput<T>(string prompt)
    {
      var converter = TypeDescriptor.GetConverter(typeof(T));
      if (!converter.CanConvertFrom(typeof(string)))
        return default;

      System.Console.WriteLine();
      System.Console.Write(prompt + " " + $"[{typeof(T).Name}] ");
      string input = System.Console.ReadLine();
      System.Console.WriteLine();

      if (string.IsNullOrEmpty(input))
        return default;

      return (T)converter.ConvertFromString(input);
    }

    public string ReadLine()
    {
      return System.Console.ReadLine();
    }

    //Editor
    public void EditObject(object obj)
    {
      var props = TypeDescriptor.GetProperties(obj);

      //	foreach (PropertyDescriptor descriptor in props)
      //	{
      //		string name = descriptor.Name;
      //		object value = descriptor.GetValue(obj);
      //		Console.WriteLine("{0}={1}", name, value);
      //	}

      foreach (PropertyDescriptor prop in props)
      {
        if (!prop.PropertyType.IsSimpleType())
        {
          System.Console.WriteLine(prop.Name);
          if (prop.PropertyType.IsGenericDictionary())
          {
            dynamic dict = prop.GetValue(obj);
            EditDictionary(dict);
          }
          else if (prop.PropertyType.IsIterable())
          {
            dynamic list = prop.GetValue(obj);
            EditList(list);
          }
          else
            EditObject(prop.GetValue(obj));
        }

        var converter = prop.Converter;
        if (!converter.CanConvertFrom(typeof(string)))
          continue;

        string propString = "none";

        try
        {
          var propValue = prop.GetValue(obj);
          if (propValue != null)
            propString = prop.GetValue(obj).ToString();
        }
        catch (Exception)
        {

        }

        var label = $"{prop.Name}: ".PadRight(30) + propString;

        System.Console.WriteLine(label);
        var entered = System.Console.ReadLine();

        if (string.IsNullOrEmpty(entered))
          continue;

        var newVal = converter.ConvertFromString(entered);
        prop.SetValue(obj, newVal);

        System.Console.WriteLine();
        System.Console.Write(entered);
        System.Console.WriteLine();
      }
    }

    public EditorResults<T> Edit<T>(T item)
    {
      WriteHeader($"Editing {typeof(T).Name}");

      var toEdit = item.CloneJson<T>();
      EditObject(toEdit);

      var save = Confirm("Keep changes?");
      if (save)
        return new EditorResults<T>(toEdit);
      else
        return new EditorResults<T>();
    }

    public EditorResults<T> Edit<T>(T item, Func<T, string> getLabel)
    {
      WriteHeader($"Editing {getLabel(item)}");

      var toEdit = item.CloneJson<T>();
      EditObject(toEdit);

      var save = Confirm("Keep changes?");
      if (save)
        return new EditorResults<T>(toEdit);
      else
        return new EditorResults<T>();
    }

    public IList EditList(IList list)
    {
      foreach (var item in list)
      {
        EditObject(item);
      }

      return list;
    }

    public EditorResults<IEnumerable<T>> EditList<T>(string header, IEnumerable<T> items, Func<T, string> getLabel, Func<T> itemFactory)
    {
      EditorResults<IEnumerable<T>> results;
      var itemList = items.ToList();

      int index;
      bool itemRemoved = false;

      do
      {
        itemRemoved = false;
        itemList = itemList.OrderBy(i => getLabel(i)).ToList();

        System.Console.WriteLine(header);
        System.Console.WriteLine();
        itemList.ForEach(i => System.Console.WriteLine((itemList.IndexOf(i) + ". ").PadRight(4, ' ') + getLabel(i)));
        System.Console.WriteLine();
        System.Console.WriteLine((itemList.Count.ToString() + ". ").PadRight(4, ' ') + "Create new");
        System.Console.WriteLine(((itemList.Count + 1).ToString() + ". ").PadRight(4, ' ') + "Remove");
        System.Console.WriteLine(((itemList.Count + 2).ToString() + ". ").PadRight(4, ' ') + "Cancel");
        System.Console.WriteLine();
        System.Console.WriteLine(((itemList.Count + 3).ToString() + ". ").PadRight(4, ' ') + "Done");
        System.Console.WriteLine();
        string input = System.Console.ReadLine();

        T selectedItem;

        if (Int32.TryParse(input, out index) && index < itemList.Count)
        {
          selectedItem = itemList[index];

          EditObject(selectedItem);
        }

        if (index == itemList.Count)
        {
          T newItem = itemFactory();
          EditObject(newItem);
          itemList.Add(newItem);
        }

        if (index == itemList.Count + 1)
        {
          int removeIndex = GetIntegerInput("Item to remove: ");

          if (removeIndex < itemList.Count)
          {
            itemList.RemoveAt(removeIndex);
            itemRemoved = true;
          }
        }

      } while (index < itemList.Count + 2 || itemRemoved);

      if (index == itemList.Count + 2)
      {
        results = new EditorResults<IEnumerable<T>>();
      }
      else
      {
        results = new EditorResults<IEnumerable<T>>(itemList);
      }

      return results;
    }

    public Dictionary<string, object> EditDictionary(Dictionary<string, object> dictionary)
    {
      //TypeDescriptor.GetConverter(typeof(GradientColor)).ConvertFrom(colorString);
      Dictionary<string, object> changes = new Dictionary<string, object>();

      foreach (KeyValuePair<string, object> pair in dictionary)
      {
        Type type = pair.Value.GetType();
        var converter = TypeDescriptor.GetConverter(type);
        if (!converter.CanConvertFrom(typeof(string)))
          continue;

        var label = $"{pair.Key}: ".PadRight(30) + pair.Value.ToString();
        System.Console.WriteLine(label);
        var entered = System.Console.ReadLine();
        if (string.IsNullOrEmpty(entered))
          continue;

        var newVal = converter.ConvertFromString(entered);
        changes[pair.Key] = newVal;

        System.Console.Write(entered);
        System.Console.WriteLine();
      }

      foreach (KeyValuePair<string, object> change in changes)
      {
        dictionary[change.Key] = change.Value;
      }

      return dictionary;
    }

    //Selection

    public string Select(string header, IEnumerable<string> items)
    {
      var orderedItems = items.OrderBy(i => i);

      var menu = new List<string>(orderedItems);
      System.Console.WriteLine(header);
      System.Console.WriteLine();
      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ".").PadRight(menuItemMagrin) + i));
      System.Console.WriteLine();
      string input = System.Console.ReadLine();
      string selection = string.Empty;
      if (int.TryParse(input, out int index))
      {
        selection = menu[index];
      }
      return selection;
    }

    public T Select<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      var orderedItems = items.OrderBy(i => getLabel(i)).ToList();

      var menu = new List<T>(orderedItems);
      System.Console.WriteLine(header);
      System.Console.WriteLine();

      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ". ").PadRight(menuItemMagrin) + getLabel(i)));

      System.Console.WriteLine();
      string input = System.Console.ReadLine();
      T selection = default;
      if (Int32.TryParse(input, out int index))
      {
        selection = menu[index];
      }
      return selection;
    }

    public string[] SelectMultiple(string header, IEnumerable<string> items)
    {
      var menu = new List<string>(items);
      System.Console.WriteLine(header);
      System.Console.WriteLine();
      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ".").PadRight(menuItemMagrin) + i));
      System.Console.WriteLine();
      string input = System.Console.ReadLine();

      //int[] indexes = input.Split(',').Select(i => Convert.ToInt32(i)).ToArray();
      var indexes = ParseIndexInput(input);
      return indexes.Select(i => menu[i]).ToArray();
    }

    public T[] SelectMultiple<T>(string header, IEnumerable<T> items)
    {
      var menu = new List<T>(items);
      System.Console.WriteLine(header);
      System.Console.WriteLine();

      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ".").PadRight(menuItemMagrin) + i));

      System.Console.WriteLine();
      string input = System.Console.ReadLine();

      //int[] indexes = input.Split(',').Select(i => Convert.ToInt32(i)).ToArray();
      var indexes = ParseIndexInput(input);
      return indexes.Select(i => menu[i]).ToArray();
    }

    public T[] SelectMultiple<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      var orderedItems = items.OrderBy(i => getLabel(i)).ToList();

      var menu = new List<T>(orderedItems);
      System.Console.WriteLine(header);
      System.Console.WriteLine();

      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ". ").PadRight(menuItemMagrin) + getLabel(i)));

      System.Console.WriteLine();
      string input = System.Console.ReadLine();

      //int[] indexes = input.Split(',').Select(i => Convert.ToInt32(i)).ToArray();
      var indexes = ParseIndexInput(input);
      return indexes.Select(i => menu[i]).ToArray();
    }

    public SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items)
    {
      return OptionalSelect<T>(header, items, i => i.ToString());
    }

    public SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      var orderedItems = items.OrderBy(i => getLabel(i)).ToList();

      var menu = new List<T>(orderedItems);
      System.Console.WriteLine(header);
      System.Console.WriteLine();

      menu.ForEach(i => System.Console.WriteLine((menu.IndexOf(i) + ". ").PadRight(menuItemMagrin) + getLabel(i)));

      System.Console.WriteLine();
      System.Console.WriteLine(menu.Count.ToString() + ". " + "Edit an item");
      System.Console.WriteLine((menu.Count + 1).ToString() + ". " + "Create a new item");
      System.Console.WriteLine((menu.Count + 2).ToString() + ". " + "Cancel");
      System.Console.WriteLine();
      string input = System.Console.ReadLine();

      if (input == (menu.Count + 1).ToString())
        return new SelectorResults<T>(true);

      if (input == (menu.Count + 2).ToString())
        return new SelectorResults<T>();

      if (input == menu.Count.ToString())
      {
        System.Console.WriteLine("Select item to edit");
        string editInput = System.Console.ReadLine();

        T editItem = default;
        if (Int32.TryParse(editInput, out int editIndex))
        {
          editItem = menu[editIndex];
        }

        return new SelectorResults<T>(editItem, true);
      }

      T selection = default;
      if (Int32.TryParse(input, out int index))
      {
        selection = menu[index];
      }
      return new SelectorResults<T>(selection);
    }

    //Helpers

    static IEnumerable<int> GetRange(int min, int max)
    {
      return Enumerable.Range(min, (max - min) + 1);
    }

    static IEnumerable<int> ParseIndexInput(string input)
    {
      string[] indexItems = input.Split(',');

      var ranges = indexItems.Where(i => i.Contains("-"))
        .SelectMany(i => GetRange(Convert.ToInt32(i.Split('-').First()), Convert.ToInt32(i.Split('-').Last())));

      List<int> indexes = indexItems.Where(i => !i.Contains("-")).Select(i => Convert.ToInt32(i)).ToList();
      indexes.AddRange(ranges);

      return indexes.OrderBy(i => i);
    }

  }
}
