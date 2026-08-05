using Avalonia.Controls;

namespace AvaloniaClipboardTimestampRepro;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(
            Clipboard ?? throw new InvalidOperationException("Clipboard is unavailable."));
    }
}
