using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace System.Linq
{
  public static class LinqExtensions
  {
    public delegate void Func<TArg0>(TArg0 element);
    /// <summary>
    /// Executes an Update statement block on all elements in an IEnumerable<T> sequence.
    /// </summary>
    /// <typeparam name="TSource">The source element type.</typeparam>
    /// <param name="source">The source sequence.</param>
    /// <param name="update">The update statement to execute for each element.</param>
    /// <returns>The numer of records affected.</returns>
    public static int Update<TSource>(this IEnumerable<TSource> source, Func<TSource> update)
    {
      if (source == null) throw new ArgumentNullException("source");
      if (update == null) throw new ArgumentNullException("update");
      if (typeof(TSource).IsValueType)
        throw new NotSupportedException("value type elements are not supported by update.");

      int count = 0;
      foreach (TSource element in source)
      {
        update(element);
        count++;
      }
      return count;
    }

    public static IEnumerable<T> Flatten<T>(this IEnumerable<T> items, Func<T, IEnumerable<T>> getChildren)
    {
      var stack = new Stack<T>();
      foreach (var item in items)
        stack.Push(item);

      while (stack.Count > 0)
      {
        var current = stack.Pop();
        yield return current;

        var children = getChildren(current);
        if (children == null) continue;

        foreach (var child in children)
          stack.Push(child);
      }
    }

    public static IEnumerable<IEnumerable<TSource>> Batch<TSource>(this IEnumerable<TSource> source, int batchSize)
    {
      var batch = new List<TSource>();
      foreach (var item in source)
      {
        batch.Add(item);
        if (batch.Count == batchSize)
        {
          yield return batch;
          batch = new List<TSource>();
        }
      }

      if (batch.Any()) yield return batch;
    }

    public static Task ForEachAsync<T>(this IEnumerable<T> source, int dop, Func<T, Task> body)
    {
      return Task.WhenAll(
        from partition in Partitioner.Create(source).GetPartitions(dop)
        select Task.Run(async delegate
        {
          using (partition)
            while (partition.MoveNext())
              await body(partition.Current);
        }));
    }

    /// <summary>
    /// Key selector delegate.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="value">Value to extract key information from.</param>
    /// <returns>Key selected from log event.</returns>
    public delegate TKey KeySelector<TValue, TKey>(TValue value);

    /// <summary>
    /// Performs bucket sort (group by) on an array of items and returns a dictionary for easy traversal of the result set.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="inputs">The inputs.</param>
    /// <param name="keySelector">The key selector function.</param>
    /// <returns>
    /// Dictionary where keys are unique input keys, and values are lists of <see cref="AsyncLogEventInfo"/>.
    /// </returns>
    public static Dictionary<TKey, List<TValue>> BucketSort<TValue, TKey>(this IEnumerable<TValue> inputs, KeySelector<TValue, TKey> keySelector)
    {
      var buckets = new Dictionary<TKey, List<TValue>>();

      foreach (var input in inputs)
      {
        var keyValue = keySelector(input);
        List<TValue> eventsInBucket;
        if (!buckets.TryGetValue(keyValue, out eventsInBucket))
        {
          eventsInBucket = new List<TValue>();
          buckets.Add(keyValue, eventsInBucket);
        }

        eventsInBucket.Add(input);
      }

      return buckets;
    }
  }
}
