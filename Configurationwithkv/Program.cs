using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Configurationwithkv.Services;

namespace Configurationwithkv;

public class Program
{
    public static async  Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        //This returns  builder and hostcontext already 
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((hostContext, builder) =>
            {
                var evnName = hostContext.HostingEnvironment.EnvironmentName;

                // Add configuration files
                builder.AddJsonFile($"appsettings.json", optional: false, reloadOnChange: true);
                builder.AddJsonFile($"appsettings.{evnName}.json", optional: false, reloadOnChange: true);
                builder.AddEnvironmentVariables();

                var configuration = builder.Build();
                AddKeyVaultConfiguration(builder, configuration);

            })
            .ConfigureServices((hostContext, services) =>
            {
                
                services.Configure<AppConfiguration>(hostContext.Configuration.GetSection("AppConfiguration"));
                services.AddHostedService<HelloWorldService>();
            });
        
    }
  //Custom configuration method to builder
    private static void AddKeyVaultConfiguration(IConfigurationBuilder builder, IConfiguration configuration)
    {
        var usekeyvault = configuration.GetValue<bool>("AppConfiguration:UseKeyVault");
        if (!usekeyvault) return;
    
        var keyvaulturl = Environment.GetEnvironmentVariable("KV_URI");
        if (string.IsNullOrEmpty(keyvaulturl))
        {
            Console.WriteLine("Warning: KV_URI environment variable not set.");
            return;
        }

        try
        {
            builder.AddAzureKeyVault(new Uri(keyvaulturl), new DefaultAzureCredential());
            Console.WriteLine($"Connected to Key Vault: {keyvaulturl}");

        }
        catch(Exception ex)
        {
            Console.WriteLine($"Failed to connect to keyvault {ex.Message}");
        }
    }
}