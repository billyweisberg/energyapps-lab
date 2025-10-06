using EnergyApps.Console.Views;
using EnergyApps.LabServer.Protos;
using labclient.Test;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace labclient
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.Title = "Energy Apps Lab";

      //Configuration
      var siteSettings = new Dictionary<string, string>
      {
        {"FileStorage", @"C:\tripkit"},
      };

      ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
      configurationBuilder.AddInMemoryCollection(siteSettings);
      IConfiguration configuration = configurationBuilder.Build();

      //Services
      var services = new ServiceCollection()
      .AddSingleton<IConfiguration>(configuration)
      .AddLogging(logging =>
      {
        logging.AddConsole(options => options.TimestampFormat = "yyyy/MM/dd HH:mm:ss.ff");
        logging.SetMinimumLevel(LogLevel.Debug);
      })

      //.AddSingleton<Func<DeploymentBuilderView>>(x => x.GetService<DeploymentBuilderView>)

      //Data
      //.AddSingleton<DataAccess>()
      //.AddSingleton<IFileProvider>(fileStorage)
      //.AddSingleton<OpsDataFactory>()
      //.AddTransient<TemplateExporter>()

      //Services
      //.AddSingleton<StackManager>()
          
      //View Management
      .AddSingleton<IConsole, ConsoleWrapper>()
      .AddSingleton<IUserInterface, ConsoleUserInterface>()
      .AddSingleton<ConsoleViewManager>()
      .AddSingleton<ViewHub>()
      .AddSingleton<DataViewBuilder>()
          
      //App Views
      .AddTransient<PropertyEditorView>()
      .AddTransient<TestView>()

      .AddSingleton<MainView>();

      ConfigureServices(services);

      var serviceProvider = services.BuildServiceProvider();

      //ILogger<Program> logger = serviceProvider.GetService<ILoggerFactory>()
      //    .CreateLogger<Program>();

      //logger.LogDebug("Starting application");

      //Application
      var menu = serviceProvider.GetService<MainView>();
      menu.LoadData();
      menu.Show();

      //logger.LogDebug("All done!");
      Console.ReadLine();

    }

    static void ConfigureServices(IServiceCollection services)
    {
      //services.AddAWSService<IAmazonDynamoDB>();
      services.AddGrpcClient<TestManager.TestManagerClient>(o =>
       {
         o.Address = new Uri("https://localhost:5001");
       });

      services.AddGrpcClient<TestEvents.TestEventsClient>(o =>
      {
        o.Address = new Uri("https://localhost:5001");
      });
    }
  }
}
