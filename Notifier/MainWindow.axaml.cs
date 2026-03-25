using Avalonia.Controls;
using Avalonia.Input;

namespace Notifier;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnWindowClicked(object? sender, PointerPressedEventArgs e)
    {
        Close();
    }
}
