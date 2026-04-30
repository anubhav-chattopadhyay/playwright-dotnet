using dotenv.net;

namespace tests;

[TestClass]
public class GlobalSetup
{
    [AssemblyInitialize]
    public static void Initialize(TestContext context)
    {
        var currentDir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.ToString();
        string envPath = Path.Combine(currentDir, ".env");
        DotEnv.Load(options: new DotEnvOptions(envFilePaths: new[] { envPath }));
        Console.WriteLine(Environment.GetEnvironmentVariable("BASE_URL"));
    }

}