using Velopack;

namespace AiWorkbench.App;

public static class Program
{
    /// <summary>
    /// Velopack must run first: during install/update/uninstall it calls the exe with special
    /// arguments, runs the hook and exits before any window appears.
    /// </summary>
    [STAThread]
    public static void Main(string[] args)
    {
        VelopackApp.Build()
            .SetArgs(args)
            .Run();

        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
