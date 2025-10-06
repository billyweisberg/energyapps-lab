using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EnergyApps.Console.Views
{
  public class NullUI : IUserInterface
  {

    public void Clear()
    {

    }

    public bool Confirm(string text)
    {
      return true;
    }

    public bool Confirm(string header, string text)
    {
      return true;
    }

    public EditorResults<T> Edit<T>(T item)
    {
      return new EditorResults<T>(item);
    }

    public Dictionary<string, object> EditDictionary(Dictionary<string, object> dictionary)
    {
      return dictionary;
    }

    public IList EditList(IList list)
    {
      return list;
    }

    public T GetInput<T>(string prompt)
    {
      return default(T);
    }

    public void Message(string text)
    {

    }

    public void Message(string header, string text)
    {

    }

    public void Notify(string text)
    {

    }

    public void Notify(string header, string text)
    {

    }

    public SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items)
    {
      return new SelectorResults<T>(default(T));
    }

    public string Select(string header, IEnumerable<string> items)
    {
      return string.Empty;
    }

    public T Select<T>(string header, IEnumerable<T> items)
    {
      return default(T);
    }

    public string[] SelectMultiple(string header, IEnumerable<string> items)
    {
      return new string[] { };
    }

    public T[] SelectMultiple<T>(string header, IEnumerable<T> items)
    {
      return new T[] { };
    }

    public void TimestampMessage(string text)
    {

    }

    public EditorResults<T> Edit<T>(T item, Func<T, string> getLabel)
    {
      return new EditorResults<T>(item);
    }

    public T Select<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      return default(T);
    }

    public T[] SelectMultiple<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      return new T[] { };
    }

    public SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items, Func<T, string> getLabel)
    {
      return new SelectorResults<T>(default(T));
    }

    public EditorResults<IEnumerable<T>> EditList<T>(string header, IEnumerable<T> items, Func<T, string> getLabel, Func<T> itemFactory)
    {

      return new EditorResults<IEnumerable<T>>(new List<T>());
    }

    public void Log(string text)
    {
      
    }

    public void Write(string text)
    {
      
    }

    public void WriteLine(string text)
    {
      
    }

    public void WriteHeader(string text)
    {
      throw new NotImplementedException();
    }

    public string GetInput(string prompt)
    {
      return string.Empty;
    }

    public int GetIntegerInput(string prompt)
    {
      return 0;
    }

    public bool YesNo(string prompt)
    {
      return true;
    }

    public void WriteLine()
    {
      
    }

    public string ReadLine()
    {
      return string.Empty;
    }
  }
}
