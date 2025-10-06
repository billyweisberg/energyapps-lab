using EnergyApps.Lab.Shared;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Web.Resource;
using ProtoBuf.Grpc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Service
{
  public class TestService : ITestService
  {

    static string[] scopeRequiredByAPI = new string[] { "access_as_user" };

    ILogger Logger { get; }

    public TestService(ILogger<TestService> logger)
    {
      Logger = logger;
    }

    [Authorize]
    public Task<TestDTO[]> GetTests(TestMessage message, CallContext context = default)
    {
      var httpContext = context.ServerCallContext.GetHttpContext();
      httpContext.VerifyUserHasAnyAcceptedScope(scopeRequiredByAPI);

      var items = new List<TestDTO>();

      for (int i = 0; i < 10; i++)
      {
        TestDTO item = TestDataFactory.CreateTest();

        items.Add(item);
      }

      return Task.FromResult<TestDTO[]>(items.ToArray());
    }

    public Task<TestReply> UnaryTestAsync(TestMessage message, CallContext context = default)
    {
      return Task.FromResult(new TestReply() { Response = "Hello World"});
    }

    public IAsyncEnumerable<TestDTO> StreamingfromServer(CallContext context = default)
        => StreamingfromServer(context.CancellationToken);

    private async IAsyncEnumerable<TestDTO> StreamingfromServer([EnumeratorCancellation] CancellationToken cancel)
    {
      while (!cancel.IsCancellationRequested)
      {
        try
        {
          await Task.Delay(TimeSpan.FromSeconds(5), cancel);
        }
        catch (TaskCanceledException ex)
        {

          Logger.LogError(ex, "Cancelled");
          break;
        }
 
        yield return TestDataFactory.CreateTest();
      }
    }

    public async Task StreamingFromClient(IAsyncEnumerable<TestDTO> source, CallContext context = default)
    {
      
      await context.ConsumeAsync<TestDTO>(source, ProcessFromClient);
    }

    private async ValueTask ProcessFromClient(TestDTO data, CallContext context)
    {
      await Task.Delay(TimeSpan.FromSeconds(1));

      Logger.LogInformation(data.Test);
    }

    public IAsyncEnumerable<TestDTO> StreamingBothWays(IAsyncEnumerable<TestDTO> source, CallContext context = default)
    {
      return context.FullDuplexAsync<TestDTO,TestDTO>(Producer, source, ProcessFromClient);

      // this works

      //Task streamFromClient = Task.Run(async () => await StreamingFromClient(source, context));
      //return StreamingfromServer(context);
    }

    private async IAsyncEnumerable<TestDTO> Producer(CallContext context = default)
    {
      var cancel = context.CancellationToken;

      while (!cancel.IsCancellationRequested)
      {
        try
        {
          await Task.Delay(TimeSpan.FromSeconds(1), cancel);
        }
        catch (TaskCanceledException ex)
        {

          Logger.LogError(ex, "Cancelled");
          break;
        }

        yield return TestDataFactory.CreateTest();
      }
    }
  }
}
