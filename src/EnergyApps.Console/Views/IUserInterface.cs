using System;
using System.Collections;
using System.Collections.Generic;

namespace EnergyApps.Console.Views
{
  public interface IUserInterface
  {

    //Output

    void Clear();

    void Message(string text);

    void Message(string header, string text);

    void Log(string text);

    void TimestampMessage(string text);

    bool Confirm(string text);

    bool Confirm(string header, string text);

    void Notify(string text);

    void Notify(string header, string text);

    void Write(string text);

    void WriteLine();

    void WriteLine(string text);

    void WriteHeader(string text);

    //Editor

    EditorResults<T> Edit<T>(T item);

    EditorResults<T> Edit<T>(T item, Func<T, string> getLabel);

    IList EditList(IList list);

    EditorResults<IEnumerable<T>> EditList<T>(string header, IEnumerable<T> items, Func<T, string> getLabel, Func<T> itemFactory);

    Dictionary<string, object> EditDictionary(Dictionary<string, object> dictionary);

    //Input
    string ReadLine();

    string GetInput(string prompt);

    int GetIntegerInput(string prompt);

    T GetInput<T>(string prompt);

    bool YesNo(string prompt);

    //Selection

    string Select(string header, IEnumerable<string> items);

    T Select<T>(string header, IEnumerable<T> items, Func<T,string> getLabel);

    string[] SelectMultiple(string header, IEnumerable<string> items);

    T[] SelectMultiple<T>(string header, IEnumerable<T> items);

    T[] SelectMultiple<T>(string header, IEnumerable<T> items, Func<T, string> getLabel);

    SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items);

    SelectorResults<T> OptionalSelect<T>(string header, IEnumerable<T> items, Func<T, string> getLabel);

  }
}
