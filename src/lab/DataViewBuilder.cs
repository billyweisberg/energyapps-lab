using EnergyApps.Lab.Service;
using EnergyApps.Lab.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab
{
  public class DataViewBuilder
  {
    //Item Labels
    public string GetLabel(TestItem item)
    {
      return $"{item.PartitionKey} {item.RowKey} {item.TestInt}";
    }

    public string GetLabel(TestResponse item)
    {
      return $"{item.Index} {item.Count} {item.Message}";
    }

    public string GetLabel(TestMessage item)
    {
      return $"Request: {item.Message}";
    }

    public string GetLabel(TestReply item)
    {
      return $"Response: {item.Response}";
    }

    //Tables
    public string GetTableView(IEnumerable<TestItem> items)
    {
      return items.ToStringTable<TestItem>(t => t.PartitionKey, t => t.RowKey, t => t.TestInt);
    }

    public string GetTableView(IEnumerable<TestDTO> items)
    {
      return items.ToStringTable<TestDTO>(t => t.PartitionKey, t => t.RowKey, t => t.TestInt);
    }
  }
}
