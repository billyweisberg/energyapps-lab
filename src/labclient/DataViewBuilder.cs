using EnergyApps.LabServer.Protos;
using System;
using System.Collections.Generic;
using System.Text;

namespace labclient
{
  public class DataViewBuilder
  {
    //Item Labels
    public string GetLabel(TestItem item)
    {
      return $"{item.PartitionKey} {item.RowKey} {item.TestInt}";
    }

    //Tables
    public string GetTableView(IEnumerable<TestItem> items)
    {
      return items.ToStringTable<TestItem>(t => t.PartitionKey, t => t.RowKey, t => t.TestInt);
    }
  }
}
