using Microsoft.Extensions.Configuration;

namespace MEdiaSaverEFDemo;

public static class AppSettings
{
    public static IConfigurationRoot Configuration { get; } =
        new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
}
