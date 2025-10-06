using EnergyApps.Console.Views;
using EnergyApps.Lab.Service;
using Grpc.Core;
using System;
using System.Threading.Tasks;

namespace lab.Test
{
  public class TestView : ConsoleViewBase
  {
    readonly IUserInterface m_ui;
    readonly ViewHub m_viewHub;
    readonly DataViewBuilder m_dataViewBuilder;

    private readonly TestManager.TestManagerClient m_client;

    public TestView(IUserInterface ui, ViewHub viewHub, DataViewBuilder dataViewBuilder,
      TestManager.TestManagerClient client) : base(ui)
    {
      m_ui = ui;
      m_dataViewBuilder = dataViewBuilder;
      m_viewHub = viewHub;

      m_client = client;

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
      var response = m_client.GetTests(new GetTestsRequest
      {
        PartitionKey = "energyappscom"
      });

      string view = m_dataViewBuilder.GetTableView(response.Tests.Items);
      m_ui.Notify(view);
    }

    void UnaryCall()
    {
      var request = new TestRequest()
      {
        Count = 10
      };

      try
      {
        m_ui.WriteLine("Sending request...");

        var response = m_client.UnaryCall(request, deadline: DateTime.UtcNow.AddSeconds(5));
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
      var request = new TestRequest()
      {
        Count = 10
      };

      using var call = m_client.StreamingFromServer(request);

      await foreach (var response in call.ResponseStream.ReadAllAsync())
      {
        string view = m_dataViewBuilder.GetLabel(response);
        m_ui.WriteLine(view);
      }

      //while (await call.ResponseStream.MoveNext())
      //{
      //  Console.WriteLine("Greeting: " + call.ResponseStream.Current.Message);
      //}
    }

    async void StreamingFromClient()
    {
      using var call = m_client.StreamingFromClient();

      for (var i = 0; i < 10; i++)
      {
        var request = new TestRequest()
        {
          Count = i
        };

        await call.RequestStream.WriteAsync(request);
        await Task.Delay(TimeSpan.FromSeconds(1));
      }

      await call.RequestStream.CompleteAsync();

      var response = await call;

      string view = m_dataViewBuilder.GetLabel(response);
      m_ui.WriteLine(view);
    }

    async void StreamingBothWays()
    {
      // 1. Starts a new bi- directional streaming call by calling EchoClient.Echo.
      // 2. Creates a background task to read messages from the service using ResponseStream.ReadAllAsync().
      // 3. Sends messages to the server with RequestStream.WriteAsync.
      // 4. Notifies the server it has finished sending messages with RequestStream.CompleteAsync().
      // 5. Waits until the background task has read all incoming messages.

      using var call = m_client.StreamingBothWays();

      var readTask = Task.Run(async () =>
      {
        m_ui.WriteLine("Starting to read messages");

        await foreach (var response in call.ResponseStream.ReadAllAsync())
        {
          string view = m_dataViewBuilder.GetLabel(response);
          m_ui.WriteLine(view);

          await Task.Delay(TimeSpan.FromSeconds(1));
        }
      });

      m_ui.WriteLine("Starting to send messages");

      for (var i = 0; i < 10; i++)
      {
        var request = new TestRequest()
        {
          Count = i
        };

        await call.RequestStream.WriteAsync(request);
        await Task.Delay(TimeSpan.FromSeconds(1));
      }

      m_ui.WriteLine("Disconnecting");

      await call.RequestStream.CompleteAsync();
      await readTask;
    }
  }
}
