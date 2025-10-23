using Microsoft.Extensions.Configuration;

namespace Configuration;

class Program
{
    static void Main()
    {
        IConfiguration? config = null; // declare outside try

        try
        {
            config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsetting.json", optional: false, reloadOnChange: true)
                .Build();
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Configuration file missing: {ex.FileName}");
        }

        if (config != null)
        {
            // Read simple values
            string appName = config["AppSettings:AppName"];
            string version = config["AppSettings:Version"];
            int maxUsers = int.Parse(config["AppSettings:MaxUsers"]);

            // Read connection string
            string connStr = config.GetConnectionString("DefaultConnection");

            Console.WriteLine($"App: {appName} v{version}");
            Console.WriteLine($"Max Users: {maxUsers}");
            Console.WriteLine($"Connection: {connStr}");
        }
        else
        {
            Console.WriteLine("Cannot read configuration, file missing.");
        }
    }
}