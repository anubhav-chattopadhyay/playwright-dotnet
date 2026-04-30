using Microsoft.Extensions.Configuration;

public static class Config
{
    public static TestSettings Settings { get; private set; }

    public static void Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        Settings = config.GetSection("TestSettings").Get<TestSettings>();
    }
}