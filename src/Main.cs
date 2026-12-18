using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using F = System.Windows.Forms;

partial class Settings
{
    public string versionSeen = "";
    public string localModel = "";
    public string name = "PiČo", kind = "Démon", face = "Okrúhla", skin = "#A17AFF", cloth = "#7347EF", suit = "Mikina", eye = "#6AFFDF", hair = "Bez", hairColor = "#FF637F", hat = "Bez", glasses = "Bez", extra = "Bez", file = "", bubble = "#26223A", voice = "", mode = "Sarkastický", custom = "", notes = "", exclude = "keepass,bitwarden,1password,bank,heslo,password,incognito,inprivate,súkrom,private,authenticator,prihlás,sign in,login,platba", secret = "";
    public int size = 190, rate = 1, pitch = 0, volume = 75, vulgar = 55, sarcasm = 80, noise = 45, freq = 40, aggression = 45, random = 70, interval = 4, runs = 0;
    public bool muted = false, move = true, dodge = true, online = false;
    public double x = -99999, y = 0;
    public List<string> history = new List<string>();
    public Dictionary<string, int> stats = new Dictionary<string, int>();
}

partial class Buddy
{
    static string exe = Assembly.GetExecutingAssembly().Location, home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PiCoAI"), data = Path.Combine(home, "settings.json");
    static bool test, timed;
    static byte[] Resource(string name)
    {
        using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (var m = new MemoryStream())
        {
            st.CopyTo(m);
            return m.ToArray();
        }
    }

    [STAThread]
    static void Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (o, e) => e.Name.StartsWith("NAudio,") ? Assembly.Load(Resource("NAudio.dll")) : null;
        System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
        test = args.Contains("--test");
        timed = args.Contains("--timed");
        if (test)
        {
            home = Path.Combine(Environment.CurrentDirectory, "PiCo-test-" + Guid.NewGuid().ToString("N"));
            data = Path.Combine(home, "test.json");
            Directory.CreateDirectory(home);
            Environment.CurrentDirectory = home;
        }

        Directory.CreateDirectory(home);
        try
        {
            if (!test && Path.GetFileName(exe).EndsWith("-Setup.exe", StringComparison.OrdinalIgnoreCase))
            {
                if (MessageBox.Show("Nainštalovať " + Product + " do " + home + " a vytvoriť odkazy v ponuke Štart a na ploche?", Product, MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;
                string target = Path.Combine(home, Product + ".exe");
                File.Copy(exe, target, true);
                File.WriteAllBytes(Path.Combine(home, "NAudio-license.txt"), Resource("NAudio-license.txt"));
                dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                foreach (var where in new[]
                {
                    Environment.SpecialFolder.Programs,
                    Environment.SpecialFolder.DesktopDirectory
                }

                )
                {
                    dynamic link = shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(where), Product + ".lnk"));
                    link.TargetPath = target;
                    link.WorkingDirectory = home;
                    link.Save();
                }

                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null && key.GetValue("PiCoAI") != null)
                        key.SetValue("PiCoAI", "\"" + target + "\"");
                }

                Process.Start(target);
                return;
            }

            bool first;
            using (var mutex = new System.Threading.Mutex(true, test ? "PiCoAI-test" : "PiCoAI-Desktop-1", out first))
            {
                if (!first)
                {
                    MessageBox.Show("Už beží iná kópia. Ak chceš spustiť " + Product + ", ukonči ju cez fialovú ikonu pri hodinách.");
                    return;
                }

                new Application
                {
                    ShutdownMode = ShutdownMode.OnExplicitShutdown
                };
                var b = new Buddy();
                b.Start();
                Application.Current.Run();
                GC.KeepAlive(mutex);
            }
        }
        catch (Exception e)
        {
            if (test)
                File.WriteAllText("failure.txt", e.ToString());
            else
                MessageBox.Show(e.Message, Product);
            Environment.ExitCode = 1;
        }
    }

    JavaScriptSerializer json = new JavaScriptSerializer
    {
        MaxJsonLength = 16000000
    };
    Settings s = new Settings();
    void Save()
    {
        try
        {
            var tmp = data + ".tmp";
            File.WriteAllText(tmp, json.Serialize(s));
            if (File.Exists(data))
                File.Replace(tmp, data, null);
            else
                File.Move(tmp, data);
        }
        catch
        {
            Status("Nedá sa uložiť nastavenie.");
        }
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")]
    static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr h, out Box r);
    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr h, int n);
    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr h, int n, int v);
    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint key);
    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref Input i);
    struct Input
    {
        public uint size, time;
    }

    struct Box
    {
        public int left, top, right, bottom;
    }

    Window pet, bubble, panel, indicator;
    Art art, preview;
    TextBlock line, flag;
    DispatcherTimer timer = new DispatcherTimer(), slow = new DispatcherTimer();
    F.NotifyIcon tray;
    Random rng = new Random();
    Stopwatch clock = Stopwatch.StartNew();
    double Now
    {
        get
        {
            return clock.Elapsed.TotalSeconds;
        }
    }

    double until, bubbleEnd, lastTouch, lastClick, nextMove = 45, lastDodge, fallY, walkDir, voiceEnd;
    bool quitting, dragging, absent, hot, pass;
    int taps;
    IntPtr seat, handle;
    Point anchor, origin, previous;
    double dpi = 1;
    Rect Area
    {
        get
        {
            var a = F.Screen.FromPoint(new System.Drawing.Point((int)((pet.Left + pet.Width / 2) * dpi), (int)((pet.Top + pet.Height / 2) * dpi))).WorkingArea;
            return new Rect(a.Left / dpi, a.Top / dpi, a.Width / dpi, a.Height / dpi);
        }
    }

    static double Clamp(double x, double a, double b)
    {
        return Math.Max(a, Math.Min(b, x));
    }

    Window Layer(bool input)
    {
        var w = new Window
        {
            Title = Product,
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ResizeMode = ResizeMode.NoResize,
            Topmost = true,
            ShowInTaskbar = false,
            ShowActivated = false,
            SizeToContent = SizeToContent.WidthAndHeight
        };
        w.SourceInitialized += delegate
        {
            var h = new WindowInteropHelper(w).Handle;
            SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x80 | 0x08000000 | (input ? 0 : 32));
        };
        return w;
    }

    void Start()
    {
        if (File.Exists(data))
            try
            {
                s = json.Deserialize<Settings>(File.ReadAllText(data));
            }
            catch
            {
                File.Copy(data, data + ".bak", true);
            }

        if (test)
        {
            s.online = false;
            s.muted = false;
        }

        s.interval = (int)Clamp(s.interval, 3, 5);
        s.size = (int)Clamp(s.size, 48, 760);
        Voices();
        pet = Layer(true);
        pet.Background = null;
        pet.SizeToContent = SizeToContent.Manual;
        art = new Art
        {
            s = s
        };
        pet.Content = art;
        try
        {
            art.Load(s.file);
        }
        catch
        {
            s.file = "";
            s.kind = "Démon";
        }

        var area = SystemParameters.WorkArea;
        pet.Width = s.size / 1.2;
        pet.Height = s.size;
        pet.Left = s.x < -90000 ? area.Left + 12 : s.x;
        pet.Top = s.x < -90000 ? area.Bottom - s.size : s.y;
        pet.Show();
        handle = new WindowInteropHelper(pet).Handle;
        dpi = PresentationSource.FromVisual(pet).CompositionTarget.TransformToDevice.M11;
        Limit();
        BuildBin();
        MakeTools();
        if (!test && s.bin)
        {
            binWindow.Show();
        }

        if (!test)
            hot = RegisterHotKey(handle, 1, 0x4003, 0x4D);
        HwndSource.FromHwnd(handle).AddHook((IntPtr h, int msg, IntPtr w, IntPtr l, ref bool done) =>
        {
            if (msg == 786)
                Mute();
            return IntPtr.Zero;
        });
        pet.Closing += (o, e) =>
        {
            if (!ending)
            {
                e.Cancel = true;
                pet.Dispatcher.BeginInvoke(new Action(Exit));
            }
        };
        Application.Current.SessionEnding += delegate
        {
            ending = true;
            PrivacyOff();
            StopClip();
            Save();
        };
        bubble = Layer(false);
        line = new TextBlock
        {
            MaxWidth = 268,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White
        };
        bubble.Content = new Border
        {
            Child = line,
            CornerRadius = new CornerRadius(17, 17, 17, 4),
            Padding = new Thickness(15, 10, 15, 11),
            BorderBrush = Art.B("#997BFB"),
            BorderThickness = new Thickness(1)
        };
        indicator = Layer(true);
        flag = new TextBlock
        {
            Foreground = Brushes.White,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(12, 7, 12, 7)
        };
        indicator.Content = new Border
        {
            Child = flag,
            Background = Art.B("#AB1946"),
            CornerRadius = new CornerRadius(9)
        };
        indicator.Left = area.Right - 260;
        indicator.Top = area.Top + 10;
        indicator.MouseLeftButtonDown += delegate
        {
            PrivacyOff();
        };
        pet.MouseLeftButtonDown += delegate
        {
            if (quitting)
            {
                Finish();
                return;
            }

            if (art.pose == "dead")
                return;
            Grab(Cursor(), Now);
            pet.CaptureMouse();
        };
        pet.MouseMove += delegate
        {
            if (!pet.IsMouseCaptured || quitting)
                return;
            MoveGrab(Cursor(), Now);
        };
        pet.MouseLeftButtonUp += delegate
        {
            if (!pet.IsMouseCaptured)
                return;
            bool moved = dragging;
            var pointer = Cursor();
            bool binHit = s.bin && moved && PointerInBin();
            bool machineHit = s.bin && moved && !art.cube && (Device == 1 || Device == 2) && new Rect(binWindow.Left, binWindow.Top, basket.Width, basket.Height).Contains(pointer);
            int gateHit = s.bin && moved && Device == 4 ? GateHit(pointer) : -1;
            dragging = false;
            pet.ReleaseMouseCapture();
            Touch();
            if (moved)
            {
                if (binHit)
                    EnterBin();
                else if (machineHit)
                    LoadDevice(Now);
                else if (gateHit >= 0)
                {
                    spin = Clamp(speed.X * .4, -720, 720);
                    Warp(gateHit, Now);
                }
                else
                    Release(Now);
            }
            else
            {
                if (art.cube)
                {
                    Crack();
                    return;
                }

                if (preserveSentence)
                {
                    preserveSentence = false;
                    Interrupt();
                }

                taps = Now - lastClick < 1.6 ? taps + 1 : 1;
                lastClick = Now;
                if (taps >= 2)
                    Anger(5);
                if (woke || taps >= 5 || interruptions >= 3)
                {
                    interruptions = taps = 0;
                    Finger();
                }
                else
                    React(taps >= 3 ? "rage" : "laugh");
            }
        };
        pet.LostMouseCapture += delegate
        {
            if (dragging)
            {
                dragging = false;
                art.lean = 0;
                nearBin = 0;
                Pose("", 0);
                Limit();
            }
        };
        pet.MouseWheel += (o, e) => Resize(s.size + Math.Sign(e.Delta) * ((Keyboard.Modifiers & ModifierKeys.Control) != 0 ? 19 : 16));
        pet.MouseRightButtonUp += delegate
        {
            if (quitting)
                Finish();
            else
                Menu();
        };
        if (!test || timed)
        {
            tray = new F.NotifyIcon
            {
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(exe),
                Text = Product,
                Visible = true
            };
            var m = tray.ContextMenuStrip = new F.ContextMenuStrip();
            m.Items.Add("Otvoriť " + Product, null, delegate
            {
                Open(0);
            });
            m.Items.Add("Prepnúť hlas", null, delegate
            {
                Mute();
            });
            m.Items.Add("Vypnúť snímanie a mikrofón", null, delegate
            {
                PrivacyOff();
            });
            m.Items.Add("Prekliknúť cez postavu", null, delegate
            {
                Pass();
            });
            m.Items.Add("Vrátiť doľava", null, delegate
            {
                if (pass)
                    Pass();
                pet.Left = area.Left + 12;
                pet.Top = area.Bottom - pet.Height;
                Touch();
            });
            m.Items.Add("Ukončiť / preskočiť", null, delegate
            {
                Exit();
            });
            tray.DoubleClick += delegate
            {
                Open(0);
            };
        }

        timer.Interval = TimeSpan.FromMilliseconds(42);
        timer.Tick += delegate
        {
            Tick();
        };
        timer.Start();
        slow.Interval = TimeSpan.FromSeconds(1);
        slow.Tick += delegate
        {
            Second();
        };
        slow.Start();
        Welcome();
        Save();
        if (test)
            Tests();
        else if (s.runs == 1 || s.versionSeen != Product)
        {
            s.versionSeen = Product;
            Open(0);
            Save();
        }
    }

    void Pass()
    {
        pass = !pass;
        SetWindowLong(handle, -20, pass ? GetWindowLong(handle, -20) | 32 : GetWindowLong(handle, -20) & ~32);
    }

    void Menu()
    {
        var target = GetForegroundWindow();
        var m = new ContextMenu();
        Action<string, Action> add = (a, f) =>
        {
            var item = new MenuItem
            {
                Header = a
            };
            item.Click += delegate
            {
                f();
            };
            m.Items.Add(item);
        };
        add(Product + "   ·   Rozhovor", () => Open(0));
        add("Upraviť postavu", () => Open(1));
        add(s.muted ? "Zapnúť hlas" : "Umlčať   Ctrl+Alt+M", Mute);
        add("Sadnúť na okno", () => SitOn(target));
        add("Preklikávanie • obnovíš v lište", Pass);
        var sizes = new MenuItem
        {
            Header = "Veľkosť"
        };
        foreach (int scale in new[]
        {
            25,
            50,
            75,
            100,
            150,
            200,
            300,
            400
        }

        )
        {
            var i = new MenuItem
            {
                Header = scale + " %"
            };
            i.Click += delegate
            {
                Resize((int)Math.Round(1.9 * scale));
            };
            sizes.Items.Add(i);
        }

        m.Items.Add(sizes);
        add("Hlášky podľa situácie", () => Open(9));
        add("Interakcie a kôš", () => Open(7));
        add("Diagnostika", () => Open(8));
        add("Vypnúť senzory", PrivacyOff);
        add("Ukončiť", Exit);
        m.PlacementTarget = pet;
        m.IsOpen = true;
    }

    Point Cursor()
    {
        var p = F.Cursor.Position;
        return new Point(p.X / dpi, p.Y / dpi);
    }

    void Limit()
    {
        var a = Area;
        pet.Left = Clamp(pet.Left, a.Left, a.Right - pet.Width);
        pet.Top = Clamp(pet.Top, a.Top, a.Bottom - pet.Height);
        s.x = pet.Left;
        s.y = pet.Top;
    }

    void Resize(int n)
    {
        if (quitting)
            return;
        if (inside || flying || BusyGame || art.pose == "dead")
            return;
        int old = s.size;
        s.size = (int)Clamp(n, 48, 760);
        if (s.size == old)
            return;
        Touch();
        shrinking = old > s.size;
        if (shrinking && !scaleDirty)
            Anger(10);
        scaleAt = Now + .24;
        scaleDirty = true;
    }

    void Touch()
    {
        ResetIdle();
        evading = false;
        lastTouch = Now;
        seat = IntPtr.Zero;
        nextMove = Now + 50;
        if (new[]
        {
            "sleep",
            "phone",
            "sit",
            "walk",
            "bored",
            "fall"
        }.Contains(art.pose))
            Pose("", 0);
    }

    void Pose(string p, double sec)
    {
        art.pose = p;
        art.age = Now;
        until = Now + sec;
    }

    void Tick()
    {
        double t = Now;
        AnimateDodge(t);
        Motion(t, Area);
        var p = Cursor();
        var a = Area;
        if (!test && clip == null && voiceEnd > 0 && t > voiceStart + .15)
            try
            {
                if ((int)voice.Status.RunningState == 1)
                    voiceEnd = 0;
                else if (t < voiceStart + 120)
                    voiceEnd = Math.Max(voiceEnd, t + .3);
            }
            catch
            {
            }

        TrackMotion(p, t);
        int delay = BusyGame || s.bin && Device == 4 || cup.IsVisible || basket.brewing ? 24 : dragging || flying || inside || evading || art.pose == "escape" || Math.Abs(s.size - pet.Height) > .1 ? 16 : art.pose != "" || t < voiceEnd || record != null ? 34 : 85;
        if (timer.Interval.TotalMilliseconds != delay)
            timer.Interval = TimeSpan.FromMilliseconds(delay);
        if (art.pose != "dead" && !art.cube && !flying && !inside && !dragging && !quitting && t > until && art.pose != "")
        {
            seat = IntPtr.Zero;
            Pose("", 0);
        }

        if (art.pose == "walk" && coffees == 0)
        {
            pet.Left += walkDir * 1.7;
            if (pet.Left <= a.Left || pet.Left + pet.Width >= a.Right)
                walkDir *= -1;
            Limit();
        }

        if (art.pose == "sit")
        {
            Box r;
            if (!IsWindow(seat) || IsIconic(seat) || !GetWindowRect(seat, out r))
            {
                seat = IntPtr.Zero;
                fallY = pet.Top;
                React("fall");
            }
            else
            {
                pet.Top = r.bottom / dpi - pet.Height * .82;
                pet.Left = (r.left * .28 + r.right * .72) / dpi - pet.Width / 2;
                Limit();
            }
        }

        if (art.pose == "fall")
        {
            pet.Top = Math.Min(a.Bottom - pet.Height, fallY + 900 * Math.Pow(t - art.age, 2));
            if (pet.Top >= a.Bottom - pet.Height)
                Pose("rage", 2);
        }

        double x = p.X - pet.Left - pet.Width / 2, y = p.Y - pet.Top - pet.Height * .4;
        double dist = Math.Sqrt(x * x + y * y);
        if (s.flee && Free && !pass && art.pose == "" && t < fearUntil && t > nextRun && dist < pet.Width + 115 && (previous - p).Length > 3)
            RunAway(t, x, a);
        if (Free && !evading && s.dodge && !pass && !quitting && !pet.IsMouseCaptured && art.pose == "" && dist < pet.Width * .62 && (previous - p).Length > 4 && t - lastDodge > 45 && rng.Next(100) < s.noise / 5)
        {
            lastDodge = t;
            StartDodge(t);
            Limit();
            React("dodge");
        }

        previous = p;
        art.dx = Clamp(x / 140, -1, 1);
        art.dy = Clamp(y / 140, -1, 1);
        art.t = t;
        art.silent = s.muted;
        art.talking = !s.muted && t < voiceEnd;
        art.InvalidateVisual();
        if (preview != null && preview.IsVisible)
        {
            preview.t = t;
            preview.CopyMotion(art);
            preview.pose = art.pose;
            preview.age = art.age;
            preview.mood = art.mood;
            preview.silent = art.silent;
            preview.talking = art.talking;
            preview.dx = art.dx;
            preview.dy = art.dy;
            preview.InvalidateVisual();
        }

        if (bubble.IsVisible)
        {
            if (t > bubbleEnd)
                bubble.Hide();
            else
            {
                bubble.Opacity = Clamp((bubbleEnd - t) * 4, 0, 1);
                bubble.Left = Clamp(pet.Left + (pet.Width - bubble.ActualWidth) / 2, a.Left, a.Right - bubble.ActualWidth);
                double top = pet.Top - bubble.ActualHeight;
                bubble.Top = top < a.Top ? Math.Min(a.Bottom - bubble.ActualHeight, pet.Top + pet.Height) : top;
            }
        }
    }

    void Sit()
    {
        SitOn(GetForegroundWindow());
    }

    void SitOn(IntPtr h)
    {
        Box r;
        if (h == IntPtr.Zero || h == handle || !GetWindowRect(h, out r) || r.right - r.left < 250 || r.bottom - r.top < 200)
            return;
        seat = h;
        React("sit");
    }

    void Second()
    {
        if (quitting)
            return;
        if (!test && Now > 1)
            WarmVoices();
        if (Now > 5 && AI && !prepared)
            Prepare();
        Input input = new Input
        {
            size = 8
        };
        GetLastInputInfo(ref input);
        uint idle = unchecked((uint)Environment.TickCount - input.time) / 1000;
        IdleSecond(idle);
        if (!Free)
        {
            Observe();
            return;
        }

        if (idle > 150)
        {
            if (!absent && Now > until && Now >= voiceEnd && !listening)
                Pose("sleep", 45);
            absent = true;
        }
        else if (absent && idle < 3)
        {
            absent = false;
            Touch();
            React("back");
        }

        if (idle < 5 && Now >= voiceEnd && !dragging && !pet.IsMouseCaptured && Now > until && Now > nextMove && s.freq > 0 && !listening)
        {
            nextMove = Now + 30 + (100 - s.freq) * 1.5 + rng.Next(25);
            if (Now - lastTouch > 100 && rng.Next(3) != 0)
                Pose(rng.Next(2) == 0 ? "phone" : "bored", 6);
            else if (s.move && !pass)
            {
                if (rng.Next(3) == 0)
                    Sit();
                else
                {
                    pet.Top = Area.Bottom - pet.Height;
                    walkDir = pet.Left < Area.Left + Area.Width / 2 ? 1 : -1;
                    React("walk");
                }
            }
        }

        Observe();
        if ((int)Now % 30 == 0)
            Save();
    }

    bool ending;
    void Exit()
    {
        if (quitting)
        {
            Finish();
            return;
        }

        ResetGame(true);
        orange.Hide();
        quitting = true;
        inside = flying = false;
        pet.Opacity = 1;
        pet.IsHitTestVisible = true;
        art.shrink = 1;
        art.green = art.spin = art.lean = 0;
        binWindow.Hide();
        if (sound != null)
            sound.Stop();
        evading = false;
        Limit();
        dragging = false;
        pet.ReleaseMouseCapture();
        if (pass)
            Pass();
        PrivacyOff();
        if (panel != null)
            panel.Hide();
        React("exit");
        var end = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(4.2)
        };
        end.Tick += delegate
        {
            end.Stop();
            Finish();
        };
        end.Start();
    }

    void Finish()
    {
        if (ending)
            return;
        ending = true;
        timer.Stop();
        slow.Stop();
        StopVoice();
        Save();
        if (tray != null)
            tray.Dispose();
        if (test && timed)
            File.WriteAllText("elapsed.txt", (Now - art.age).ToString());
        Application.Current.Shutdown();
    }
}