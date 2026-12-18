using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

partial class Basket : FrameworkElement
{
    public double open, shake, t;
    public bool lit, fist;
    protected override void OnRender(DrawingContext d)
    {
        if (mode != 0)
        {
            DrawMachine(d);
            return;
        }

        d.PushTransform(new ScaleTransform(ActualWidth / 104, ActualHeight / 128));
        var outline = new Pen(Art.B(lit ? "#6CFFDA" : "#19152C"), 3);
        d.PushTransform(new TranslateTransform(5 + shake, 4));
        d.DrawEllipse(Art.B("#44000000"), null, new Point(45, 115), 39, 6);
        d.DrawGeometry(Art.B(lit ? "#674ACC" : "#38344F"), outline, Geometry.Parse("M9,47 L81,47 74,110 Q45,119 16,110Z"));
        for (int i = -1; i <= 1; i++)
            d.DrawRoundedRectangle(Art.B("#605B8B"), null, new Rect(41 + i * 17, 59, 8, 43), 4, 4);
        d.DrawEllipse(Art.B("#17132F"), outline, new Point(45, 48), 36, 7);
        if (fist)
        {
            d.PushTransform(new TranslateTransform(0, 5 * Math.Sin(t * 10)));
            d.DrawRoundedRectangle(Art.B("#AC82FF"), outline, new Rect(34, 12, 10, 26), 5, 5);
            d.DrawRoundedRectangle(Art.B("#AC82FF"), outline, new Rect(22, 28, 33, 22), 8, 8);
            d.Pop();
        }

        d.PushTransform(new RotateTransform(58 * open, 81, 46));
        d.DrawRoundedRectangle(Art.B("#8E75D8"), outline, new Rect(33, 29, 25, 11), 5, 5);
        d.DrawRoundedRectangle(Art.B("#BBA8FF"), outline, new Rect(5, 37, 80, 13), 6, 6);
        d.Pop();
        d.Pop();
        d.Pop();
    }
}

partial class Buddy
{
    Window binWindow;
    Basket basket;
    double nearBin, binTime, jumpTime = -10, binDuration;
    bool inside, shut;
    Point binAnchor, binOrigin;
    double effectUntil;
    SoundPlayer sound;
    void Sound(string kind)
    {
        if (clip != null && Now < voiceEnd)
            return;
        if (test || !s.sfx || s.muted || s.volume == 0)
            return;
        try
        {
            bool sad = kind == "sad", metal = kind == "metal";
            double length = sad ? 1.64 : metal ? .5 : .23;
            var m = new MemoryStream();
            using (var writer = new NAudio.Wave.WaveFileWriter(m, new NAudio.Wave.WaveFormat(22050, 16, 1)))
            {
                var notes = new[]
                {
                    392,
                    370,
                    330,
                    247
                };
                for (int i = 0; i < 22050 * length; i++)
                {
                    double t = i / 22050.0, u = sad ? t % .41 : t;
                    double f = sad ? notes[Math.Min(3, (int)(t / .41))] : metal ? 415 : kind == "step" ? 72 : 134;
                    if (kind == "warp")
                        f = 300 + t * 3500;
                    else if (kind == "glass")
                        f = 1550 - 900 * t;
                    else if (kind == "mode")
                        f = 690;
                    else if (kind == "wash")
                        f = 88 + 25 * Math.Sin(45 * t);
                    else if (kind == "pour")
                        f = 605 + Math.Cos(67 * t) * 320;
                    else if (kind == "pop")
                        f = 210 + t * 1760;
                    double v = Math.Sin(2 * Math.PI * f * u) + .37 * Math.Sin(2 * Math.PI * f * u * (metal ? 2.73 : 2));
                    writer.WriteSample((float)(v * .19 * Math.Exp(-u * (sad ? 6 : metal ? 11 : 21)) * s.volume / 100));
                }
            }

            if (sound != null)
            {
                sound.Stop();
                sound.Dispose();
            }

            sound = new SoundPlayer(new MemoryStream(m.ToArray()));
            sound.Play();
            effectUntil = Now + length + .16;
        }
        catch
        {
        }
    }

    void BuildBin()
    {
        binWindow = Layer(true);
        binWindow.Background = null;
        basket = new Basket
        {
            Width = 104,
            Height = 128
        };
        binWindow.Content = basket;
        var a = SystemParameters.WorkArea;
        binWindow.Left = s.binX < -90000 ? a.Right - 117 : s.binX;
        binWindow.Top = s.binX < -90000 ? a.Bottom - 130 : s.binY;
        BinLimit();
        binWindow.MouseLeftButtonDown += delegate
        {
            binMoved = false;
            binAnchor = Cursor();
            binOrigin = new Point(binWindow.Left, binWindow.Top);
            binWindow.CaptureMouse();
        };
        binWindow.MouseMove += delegate
        {
            if (!binWindow.IsMouseCaptured)
                return;
            if ((Cursor() - binAnchor).Length > 4)
                binMoved = true;
            if (!binMoved)
                return;
            var p = binOrigin + (Cursor() - binAnchor);
            binWindow.Left = p.X;
            binWindow.Top = p.Y;
        };
        binWindow.MouseLeftButtonUp += delegate
        {
            binWindow.ReleaseMouseCapture();
            KeepDevice(binWindow, Device);
            if (!binMoved)
                ObjectClick();
            Save();
        };
        binWindow.MouseRightButtonUp += delegate
        {
            if (Device == 4)
            {
                RotateGate(4, 1);
                return;
            }

            if (inside)
                Jump();
            Open(7);
        };
    }

    void BinLimit()
    {
        var a = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)((binWindow.Left + 52) * dpi), (int)((binWindow.Top + 64) * dpi))).WorkingArea;
        s.binX = binWindow.Left = Clamp(binWindow.Left, a.Left / dpi, a.Right / dpi - 104);
        s.binY = binWindow.Top = Clamp(binWindow.Top, a.Top / dpi, a.Bottom / dpi - 128);
    }

    bool OverBin()
    {
        double x = pet.Left + pet.Width / 2 - binWindow.Left - 49, y = pet.Top + pet.Height * .65 - binWindow.Top - 66;
        return Math.Abs(x) < 54 + Math.Min(58, pet.Width * .24) && Math.Abs(y) < 66 + Math.Min(65, pet.Height * .26) || (dragging && PointerInBin());
    }

    bool PointerInBin()
    {
        if (Device != 0)
            return false;
        var p = Cursor();
        return p.X >= binWindow.Left && p.X <= binWindow.Left + 102 && p.Y >= binWindow.Top + 16 && p.Y <= binWindow.Top + 128;
    }

    void BinDistance()
    {
        if (Device != 0)
        {
            if (s.bin)
                Approach();
            return;
        }

        if (!s.bin)
            return;
        double x = pet.Left + pet.Width * .5 - binWindow.Left - 49, y = pet.Top + pet.Height * .65 - binWindow.Top - 66;
        nearBin = Clamp(1 - Math.Sqrt(x * x + y * y) / 385, 0, 1);
        int stage = nearBin > .76 ? 3 : nearBin > .48 ? 2 : nearBin > .23 ? 1 : 0;
        if (stage > binStage && !shaken)
        {
            binStage = stage;
            Act("panic", stage == 1 ? "Počkaj, počkaj, kam ma nesieš?" : stage == 2 ? "Nie... NIE... NIEEEE!|NIE, DOPIČE, VEĎ JA SOM SI ROBIL SRANDU!" : "UŽ TI NEBUDEM NADÁVAŤ, PRISAHÁM!|PROSÍM, TY KOKOT, LEN NIE DO KOŠA!", 40, 7);
        }
    }

    void EnterBin()
    {
        inside = true;
        Incite();
        shut = false;
        binUsed.Clear();
        binCount = 0;
        nextComplaint = 1.28;
        binTime = Now;
        binDuration = 8.6 + rng.NextDouble() * 1.2;
        ++s.trash;
        Anger(40);
        nearBin = 0;
        flying = false;
        art.spin = 0;
        Act("panic", "NIEEEE!", 12, 8, "dropIn");
        Save();
    }

    void Jump()
    {
        inside = false;
        pet.Opacity = 1;
        pet.IsHitTestVisible = true;
        art.shrink = 1;
        pet.Left = binWindow.Left + 50 - pet.Width / 2;
        pet.Top = binWindow.Top + 82 - pet.Height;
        Limit();
        jumpTime = Now;
        Act("banana", "HA, SOM SPÄŤ, TY KOKOT!|Myslel si si, že sa ma zbavíš, ty jebnutý?|Aj v tom koši bolo viac inteligencie ako v tebe.|Prežil som, kurva!|Tak toto ti nezabudnem, ty hajzel.", 3.2, 8);
    }

    void UpdateBin(double t, double dt)
    {
        if (!s.bin)
            return;
        double u = t - binTime;
        bool open = inside ? u < .68 || u > binDuration - .36 : dragging && nearBin > .21;
        double target = open ? 1 : 0;
        if (inside)
        {
            pet.Left = binWindow.Left + 49 - pet.Width / 2;
            pet.Top = binWindow.Top + 43 - pet.Height * .5 - Math.Max(0, .64 - u) * 100;
            art.shrink = Clamp(1 - u * 1.52, 0, 1);
            if (u > .68 && !shut)
            {
                shut = true;
                pet.Opacity = 0;
                pet.IsHitTestVisible = false;
                Sound("metal");
            }

            if (s.binComplaints && u >= nextComplaint && u < binDuration - 1.4 && t >= voiceEnd && !transcribing)
            {
                Say(Complaint(), 8);
                nextComplaint = u + 2.0 + rng.NextDouble() * .28;
            }

            if (u > binDuration)
                Jump();
        }

        if (art.pose == "banana")
        {
            double v = Clamp((t - jumpTime) / .9, 0, 1);
            pet.Top = binWindow.Top + 82 - pet.Height - Math.Sin(v * Math.PI) * 145;
            pet.Left = binWindow.Left + 49 - pet.Width / 2 + (binWindow.Left > Area.Left + Area.Width * .5 ? -1 : 1) * v * (pet.Width * .5 + 63);
            Limit();
        }

        bool fist = inside && s.finger && u > 2.7 && u < 4.2;
        if (fist)
            target = .64;
        if (basket.lit != dragging || Math.Abs(target - basket.open) > .002 || inside || basket.fist != fist || basket.shake != 0)
        {
            basket.open += (target - basket.open) * Math.Min(1, dt * 15);
            basket.lit = dragging;
            basket.fist = fist;
            basket.t = t;
            basket.shake = inside && shut ? Math.Sin(t * 33) * 4 : 0;
            basket.InvalidateVisual();
        }
    }
}