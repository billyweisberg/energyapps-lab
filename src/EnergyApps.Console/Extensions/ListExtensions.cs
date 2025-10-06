using System;
using System.Text;

namespace System.Collections.Generic
{
  public static class ListExtensions
  {
    public static void Replace<T>(this List<T> items, T oldItem, T newItem)
    {
      int index = items.IndexOf(oldItem);
      items.RemoveAt(index);
      items.Insert(index, newItem);
    }
  }
}
