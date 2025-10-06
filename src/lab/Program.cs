using EnergyApps.Console.Views;
using EnergyApps.Lab.Service;
using EnergyApps.Lab.Shared;
using Grpc.Core;
using lab.Test;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProtoBuf.Grpc.ClientFactory;
using ProtoBuf.Meta;
using System;
using System.Threading.Tasks;

namespace lab
{
  class Program
  {
    private static IConfiguration m_config;
    private static string m_token;

    static async Task Main(string[] args)
    {
      Console.Title = "Energy Apps Lab";

      LoadAppSettings();

      var authProvider = new DeviceCodeAuthProvider(m_config);
      m_token = await authProvider.GetAccessToken(new string[] { m_config["scope"] });

      RuntimeTypeModel.Default.Add(typeof(DateTimeOffset), false).SetSurrogate(typeof(DateTimeOffsetSurrogate));

      //Services
      var services = new ServiceCollection()
      .AddLogging(builder =>
      {
        builder.AddSimpleConsole(options =>
        {
          options.IncludeScopes = true;
          options.SingleLine = true;
          options.TimestampFormat = "hh:mm:ss ";
        });
        builder.SetMinimumLevel(LogLevel.Debug);
      })

      //View Management
      .AddSingleton<IUserInterface, ConsoleUserInterface>()
      .AddSingleton<ConsoleViewManager>()
      .AddSingleton<ViewHub>()
      .AddSingleton<DataViewBuilder>()

      //App Views
      .AddTransient<PropertyEditorView>()
      .AddTransient<TestView>()
      .AddTransient<CodeFirstTestView>()

      .AddSingleton<MainView>();

      ConfigureServices(services);

      var serviceProvider = services.BuildServiceProvider();

      //Application
      var menu = serviceProvider.GetService<MainView>();
      menu.LoadData();
      menu.Show();

      Console.ReadLine();
    }

    static void ConfigureServices(IServiceCollection services)
    {
      services.AddGrpcClient<TestManager.TestManagerClient>(o =>
      {
        o.Address = new Uri("https://localhost:5001");
      });

      services.AddCodeFirstGrpcClient<ITestService>(o =>
      {
        o.Address = new Uri("https://localhost:5001");
      })
        .ConfigureChannel(options =>
        {
          var credentials = CallCredentials.FromInterceptor((context, metadata) =>
          {
            if (!string.IsNullOrEmpty(m_token))
            {
              metadata.Add("Authorization", $"Bearer {m_token}");
            }
            return Task.CompletedTask;
          });

          options.Credentials = ChannelCredentials.Create(new SslCredentials(), credentials);
        });

    }

    static void LoadAppSettings()
    {
      m_config = new ConfigurationBuilder()
        .SetBasePath(System.IO.Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json")
        .Build();
    }
  }
}
