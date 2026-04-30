

using Microsoft.Playwright;

namespace Utils;

public class TraceUtils
{
    public static async Task StartTrace(IBrowserContext context)
    {
        await context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    public static async Task StopTrace(IBrowserContext Context, TestContext testContext)
    {
        var rootDir = DirectoryUtils.GetRootDir();
        string resultsFolder = Path.Combine(rootDir, "TestResults");

        if (!Directory.Exists(resultsFolder))
        {
            Directory.CreateDirectory(resultsFolder);
        }
        string tracePath = Path.Combine(resultsFolder, $"{testContext.TestName}.zip");

        await Context.Tracing.StopAsync(new() { Path = tracePath });
    }

}