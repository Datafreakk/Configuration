namespace Configurationwithkv;

public class AppConfiguration
{
    public string WelcomeMessage { get; set; } 
    public string UserName { get; set; } = "";
    public bool UseKeyVault { get; set; }
    public bool EnableDetailedLogging { get; set; } 
    public string Abc { get; set; }
}