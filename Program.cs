using ConsoleAppFramework;

await ConsoleApp.RunAsync(args, Commands.Save);

static class Commands
{
    /// <summary>
    /// Some sort of save command.
    /// </summary>
    public static async Task<int> Save(CancellationToken ct)
    {
        await Task.Delay(1000);
        return 0;
    }
}
