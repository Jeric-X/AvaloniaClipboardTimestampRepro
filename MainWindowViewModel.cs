using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia.Input;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaClipboardTimestampRepro;

public partial class MainWindowViewModel : ObservableObject
{
    private const string TimestampFormat = "TIMESTAMP";
    private readonly IClipboard _clipboard;

    [ObservableProperty]
    private string _status = "Click Get format list to inspect the current clipboard formats.";

    public ObservableCollection<string> Formats { get; } = [];

    public IAsyncRelayCommand CopyRandomValueCommand { get; }
    public IAsyncRelayCommand RefreshFormatsCommand { get; }
    public IAsyncRelayCommand GetTimestampCommand { get; }

    public MainWindowViewModel(IClipboard clipboard)
    {
        _clipboard = clipboard;
        CopyRandomValueCommand = new AsyncRelayCommand(CopyRandomValueAsync);
        RefreshFormatsCommand = new AsyncRelayCommand(RefreshFormatsAsync);
        GetTimestampCommand = new AsyncRelayCommand(GetTimestampAsync);
    }

    private async Task CopyRandomValueAsync()
    {
        var value = Random.Shared.NextInt64().ToString();
        var transfer = new DataTransfer();
        var item = new DataTransferItem();
        item.Set(DataFormat.Text, value);
        transfer.Add(item);

        await _clipboard.SetDataAsync(transfer);
        Status = $"Copied random text: {value} (without {TimestampFormat}).";
    }

    private async Task RefreshFormatsAsync()
    {
        Formats.Clear();

        var formats = await _clipboard.GetDataFormatsAsync();
        if (formats is null || formats.Count == 0)
        {
            Status = "The clipboard has no available formats.";
            return;
        }

        foreach (var format in formats)
            Formats.Add($"{format.Kind}: {format.Identifier}");

        Status = $"Read {formats.Count} format(s).";
    }

    private async Task GetTimestampAsync()
    {
        using var transfer = await _clipboard.TryGetDataAsync();
        if (transfer is null)
        {
            Status = "The clipboard is empty.";
            return;
        }

        var timestamp = DataFormat.CreateBytesPlatformFormat(TimestampFormat);
        var startedAt = Stopwatch.GetTimestamp();
        var value = await transfer.TryGetValueAsync(timestamp);
        var elapsed = Stopwatch.GetElapsedTime(startedAt);

        Status = value is null
            ? $"{TimestampFormat} returned no data after {elapsed.TotalSeconds:F2} seconds."
            : $"{TimestampFormat} returned {value.Length} byte(s) in {elapsed.TotalMilliseconds:F0} ms.";
    }
}
