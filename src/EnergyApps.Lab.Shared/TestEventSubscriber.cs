using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Shared
{

  public class TestEventSubscriber : ITestEventSubscriber
  {
    private readonly TestUpdate[] m_testValues;
    private readonly CancellationTokenSource m_cancellationTokenSource;
    private readonly Task m_task;
    private readonly Random m_random;

    public TestEventSubscriber(string[] names)
    {
      m_random = new Random(42);
      m_testValues = names.Select(s => new TestUpdate(s, m_random.Next(99999))).ToArray();
      m_cancellationTokenSource = new CancellationTokenSource();
      m_task = RunAsync(m_cancellationTokenSource.Token);
    }

    public event EventHandler<TestEventArgs> Update;

    private async Task RunAsync(CancellationToken token)
    {
      try
      {
        while (!token.IsCancellationRequested)
        {
          await Task.Delay(m_random.Next(1000), token);
          if (Update != null)
          {
            var testValue = m_testValues[m_random.Next(m_testValues.Length)];
            var newValue = testValue.EventValue + m_random.Next(-99, 99);
            if (newValue < 0) newValue = 0;
            testValue.EventValue = newValue;
            Update?.Invoke(this, new TestEventArgs(testValue.EventName, testValue.EventValue));
          }
        }
      }
      catch (OperationCanceledException)
      {
        // Ignored
      }
    }

    public void Dispose()
    {
      m_cancellationTokenSource.Cancel();
    }
  }
}
