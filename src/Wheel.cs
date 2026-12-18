using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;
using System.Runtime.InteropServices;

partial class Settings
{
    public int appliance, portalSize = 115;
    public double[] deviceX =
    {
        -99999,
        -99999,
        -99999,
        -99999,
        -99999,
        -99999
    }, deviceY = new double[6], directions =
    {
        0,
        0,
        0,
        0,
        -90,
        90
    };
    public bool autoTalk = true, contextTalk = true, amok = true;
    public int seconds = 10, swear = 100, irritation = 60;
}

partial class Buddy
{
    Window wheel, orange, cup;
    Basket otherGate, cupArt;
    bool binMoved, cupHeld;
    double wheelAt, changeAt = -5;
    static readonly string[] deviceNames =
    {
        "Kôš",
        "Práčka",
        "Mraznička",
        "Kávovar",
        "Portály"
    };
    int Device
    {
        get
        {
            return s.appliance;
        }
    }

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);
    bool Down(int key)
    {
        return !test && GetAsyncKeyState(key) < 0;
    }

    void MakeTools()
    {
        s.appliance = (int)Clamp(Device, 0, 4);
        if (s.deviceX[0] < -90000)
        {
            s.deviceX[0] = binWindow.Left;
            s.deviceY[0] = binWindow.Top;
        }

        orange = Layer(true);
        orange.Background = null;
        otherGate = new Basket
        {
            mode = 5
        };
        orange.Content = otherGate;
        cup = Layer(true);
        cup.Background = null;
        cupArt = new Basket
        {
            mode = 6,
            Width = 75,
            Height = 88
        };
        cup.Content = cupArt;
        Point anchor2 = new Point(), from = new Point();
        bool moved = false;
        orange.MouseLeftButtonDown += delegate
        {
            anchor2 = Cursor();
            from = new Point(orange.Left, orange.Top);
            moved = false;
            orange.CaptureMouse();
        };
        orange.MouseMove += delegate
        {
            if (!orange.IsMouseCaptured)
                return;
            var diff = Cursor() - anchor2;
            if (diff.Length > 4)
                moved = true;
            if (moved)
            {
                orange.Left = from.X + diff.X;
                orange.Top = from.Y + diff.Y;
            }
        };
        orange.MouseLeftButtonUp += delegate
        {
            orange.ReleaseMouseCapture();
            KeepDevice(orange, 5);
            if (!moved)
                ShowWheel(false);
            Save();
        };
        orange.MouseWheel += (o, e) => RotateGate(5, e.Delta);
        binWindow.MouseWheel += (o, e) =>
        {
            if (Device == 4)
                RotateGate(4, e.Delta);
        };
        orange.MouseRightButtonUp += delegate
        {
            RotateGate(5, 1);
        };
        cup.MouseLeftButtonDown += delegate
        {
            cupHeld = true;
            cup.CaptureMouse();
        };
        cup.MouseMove += delegate
        {
            if (cupHeld)
            {
                Point p = Cursor();
                cup.Left = p.X - 37;
                cup.Top = p.Y - 44;
            }
        };
        cup.MouseLeftButtonUp += delegate
        {
            cupHeld = false;
            cup.ReleaseMouseCapture();
            if (new Rect(pet.Left, pet.Top, pet.Width, pet.Height).Contains(Cursor()))
                Drink(Now);
            else
                PlaceCup();
        };
        cup.LostMouseCapture += delegate
        {
            cupHeld = false;
        };
        ApplyDevice();
    }

    void RotateGate(int i, int delta)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
        {
            s.portalSize = (int)Clamp(s.portalSize + Math.Sign(delta) * 10, 75, 240);
            ApplyDevice();
        }
        else
        {
            s.directions[i] = (s.directions[i] + Math.Sign(delta) * 15 + 360) % 360;
            basket.angle = s.directions[4];
            otherGate.angle = s.directions[5];
        }

        Save();
    }

    void KeepDevice(Window w, int i)
    {
        var a = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)((w.Left + 40) * dpi), (int)((w.Top + 45) * dpi))).WorkingArea;
        var shape = (Basket)w.Content;
        s.deviceX[i] = w.Left = Clamp(w.Left, a.Left / dpi, a.Right / dpi - shape.Width);
        s.deviceY[i] = w.Top = Clamp(w.Top, a.Top / dpi, a.Bottom / dpi - shape.Height);
        if (i == 0)
        {
            s.binX = w.Left;
            s.binY = w.Top;
        }
    }

    void PlaceDevice(Window w, int i)
    {
        var a = SystemParameters.WorkArea;
        var shape = (Basket)w.Content;
        shape.mode = i;
        shape.Width = i >= 4 ? s.portalSize : i == 0 ? 104 : 139;
        shape.Height = i >= 4 ? s.portalSize * 1.16 : i == 0 ? 128 : 171;
        shape.angle = s.directions[i];
        shape.lit = false;
        shape.open = 0;
        shape.shake = 0;
        shape.fist = false;
        w.Left = s.deviceX[i] < -90000 ? (i == 5 ? a.Left + a.Width * .3 : a.Right - shape.Width - 18) : s.deviceX[i];
        w.Top = s.deviceX[i] < -90000 ? (i == 5 ? a.Top + 15 : a.Bottom - shape.Height - 5) : s.deviceY[i];
        KeepDevice(w, i);
        shape.InvalidateVisual();
    }

    void ApplyDevice()
    {
        PlaceDevice(binWindow, Device);
        if (Device == 4 && s.bin)
        {
            PlaceDevice(orange, 5);
            if (!test)
                orange.Show();
        }
        else
            orange.Hide();
        if (!s.bin)
            binWindow.Hide();
        else if (!test)
            binWindow.Show();
        basket.ToolTip = Device == 3 ? "Zelené tlačidlo alebo šálka • pripraviť kávu. Okraj • menu" : Device == 4 ? "Koliesko • otočiť. Ctrl + koliesko • veľkosť. Klik • menu" : "Klik • výber predmetu. Ťah • presun.";
    }

    void Switch(int id)
    {
        if (id < 0 || id > 4)
            return;
        KeepDevice(binWindow, Device);
        ResetGame(true);
        s.appliance = id;
        s.bin = true;
        ApplyDevice();
        changeAt = Now;
        basket.RenderTransformOrigin = new Point(.5, .5);
        var scale = new ScaleTransform(.12, .12);
        basket.RenderTransform = scale;
        var anim = new DoubleAnimation(.12, 1, TimeSpan.FromSeconds(.42))
        {
            EasingFunction = new BackEase
            {
                EasingMode = EasingMode.EaseOut
            }
        };
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        Sound("mode");
        Save();
    }

    void HideWheel()
    {
        if (wheel != null)
        {
            wheel.Close();
            wheel = null;
        }
    }

    void ShowWheel(bool programs)
    {
        HideWheel();
        Touch();
        wheelAt = Now;
        wheel = Layer(true);
        wheel.Background = null;
        var canvas = new Canvas
        {
            Width = 336,
            Height = 336
        };
        wheel.Content = canvas;
        var a = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)((binWindow.Left + 40) * dpi), (int)((binWindow.Top + 45) * dpi))).WorkingArea;
        wheel.Left = Clamp(binWindow.Left - 105, a.Left / dpi, a.Right / dpi - 336);
        wheel.Top = Clamp(binWindow.Top - 115, a.Top / dpi, a.Bottom / dpi - 336);
        var ring = new Border
        {
            Width = 332,
            Height = 332,
            CornerRadius = new CornerRadius(166),
            Background = Art.B("#F2161426"),
            BorderBrush = Art.B("#7954C7"),
            BorderThickness = new Thickness(2)
        };
        canvas.Children.Add(ring);
        var label = Label(programs ? "Program" : deviceNames[Device], 14);
        label.Width = 118;
        label.TextAlignment = TextAlignment.Center;
        Canvas.SetLeft(label, 107);
        Canvas.SetTop(label, 138);
        canvas.Children.Add(label);
        var cancel = Btn(programs ? "Von" : "×", () =>
        {
            if (programs)
                ResetGame(true);
            else
                HideWheel();
        });
        cancel.Width = 56;
        Canvas.SetLeft(cancel, 138);
        Canvas.SetTop(cancel, 174);
        canvas.Children.Add(cancel);
        int n = programs ? 3 : 5;
        for (int k = 0; k < n; k++)
        {
            int id = k;
            double q = k * 2 * Math.PI / n - Math.PI / 2;
            string name = programs ? new[]
            {
                "Jemné",
                "Intenzívne",
                "Extrémne"
            }[id] : deviceNames[id];
            var row = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (programs)
                row.Children.Add(Label(((id + 1) * 5) + " s", 19, new[] { "#65F2BA", "#FFB645", "#FF668E" }[id]));
            else
                row.Children.Add(new Basket { Width = 39, Height = 46, mode = id, angle = -35 });
            var title = Label(name, 11);
            title.TextAlignment = TextAlignment.Center;
            title.Margin = new Thickness(0, 1, 0, 0);
            row.Children.Add(title);
            var transform = new ScaleTransform(1, 1);
            var circle = new Border
            {
                Width = 88,
                Height = 88,
                CornerRadius = new CornerRadius(44),
                Child = row,
                Background = Art.B(!programs && id == Device ? "#7641D9" : "#322D48"),
                BorderBrush = Art.B(!programs && id == Device ? "#6CFFDA" : "#6C5A93"),
                BorderThickness = new Thickness(2),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new Point(.5, .5),
                RenderTransform = transform
            };
            Action<double> size = x =>
            {
                var zoom = new DoubleAnimation(x, TimeSpan.FromMilliseconds(125));
                transform.BeginAnimation(ScaleTransform.ScaleXProperty, zoom);
                transform.BeginAnimation(ScaleTransform.ScaleYProperty, zoom);
            };
            circle.MouseEnter += delegate
            {
                label.Text = name;
                size(1.13);
            };
            circle.MouseLeave += delegate
            {
                size(1);
            };
            circle.MouseLeftButtonUp += delegate
            {
                HideWheel();
                if (programs)
                    StartWash(id + 1, Now);
                else
                    Switch(id);
            };
            Canvas.SetLeft(circle, 122 + 111 * Math.Cos(q));
            Canvas.SetTop(circle, 122 + 111 * Math.Sin(q));
            canvas.Children.Add(circle);
        }

        var grow = new ScaleTransform(.2, .2);
        canvas.RenderTransformOrigin = new Point(.5, .5);
        canvas.RenderTransform = grow;
        var pop = new DoubleAnimation(.2, 1, TimeSpan.FromSeconds(.26))
        {
            EasingFunction = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            }
        };
        grow.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        grow.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
        wheel.Show();
        Sound("mode");
        if (!programs && !BusyGame && art.pose != "dead")
            EventTalk("menu", 4);
    }

    void ObjectClick()
    {
        if (Device == 1 && basket.loaded && basket.cycle == 0)
        {
            ShowWheel(true);
            return;
        }

        var p = Mouse.GetPosition(basket);
        if (Device == 3 && p.X > 18 && p.X < 118 && p.Y > 22 && p.Y < 142)
        {
            Brew();
            return;
        }

        if (wheel != null)
            HideWheel();
        else
            ShowWheel(false);
    }

    void ModeSettings()
    {
        Add(Label("Predmety na ploche", 18));
        Note("Klik otvorí kruhovú ponuku. Ťahaním presuň predmet. Esc vyslobodí postavu. Pri práčke vyber čas po vložení. V kávovare klikni na šálku, potiahni ju na postavu. Okraj kávovaru otvorí menu.");
        var row = new WrapPanel();
        for (int i = 0; i < 5; i++)
        {
            int j = i;
            row.Children.Add(Btn(deviceNames[j], () =>
            {
                Switch(j);
                Tab(7);
            }, Device == i && s.bin));
        }

        Add(row);
        Note("Portály otočíš kolieskom. Šípka ukazuje smer výstupu. Ctrl + koliesko mení veľkosť. Ľad rozbiješ piatimi klikmi.");
        Range("Priemer portálov", s.portalSize, v =>
        {
            s.portalSize = v;
            if (Device == 4)
                ApplyDevice();
        }, 75, 240);
        Check("🔥 ABSOLÚTNY AMOK pri predmetoch", s.amok, x => s.amok = x);
        Add(Btn("Vyslobodiť avatara   ·   Esc", () => ResetGame(true)));
    }
}