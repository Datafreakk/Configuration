using Configurationwithkv;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
namespace Configurationwithkv.Services;

public class HelloWorldService : IHelloWorldService, IHostedService
{
    private readonly AppConfiguration _config;
    private readonly ILogger<HelloWorldService> _logger;
    private readonly IHostApplicationLifetime _appLifetime;

    public HelloWorldService(IOptions<AppConfiguration> config,
        ILogger<HelloWorldService> logger,
        IHostApplicationLifetime appLifetime)
    {
        _config = config.Value;
        _logger = logger;
        _appLifetime = appLifetime;
    }     
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await RunAsync();
        _appLifetime.StopApplication();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;


    public async Task RunAsync()
    {
        _logger.LogInformation("Starting Hello World Console Application");

        if (_config.EnableDetailedLogging)
        {
            _logger.LogInformation("Configuration loaded:");
            _logger.LogInformation("  UseKeyVault: {UseKeyVault}", _config.UseKeyVault);
            _logger.LogInformation("  UserName: {UserName}", _config.UserName);
            _logger.LogInformation("abc from local prod {Abc}" , _config.Abc);
        }
        
        Console.WriteLine(_config.WelcomeMessage);
        Console.WriteLine($"Hello , {_config.UserName}!");
        //Console.WriteLine($"Local prod, {_config.Abc}");

        await Task.Delay(1000);
        _logger.LogInformation("Hello World Console Application completed");
    }
    
}