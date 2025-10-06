using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace EnergyApps.Lab.Service
{
  public class ServerLoggerInterceptor : Interceptor
  {
    private readonly ILogger m_logger;

    public ServerLoggerInterceptor(ILogger<ServerLoggerInterceptor> logger)
    {
      m_logger = logger;
    }
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
      m_logger.LogInformation($"gRPC call {context.Method}.");

      try
      {
        return await continuation(request, context);
      }
      catch (Exception ex)
      {
        m_logger.LogError(ex, $"Error thrown by {context.Method}.");

        throw;
      }
    }
  }
}
