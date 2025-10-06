using System;

namespace EnergyApps.Console.Views
{
  public class SelectorResults<T>
  {
    public SelectorResults()
    {
      Item = default(T);
      IsCancelled = true;
      IsEditRequested = false;
      IsNewRequested = false;
      Result = SelectorResult.Cancelled;
    }

    public SelectorResults(Exception error)
    {
      Item = default(T);
      IsCancelled = true;
      IsEditRequested = false;
      IsNewRequested = false;
      HasError = true;
      ErrorMessage = error.Message;
      Result = SelectorResult.Error;
    }

    public SelectorResults(T selectedItem)
    {
      Item = selectedItem;
      IsCancelled = false;
      IsNewRequested = false;
      IsEditRequested = false;
      Result = SelectorResult.Selected;
    }

    public SelectorResults(T selectedItem, bool editRequested)
    {
      Item = selectedItem;
      IsCancelled = false;
      if (!editRequested)
        IsCancelled = true;
      IsEditRequested = editRequested;
      IsNewRequested = false;
      Result = SelectorResult.EditRequested;
    }

    public SelectorResults(bool newRequested)
    {
      Item = default(T);
      IsCancelled = false;
      IsEditRequested = false;
      if (!newRequested)
        IsCancelled = true;
      IsNewRequested = newRequested;
      Result = SelectorResult.NewRequested;
    }

    public readonly T Item;
    public readonly bool IsCancelled;
    public readonly bool IsNewRequested;
    public readonly bool IsEditRequested;
    public readonly bool HasError;
    public readonly string ErrorMessage;
    public readonly SelectorResult Result;
  }

  public enum SelectorResult
  {
    Cancelled,
    Selected,
    EditRequested,
    NewRequested,
    Error
  }
}
