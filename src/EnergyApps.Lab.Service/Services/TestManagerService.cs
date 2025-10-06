using Grpc.Core;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Service
{
  public class TestManagerService : TestManager.TestManagerBase
  {

    ILogger<TestManagerService> Logger { get; }

    public TestManagerService(ILogger<TestManagerService> logger) : base()
    {
      Logger = logger;
    }

    public override Task<GetTestsResponse> GetTests(GetTestsRequest request, ServerCallContext context)
    {
      var tests = new Tests();
      for (int i = 0; i < 10; i++)
      {
        TestItem item = new TestItem
        {
          PartitionKey = "energyappscom",
          RowKey = Guid.NewGuid().ToString(),
          TestInt = i
        };
        tests.Items.Add(item);
      }

      var response = new GetTestsResponse
      {
        Tests = tests
      };

      return Task.FromResult<GetTestsResponse>(response);
    }

    public override async Task<TestResponse> UnaryCall(TestRequest request, ServerCallContext context)
    {
      //var userAgent = context.RequestHeaders.GetValue("user-agent");

      try
      {
        await Task.Delay(TimeSpan.FromSeconds(1), context.CancellationToken);
      }
      catch (TaskCanceledException)
      {
        Logger.LogWarning("Task Cancelled");
        return default;
      }
      
      var response = new TestResponse()
      {
        Index = 0,
        Count = 1,
        Message = "Hello"
      };

      return response; //Task.FromResult(response);
    }

    public override async Task StreamingFromServer(TestRequest request,
      IServerStreamWriter<TestResponse> responseStream, ServerCallContext context)
    {
      //while (!context.CancellationToken.IsCancellationRequested)
      //{
      //  var response = new TestResponse()
      //  {
      //    Index = i,
      //    Count = request.Count,
      //    Message = "Hello " + i.ToString()
      //  };

      //  await responseStream.WriteAsync(response);
      //  await Task.Delay(TimeSpan.FromSeconds(1));
      //}
      
      Logger.LogInformation("Streaming from server to client");

      for (var i = 0; i < request.Count; i++)
      {
        var response = new TestResponse()
        {
          Index = i,
          Count = request.Count,
          Message = "Hello " + i.ToString()
        };

        await responseStream.WriteAsync(response);

        Logger.LogInformation("Waiting...");
        await Task.Delay(TimeSpan.FromSeconds(1));
      }
    }

    public override async Task<TestResponse> StreamingFromClient(
      IAsyncStreamReader<TestRequest> requestStream, ServerCallContext context)
    {
      //while (await requestStream.MoveNext())
      //{
      //  var message = requestStream.Current;
      //  // ...
      //}

      int count = 0;
      await foreach (var message in requestStream.ReadAllAsync())
      {
        count++;

        Logger.LogInformation("Received message " + count.ToString());
      }

      var response = new TestResponse()
      {
        Count = count,
        Message = "Done"
      };

      return response;
    }

    public override async Task StreamingBothWays(IAsyncStreamReader<TestRequest> requestStream,
      IServerStreamWriter<TestResponse> responseStream, ServerCallContext context)
    {
      //await foreach (var message in requestStream.ReadAllAsync())
      //{
      //  await responseStream.WriteAsync(new TestResponse());
      //}

      // Read requests in a background task.
      var readTask = Task.Run(async () =>
      {
        await foreach (var message in requestStream.ReadAllAsync(context.CancellationToken))
        {
          // Process request.
          Logger.LogInformation("Received message " + message.Count.ToString());
        }
      });

      // Send responses until the client signals that it is complete.
      int messagesSent = 0;
      while (!readTask.IsCompleted)
      {
        var response = new TestResponse();
        messagesSent++;
        response.Count = messagesSent;
        response.Message = "Response from service";

        Logger.LogInformation("Sending message " + messagesSent.ToString());

        await responseStream.WriteAsync(response);
        await Task.Delay(TimeSpan.FromSeconds(1), context.CancellationToken);
      }
    }
  }
}
