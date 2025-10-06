using Grpc.Core;
using ProtoBuf.Grpc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Shared
{
  [ServiceContract]
  public interface ITestService
  {
    [OperationContract]
    Task<TestDTO[]> GetTests(TestMessage message, CallContext context = default);

    [OperationContract]
    Task<TestReply> UnaryTestAsync(TestMessage message, CallContext context = default);

    [OperationContract]
    IAsyncEnumerable<TestDTO> StreamingfromServer(CallContext context = default);

    [OperationContract]
    Task StreamingFromClient(IAsyncEnumerable<TestDTO> source, CallContext context = default);

    [OperationContract]
    IAsyncEnumerable<TestDTO> StreamingBothWays(IAsyncEnumerable<TestDTO> source, CallContext context = default);
  }
}
