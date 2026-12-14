using System.Windows;
using AiWorkbench.Core;

namespace AiWorkbench.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Title = AppInfo.WindowTitle(AppInfo.GetVersion(typeof(MainWindow).Assembly));
    }
}
