namespace System.Collections.ObjectModel
{
  public static class ObservableCollectionExtensions
  {
    public static void Replace<T>(this ObservableCollection<T> items, T oldItem, T newItem)
    {
      int index = items.IndexOf(oldItem);
      items.RemoveAt(index);
      items.Insert(index, newItem);
    }
  }
}
