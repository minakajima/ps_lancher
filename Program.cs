using System.Diagnostics;

// cmdArgs[0] は exe 自身のパス。コマンド引数は cmdArgs[1] 以降
var cmdArgs = Environment.GetCommandLineArgs();
if (cmdArgs.Length >= 3 && cmdArgs[1] == "code")
{
    Process.Start(new ProcessStartInfo
    {
        FileName = "code",
        Arguments = $"\"{cmdArgs[2]}\"",
        UseShellExecute = true
    });
}
