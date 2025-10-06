using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnergyApps.LabServer.Protos;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace EnergyApps.LabServer
{
    public class TestManagerService : TestManager.TestManagerBase
    {
    public override Task<GetResponse> Get(GetRequest request, ServerCallContext context)
    {
      var tests = new Tests();
      for(int i = 0; i < 10; i++ )
      {
        TestItem item = new TestItem
        {
          PartitionKey = "energyappscom",
          RowKey = Guid.NewGuid().ToString(),
          TestInt = i
        };
        tests.Items.Add(item);
      }

      var response = new GetResponse
      {
        Tests = tests
      };

      return Task.FromResult<GetResponse>(response);
    }
  }
}
