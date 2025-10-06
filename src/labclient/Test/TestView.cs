using EnergyApps.Console.Views;
using EnergyApps.LabServer.Protos;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace labclient.Test
{
  public class TestView : ConsoleViewBase
  {
    IUserInterface m_ui;
    ViewHub m_viewHub;
    DataViewBuilder m_dataViewBuilder;

    private readonly TestManager.TestManagerClient m_client;
    private readonly TestEvents.TestEventsClient m_eventClient;

    public TestView(IConsole console , IUserInterface ui, ViewHub viewHub, DataViewBuilder dataViewBuilder, 
      TestManager.TestManagerClient client, TestEvents.TestEventsClient eventsClient) : base(console)
    {
      m_ui = ui;
      m_dataViewBuilder = dataViewBuilder;
      m_viewHub = viewHub;

      m_client = client;
      m_eventClient = eventsClient;

      Header = "Test Items";
      Menu.Add(new MenuCommand("List", "", ListItems));
      Menu.Add(new MenuCommand("Subscribe", "", Subscribe));

    }

    public override void LoadData()
    {
      

      
    }

    void ListItems()
    {
      var response = m_client.Get(new GetRequest
      {
        PartitionKey = "energyappscom"
      });

      foreach (TestItem item in response.Tests.Items)
      {
        m_ui.WriteLine($"Received {item.PartitionKey}.");
      }

      m_ui.Confirm("Continue");
    }

    void Subscribe()
    {
      var request = new SubscribeRequest();
      string[] filter = new string[]{ "all" };
      request.Filter.AddRange(filter);

      using var stream = m_eventClient.Subscribe(request);

      var tokenSource = new CancellationTokenSource();

      var task = DisplayAsync(stream.ResponseStream, tokenSource.Token);

      m_ui.Confirm("Continue");

      tokenSource.Cancel();
      task.Wait();
    }

    static async Task DisplayAsync(IAsyncStreamReader<TestEventData> stream, CancellationToken token)
    {
      try
      {
        await foreach (var eventData in stream.ReadAllAsync(token))
        {
          Console.WriteLine($"{eventData.EventName}: {eventData.EventValue}");
        }
      }
      catch (RpcException e) when (e.StatusCode == StatusCode.Cancelled)
      {
        return;
      }
      catch (OperationCanceledException)
      {
        Console.WriteLine("Finished.");
      }
    }
  }
}
