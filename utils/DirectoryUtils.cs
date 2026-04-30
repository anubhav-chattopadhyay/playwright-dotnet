

public class DirectoryUtils
{
    public static string GetRootDir()
    {
        var currentDirectory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

        while (currentDirectory != null)
        {
            var solutionFile = currentDirectory.GetFiles("*.csproj").FirstOrDefault();

            if (solutionFile != null)
            {
                return currentDirectory.FullName;
            }
            currentDirectory = currentDirectory.Parent;
        }
        throw new Exception("Could not find the solution (.sln) file in the directory hierarchy.");
    }
}