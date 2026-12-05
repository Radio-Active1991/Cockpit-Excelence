// SPDX-License-Identifier: GPL-3.0-only
// Call Tick from your own mod's update; dispose from your mod's unload callback.
// Reference the host FlyoutMFD.dll; never ship a second copy with your mod.
using System;
using FlyoutMFD;

public sealed class DisplayProviderExample : IDisposable
{
    readonly ExternalDisplayChannel channel;
    long nextUpdate;
    public string SourceKey => channel.Key;
    public DisplayProviderExample()
    {
        channel = ExternalDisplays.Register("example-mod", "status", "Example navigation status");
        channel.SetSettingsTitle("Navigation display");
        channel.RegisterToggle("show-title", "Show title", true);
        channel.RegisterNumber("text-size", "Heading text size", 30, 12, 48, 1);
        channel.RegisterText("title", "Title", "EXAMPLE NAV");
        channel.RegisterChoice("units", "Heading units", "Degrees", new[] { "Degrees", "Radians" });
        channel.RegisterButton("units", "Switch heading units", (screenName, pageId) =>
        {
            string next = channel.GetSetting("units") == "Degrees" ? "Radians" : "Degrees";
            channel.TrySetSetting("units", next);
        });
    }
    public void Tick(float headingDegrees)
    {
        long now = Environment.TickCount64;
        if (now < nextUpdate) return;
        nextUpdate = now + 100; // At most10 publications per second.
        if (!channel.IsRequested) { channel.KeepAlive(); return; }
        // Rebuild commands only at your chosen rate, not inside a host callback.
        bool degrees = channel.GetSetting("units") == "Degrees";
        float heading = degrees ? headingDegrees : headingDegrees * MathF.PI / 180;
        string reading = heading.ToString(degrees ? "000.0" : "0.000", System.Globalization.CultureInfo.InvariantCulture);
        string title = channel.GetSetting("show-title") == "true" ? channel.GetSetting("title") : "";
        float textSize = float.Parse(channel.GetSetting("text-size"), System.Globalization.CultureInfo.InvariantCulture);
        bool ok = channel.PublishDrawing(512, 256, new[] {
            ExternalDrawCommand.Rectangle(0, 0, 512, 256, 0x001020, true),
            ExternalDrawCommand.Rectangle(8, 8, 496, 240, 0x00FF80),
            ExternalDrawCommand.Text(24, 24, title, 0x00FF80, 24),
            ExternalDrawCommand.Text(24, 72, "HDG " + reading + (degrees ? " DEG" : " RAD"), 0xFFFFFF, textSize),
            ExternalDrawCommand.Line(24, 120, 488, 120, 0x00FF80)
        });
        if (!ok) throw new InvalidOperationException(channel.LastError);
    }
    public void Dispose() => channel.Dispose();
}
