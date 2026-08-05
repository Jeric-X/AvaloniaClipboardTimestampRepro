# Avalonia Clipboard TIMESTAMP Repro

Standalone minimal reproduction project using Avalonia 12.1.0.

```powershell
dotnet run
```

Steps:

1. Click **Copy random text (without TIMESTAMP)**.
2. Click **Get format list** and check whether `Platform: TIMESTAMP` is listed.
3. Click **Get TIMESTAMP** to view its result and elapsed time.

All three buttons are bound to `IAsyncRelayCommand` instances.
