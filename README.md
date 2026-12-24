# NOVA VPN — prank demo

A harmless Windows Forms VPN-themed simulation.

- Full-screen fake VPN client.
- Clicking **Подключиться** starts a 20–30 second visual-only timer.
- A separate full-screen error window appears with a randomly selected fictional VPN error.
- Press **Esc** or use the visible close buttons to exit.

**This is only a visual joke.** It does not connect to a VPN, change network settings, install drivers, or access accounts. The error window is labelled as a demo.

## Build
Requires .NET 8 SDK on Windows:

```powershell
dotnet build VpnPrank/VpnPrank.csproj -c Release
```

The GitHub Actions workflow also publishes a self-contained Windows x64 build artifact.
