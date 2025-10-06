using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EnergyApps.Lab.Shared;
using EnergyApps.LabServer.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace EnergyApps.LabServer
{
  public class TestEventService : TestEvents.TestEventsBase
  {
    private readonly ILogger m_logger;
    private readonly ITestEventSubscriberFactory m_subscriberFactory;


    public TestEventService(ILogger<TestEventService> logger, ITestEventSubscriberFactory subscriberFactory)
    {
      m_logger = logger;
      m_subscriberFactory = subscriberFactory;
    }

    public override async Task Subscribe(SubscribeRequest request, IServerStreamWriter<TestEventData> responseStream, ServerCallContext context)
    {
      var subscriber = m_subscriberFactory.GetSubscriber(request.Filter.ToArray());

      subscriber.Update += async (sender, args) =>
          await WriteUpdateAsync(responseStream, args.EventName, args.EventValue);

      await AwaitCancellation(context.CancellationToken);
    }

    private async Task WriteUpdateAsync(IServerStreamWriter<TestEventData> stream, string eventName, int eventValue)
    {
      try
      {
        await stream.WriteAsync(new TestEventData
        {
          EventName = eventName,
          EventValue = (int)(eventValue * 10),
          Time = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow)
        });
      }
      catch (Exception e)
      {
        // Handle any errors caused by broken connection, etc.
        m_logger.LogError($"Failed to write message: {e.Message}");
      }
    }

    private static Task AwaitCancellation(CancellationToken token)
    {
      var completion = new TaskCompletionSource<object>();
      token.Register(() => completion.SetResult(null));
      return completion.Task;
    }
  }
}
