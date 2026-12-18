using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

partial class Buddy
{
    void Tests()
    {
        pet.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(async () =>
        {
            try
            {
                if (timed)
                {
                    Open(0);
                    panel.Close();
                    return;
                }

                await DeviceChecks();
                var startX = pet.Left;
                StartDodge(0);
                AnimateDodge(.2);
                if (pet.Left == startX)
                    throw new Exception("dodge");
                AnimateDodge(1);
                if (Math.Abs(pet.Left - startX) > 1)
                    throw new Exception("return");
                Welcome();
                if (art.pose != "back")
                    throw new Exception("relaunch");
                s.history.Clear();
                React("hello");
                var wave = new NAudio.Wave.WaveFormat(16000, 16, 1);
                var stream = new MemoryStream();
                using (var writer = new NAudio.Wave.WaveFileWriter(stream, wave))
                {
                    writer.Write(new byte[32000], 0, 32000);
                }

                if (stream.ToArray().Length < 32044)
                    throw new Exception("WAV");
                if (Protect("test") == "test")
                    throw new Exception("DPAPI");
                for (int i = 0; i < tabs.Length; i++)
                {
                    Open(i);
                    panel.UpdateLayout();
                    if (i == 9)
                        Snap(panel, "lines.png");
                }

                Tab(0);
                panel.UpdateLayout();
                Snap(panel, "panel.png");
                s.muted = false;
                art.silent = false;
                foreach (var kind in new[]
                {
                    "Démon",
                    "Robot",
                    "Pixel",
                    "Škriatok",
                    "Kocúr"
                }

                )
                {
                    s.kind = kind;
                    foreach (var p in phrases.Keys)
                    {
                        React(p);
                        art.t = art.age + 1;
                        art.InvalidateVisual();
                        pet.UpdateLayout();
                        if (kind == "Démon")
                            Snap(art, p + ".png");
                    }
                }

                var seatTest = new Window
                {
                    Width = 350,
                    Height = 240,
                    ShowActivated = false,
                    ShowInTaskbar = false,
                    Opacity = 0
                };
                seatTest.Show();
                seat = new System.Windows.Interop.WindowInteropHelper(seatTest).Handle;
                React("sit");
                Tick();
                if (art.pose != "sit")
                    throw new Exception("sitting");
                seatTest.Close();
                Tick();
                if (art.pose != "fall" && art.pose != "rage")
                    throw new Exception("fall");
                Resize(0);
                if (s.size != 48)
                    throw new Exception("min");
                Resize(1000);
                if (s.size != 760)
                    throw new Exception("max");
                if (Allowed("Bitwarden") || !Allowed("Roblox"))
                    throw new Exception("filter");
                Chat("idem pracovať");
                Mute();
                if (!s.muted)
                    throw new Exception("mute");
                Save();
                if (json.Deserialize<Settings>(File.ReadAllText(data)).size != 760)
                    throw new Exception("save");
                RunChecks();
                File.WriteAllText("pass.txt", "10 panels, 5 presets, " + phrases.Count + " legacy events, window close, WAV, DPAPI, save, bounds, mute, filter, restart, dodge");
                Exit();
                Exit();
            }
            catch (Exception e)
            {
                File.WriteAllText("failure.txt", e.ToString());
                Environment.Exit(1);
            }
        }));
    }

    void Snap(FrameworkElement el, string file)
    {
        var target = new RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        target.Render(el);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(target));
        using (var f = File.Create(file))
            png.Save(f);
    }
}