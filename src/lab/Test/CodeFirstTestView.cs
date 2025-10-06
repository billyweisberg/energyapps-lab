using EnergyApps.Console.Views;
using EnergyApps.Lab.Service;
using EnergyApps.Lab.Shared;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProtoBuf.Grpc;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace lab.Test
{
  public class CodeFirstTestView : ConsoleViewBase
  {
    readonly IUserInterface m_ui;
    readonly ViewHub m_viewHub;
    readonly DataViewBuilder m_dataViewBuilder;

    private readonly ITestService m_client;

    private ILogger Logger { get;  }

    public CodeFirstTestView(IUserInterface ui, ILogger<CodeFirstTestView> logger, ViewHub viewHub, DataViewBuilder dataViewBuilder,
      ITestService client) : base(ui)
    {
      m_ui = ui;
      m_dataViewBuilder = dataViewBuilder;
      m_viewHub = viewHub;

      m_client = client;
      Logger = logger;

      Header = "Test Items";
      Menu.Add(new MenuCommand("List", "", ListItems));
      Menu.Add(new MenuCommand("Unary Call", "", UnaryCall));
      Menu.Add(new MenuCommand("Streaming From Server", "", StreamingFromServer));
      Menu.Add(new MenuCommand("Streaming From Client", "", StreamingFromClient));
      Menu.Add(new MenuCommand("Streaming Both Ways", "", StreamingBothWays));
    }

    public override void LoadData()
    {
    }

    void ListItems()
    {
      var message = new TestMessage
      {
        Message = "Sending"
      };

      var response = m_client.GetTests(message).Result;

      string view = m_dataViewBuilder.GetTableView(response);
      m_ui.Notify(view);
    }

    void UnaryCall()
    {
      var message = new TestMessage
      {
        Message = "Sending"
      };

      try
      {
        m_ui.WriteLine("Sending request...");

        var response = m_client.UnaryTestAsync(message).Result;
        string view = m_dataViewBuilder.GetLabel(response);
        m_ui.Notify(view);
      }
      catch (RpcException ex) when (ex.StatusCode == StatusCode.DeadlineExceeded)
      {
        m_ui.Notify("Deadline exceeded");
      }
      
    }

    async void StreamingFromServer()
    {
      var cancel = new CancellationTokenSource(TimeSpan.FromMinutes(.5));
      var options = new CallOptions(cancellationToken: cancel.Token);
      try
      {
        await foreach (var time in m_client.StreamingfromServer(new CallContext(options)))
        {
          m_ui.WriteLine($"The time is now: {time.Test}");
        }
      }
      catch (RpcException ex)
      {
        UI.Notify(ex.Message);  
      }
      
    }

    async void StreamingFromClient()
    {

      var cancel = new CancellationTokenSource(TimeSpan.FromMinutes(.5));
      var options = new CallOptions(cancellationToken: cancel.Token);

      try
      {
        await m_client.StreamingFromClient(StreamingfromClient(cancel.Token), new CallContext(options));
      }
      catch (RpcException ex)
      {
        Logger.LogError(ex, "Cancelled");
      }
      
    }

    private async IAsyncEnumerable<TestDTO> StreamingfromClient([EnumeratorCancellation] CancellationToken cancel)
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

    async void StreamingBothWays()
    {
      var cancel = new CancellationTokenSource(TimeSpan.FromMinutes(.5));
      var options = new CallOptions(cancellationToken: cancel.Token);
      try
      {
        m_ui.WriteLine();
        await foreach (var time in m_client.StreamingBothWays(StreamingfromClient(cancel.Token), new CallContext(options)))
        {
          m_ui.WriteLine($"The time is now: {time.Test}");
        }
      }
      catch (RpcException ex)
      {
        UI.Notify(ex.Message);
      }
    }
  }
}
