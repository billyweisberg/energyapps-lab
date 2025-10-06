using System;

namespace EnergyApps.Console.Views
{
  public class EditorResults<T>
  {
    public EditorResults()
    {
      Item = default(T);
      IsCancelled = true;
      IsEditRequested = false;
      IsNewRequested = false;
      Result = EditorResult.Cancelled;
    }

    public EditorResults(Exception error)
    {
      Item = default(T);
      IsCancelled = true;
      IsEditRequested = false;
      IsNewRequested = false;
      HasError = true;
      ErrorMessage = error.Message;
      Result = EditorResult.Error;
    }

    public EditorResults(T editedItem)
    {
      Item = editedItem;
      IsCancelled = false;
      IsNewRequested = false;
      IsEditRequested = false;
      Result = EditorResult.Edited;
    }

    public EditorResults(bool newRequested)
    {
      Item = default(T);
      IsCancelled = false;
      IsEditRequested = false;
      if (!newRequested)
        IsCancelled = true;
      IsNewRequested = newRequested;
      Result = EditorResult.NewRequested;
    }

    public readonly T Item;
    public readonly bool IsCancelled;
    public readonly bool IsNewRequested;
    public readonly bool IsEditRequested;
    public readonly bool HasError;
    public readonly string ErrorMessage;
    public readonly EditorResult Result;
  }

  public enum EditorResult
  {
    Cancelled,
    Edited,
    NewRequested,
    Error
  }
}
