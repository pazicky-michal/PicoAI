using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Collections.Generic;

partial class Buddy
{
    double cycleAt, stageAt, wetUntil, smallUntil, meltAt, brewAt, lastDrink, rushEnd, nextGameSpeech, lastWarp = -10, nextFx, amokTo;
    int coffees, passes, skipGate = -1;
    bool iceFlight, escDown, crashing;
    Vector boost;
    readonly List<Window> streak = new List<Window>();
    double lastTrail;
    bool BusyGame
    {
        get
        {
            return basket != null && (basket.loaded || art.cube || coffees > 0 || crashing || passes > 0 && flying || Now < stageAt);
        }
    }

    bool Amok
    {
        get
        {
            return s.amok && (BusyGame || inside || Now < amokTo);
        }
    }

    void Incite(double hold = 2)
    {
        if (s.amok)
        {
            amokTo = Now + hold;
            s.anger = 100;
            lastAnger = Now;
            peakPending = false;
        }
    }

    void RestoreBody()
    {
        pet.IsHitTestVisible = true;
        pet.Opacity = 1;
        art.spin = art.lean = art.crush = 0;
        art.shrink = 1;
        art.green = 0;
    }

    void ResetGame(bool stop)
    {
        HideWheel();
        ++serial;
        if (stop)
        {
            StopVoice();
            bubble.Hide();
            if (sound != null)
                sound.Stop();
        }

        if (pet.IsMouseCaptured)
            pet.ReleaseMouseCapture();
        if (binWindow.IsMouseCaptured)
            binWindow.ReleaseMouseCapture();
        if (orange != null && orange.IsMouseCaptured)
            orange.ReleaseMouseCapture();
        art.deathClock = -1;
        if (stop)
            preserveSentence = false;
        dragging = inside = flying = iceFlight = crashing = false;
        if (cup != null)
        {
            cup.ReleaseMouseCapture();
            cup.Hide();
        }

        if (basket != null)
        {
            basket.loaded = basket.brewing = false;
            basket.guest = null;
            basket.cycle = 0;
            basket.progress = basket.shake = basket.open = 0;
            basket.InvalidateVisual();
        }

        art.blue = 0;
        art.cube = art.soaked = art.stare = art.help = art.pillow = art.drinking = art.blanket = art.amok = false;
        art.cracks = art.rush = passes = coffees = 0;
        skipGate = -1;
        wetUntil = smallUntil = stageAt = amokTo = nearBin = 0;
        lastWarp = -10;
        jumpTime = -10;
        foreach (var w in streak)
            w.Hide();
        RestoreBody();
        Pose("", 0);
        Limit();
        Touch();
        lockTo = 0;
        hardHits = 0;
    }

    void Approach()
    {
        if (Device > 2 || art.cube)
            return;
        double x = pet.Left + pet.Width / 2 - binWindow.Left - basket.Width / 2, y = pet.Top + pet.Height * .6 - binWindow.Top - basket.Height / 2;
        nearBin = Clamp(1 - Math.Sqrt(x * x + y * y) / 380, 0, 1);
        if (nearBin > .32 && binStage == 0)
        {
            binStage = 1;
            Incite();
            Pose("panic", 12);
            EventTalk(Device == 1 ? "washNear" : "freezeNear", 7);
        }
    }

    bool AtMachine()
    {
        double x = pet.Left + pet.Width * .5 - binWindow.Left - basket.Width * .5;
        double y = pet.Top + pet.Height * .55 - binWindow.Top - basket.Height * .52;
        return Math.Abs(x) < basket.Width * .44 + Math.Min(35, pet.Width * .21) && Math.Abs(y) < basket.Height * .43 + Math.Min(45, pet.Height * .22);
    }

    void LoadDevice(double t)
    {
        if (Device != 1 && Device != 2)
            return;
        ResetGame(false);
        Incite();
        basket.loaded = true;
        cycleAt = t;
        nextGameSpeech = t + 2;
        pet.Opacity = 0;
        pet.IsHitTestVisible = false;
        var mini = basket.guest = new Art
        {
            s = s,
            Width = 100,
            Height = 120,
            pose = "panic"
        };
        try
        {
            mini.Load(s.file);
        }
        catch
        {
        }

        mini.Measure(new Size(100, 120));
        mini.Arrange(new Rect(0, 0, 100, 120));
        Sound("metal");
        if (Device == 1)
        {
            EventTalk("washNear", 7);
            if (!test)
                ShowWheel(true);
        }
        else
            EventTalk("freezeIn", 7);
    }

    void StartWash(int n, double t)
    {
        if (!basket.loaded || Device != 1)
            return;
        basket.cycle = n;
        cycleAt = t;
        nextGameSpeech = t + 2.35;
        nextFx = t + 1;
        Sound("wash");
        EventTalk("wash", 8);
    }

    void Eject(double t)
    {
        int level = basket.cycle;
        basket.loaded = false;
        basket.cycle = 0;
        basket.guest = null;
        basket.shake = 0;
        basket.progress = 0;
        basket.open = 1;
        RestoreBody();
        pet.Left = binWindow.Left + 69 - pet.Width / 2;
        pet.Top = binWindow.Top + 132 - pet.Height;
        Limit();
        Incite();
        stageAt = t + .8;
        boost = new Vector(pet.Left > Area.Left + Area.Width * .5 ? -1 : 1, 0);
        if (Device == 1)
        {
            art.soaked = true;
            art.sock = rng.Next(2) == 0;
            wetUntil = t + 7;
            smallUntil = level == 3 ? t + 12 : 0;
            Pose("dizzy", 3.7);
            trip = false;
            EventTalk(level == 3 ? "washSmall" : "washOut", 8);
        }
        else
        {
            art.cube = true;
            art.cracks = 0;
            art.blue = 1;
            meltAt = t + 26;
            nextGameSpeech = t + 3;
            Pose("ice", 30);
            EventTalk("ice", 8);
        }

        Sound("pop");
    }

    void Crack()
    {
        if (++art.cracks >= 5)
            BreakIce(Now);
        else
            Sound("glass");
    }

    void BreakIce(double t)
    {
        art.cube = iceFlight = flying = false;
        art.cracks = 0;
        art.spin = art.blue = art.lean = 0;
        art.blanket = true;
        stageAt = t + .8;
        boost = new Vector(0, 0);
        Sound("glass");
        Pose("thaw", 4);
        Incite(4);
        EventTalk("thaw", 8);
    }

    void Slide(double dt, Rect a)
    {
        double x = pet.Left + dt * speed.X, y = pet.Top + dt * speed.Y;
        if (x < a.Left || x > a.Right - pet.Width)
        {
            speed.X *= -.91;
            spin *= -.84;
            Sound("glass");
        }

        if (y < a.Top || y > a.Bottom - pet.Height)
        {
            speed.Y *= -.91;
            spin *= -.84;
            Sound("glass");
        }

        pet.Left = Clamp(x, a.Left, a.Right - pet.Width);
        pet.Top = Clamp(y, a.Top, a.Bottom - pet.Height);
        art.spin += spin * dt;
        speed *= Math.Exp(-dt * .75);
        spin *= Math.Exp(-dt * .65);
        if (speed.Length < 24)
        {
            iceFlight = false;
            art.spin = 0;
            Limit();
        }
    }

    void Brew()
    {
        if (basket.brewing || cup.IsVisible)
            return;
        Touch();
        basket.brewing = true;
        brewAt = Now;
        Sound("pour");
    }

    void PlaceCup()
    {
        var a = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)(binWindow.Left * dpi), (int)(binWindow.Top * dpi))).WorkingArea;
        cup.Left = binWindow.Left - 75 < a.Left / dpi ? binWindow.Left + 122 : binWindow.Left - 74;
        cup.Top = binWindow.Top + 75;
        if (!test)
            cup.Show();
    }

    void Drink(double t)
    {
        cup.Hide();
        basket.brewing = false;
        if (coffees >= 5)
            return;
        Touch();
        RestoreBody();
        art.pillow = crashing = flying = false;
        coffees++;
        art.rush = coffees;
        lastDrink = t;
        rushEnd = t + (coffees == 5 ? 15 : 38);
        nextGameSpeech = t + 4;
        boost = new Vector(1, -.65);
        art.drinking = true;
        Incite();
        Pose("drink", 1.3);
        Sound("pour");
        EventTalk(coffees == 1 ? "sip" : coffees < 4 ? "buzz" : coffees == 4 ? "crazy" : "power", 8);
    }

    void Coffee(double t, double dt, Rect a)
    {
        if (basket.brewing && t - brewAt > 1)
        {
            basket.brewing = false;
            PlaceCup();
            Sound("mode");
        }

        if (crashing)
        {
            pet.Top = Math.Min(a.Bottom - pet.Height, pet.Top + dt * 1400);
            if (pet.Top >= a.Bottom - pet.Height)
            {
                crashing = false;
                art.pillow = true;
                Pose("sleep", 9);
                EventTalk("nap", 7);
                Limit();
            }

            return;
        }

        if (coffees == 0)
            return;
        if (t >= rushEnd)
        {
            crashing = coffees == 5;
            coffees = art.rush = 0;
            art.spin = 0;
            art.drinking = false;
            if (crashing)
            {
                Pose("fallCoffee", 1.5);
                Sound("bang");
            }
            else
                Pose("", 0);
            return;
        }

        if (t - lastDrink < 1.1 || dragging || flying || pet.IsMouseCaptured)
            return;
        art.drinking = false;
        if (art.pose == "drink" || art.pose == "")
            Pose(coffees >= 4 ? "laugh" : "walk", rushEnd - t);
        double rate = new[]
        {
            0,
            88,
            215,
            335,
            570,
            945
        }[coffees];
        double x = pet.Left + boost.X * dt * rate, y = pet.Top + boost.Y * dt * rate;
        if (x < a.Left || x > a.Right - pet.Width)
            boost.X *= -1;
        if (coffees < 4)
            y = Math.Min(a.Bottom - pet.Height, pet.Top + dt * 500);
        else if (y < a.Top || y > a.Bottom - pet.Height)
            boost.Y *= -1;
        pet.Left = Clamp(x, a.Left, a.Right - pet.Width);
        pet.Top = Clamp(y, a.Top, a.Bottom - pet.Height);
        if (coffees >= 4)
            art.spin = 360 * Clamp(((t - lastDrink) % 2 - .85) * 1.7, 0, 1);
        if (coffees == 5 && t - lastTrail > .045 && !test)
        {
            lastTrail = t;
            if (streak.Count < 9)
            {
                var w = Layer(false);
                w.Content = new System.Windows.Shapes.Ellipse
                {
                    Width = 28,
                    Height = 28,
                    Fill = Art.B(new[] { "#FF5483", "#AB74FF", "#47FFED" }[streak.Count % 3])
                };
                streak.Add(w);
            }

            var dot = streak[0];
            streak.RemoveAt(0);
            streak.Add(dot);
            dot.Left = pet.Left + pet.Width * .5 - 14;
            dot.Top = pet.Top + pet.Height * .52 - 14;
            dot.Show();
            dot.BeginAnimation(Window.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(.85, 0, TimeSpan.FromSeconds(.35)));
        }

        if (coffees >= 2 && t >= nextGameSpeech && Now >= voiceEnd)
        {
            nextGameSpeech = t + 5;
            EventTalk(coffees == 5 ? "power" : coffees == 4 ? "crazy" : "buzz", 6);
        }
    }

    Point GateCenter(int id)
    {
        var w = id == 4 ? binWindow : orange;
        return new Point(w.Left + s.portalSize * .5, w.Top + s.portalSize * .58);
    }

    int GateHit(Point center)
    {
        if (Device != 4 || !s.bin)
            return -1;
        for (int k = 4; k <= 5; k++)
            if ((center - GateCenter(k)).Length < s.portalSize * .44 + Math.Min(pet.Width * .39, 120))
                return k;
        return -1;
    }

    void Warp(int inlet, double t)
    {
        int outlet = 9 - inlet;
        double radians = s.directions[outlet] * Math.PI / 180;
        double magnitude = speed.Length;
        if (magnitude < 1)
            magnitude = 350;
        var direction = new Vector(Math.Cos(radians), Math.Sin(radians));
        speed = direction * magnitude;
        var target = GateCenter(outlet) + direction * (s.portalSize * .32);
        pet.Left = target.X - pet.Width * .5;
        pet.Top = target.Y - pet.Height * .5;
        Limit();
        skipGate = outlet;
        lastWarp = t;
        flying = true;
        passes++;
        Incite();
        art.stare = passes >= 20;
        art.help = passes >= 10 && !art.stare;
        Pose(art.stare ? "phone" : art.help ? "portal" : passes >= 3 ? "loop" : "fly", 30);
        if (passes == 1 || passes == 3 || passes == 10 || passes == 20)
            EventTalk(passes == 1 ? "warp" : passes == 3 ? "loop" : passes == 10 ? "help" : "resign", 8);
        if (t > nextFx)
        {
            Sound("warp");
            nextFx = t + .32;
        }
    }

    bool FlightDevice(double dt)
    {
        if (!s.bin || Device == 0 || Device == 3)
            return false;
        if (Device <= 2 && AtMachine())
        {
            LoadDevice(Now);
            return true;
        }

        if (Device != 4)
            return false;
        var p = new Point(pet.Left + pet.Width * .5, pet.Top + pet.Height * .5);
        int count = Math.Max(1, (int)Math.Ceiling(speed.Length * dt / 24));
        for (int i = 0; i <= count; i++)
        {
            int inlet = GateHit(p + speed * (dt * i / count));
            if (inlet < 0)
            {
                skipGate = -1;
                continue;
            }

            if (inlet == skipGate || skipGate >= 0 && Now - lastWarp < .095)
                continue;
            Warp(inlet, Now);
            return true;
        }

        return false;
    }

    void DeviceTick(double t, double dt, Rect a)
    {
        if (Down(27))
        {
            if (!escDown && (BusyGame || dragging || flying || inside || wheel != null || art.soaked || art.shrink < 1 || art.blanket || art.pillow || cup.IsVisible || basket.brewing || art.pose == "dead"))
                ResetGame(true);
            escDown = true;
        }
        else
            escDown = false;
        if (wheel != null && t - wheelAt > 12 && !basket.loaded)
            HideWheel();
        if (!s.bin)
            return;
        if (Device == 0)
        {
            UpdateBin(t, dt);
            return;
        }

        basket.t = t;
        basket.lit = dragging;
        basket.open += ((!basket.loaded && (dragging && nearBin > .15 || t < stageAt) ? 1 : 0) - basket.open) * Math.Min(1, dt * 10);
        if (basket.loaded)
        {
            double u = t - cycleAt;
            bool wash = Device == 1;
            pet.Left = binWindow.Left + 69 - pet.Width / 2;
            pet.Top = binWindow.Top + 80 - pet.Height / 2;
            double duration = wash ? basket.cycle * 5 : 5;
            basket.progress = duration == 0 ? 0 : Clamp(u / duration, 0, 1);
            var guest = basket.guest;
            guest.t = t;
            guest.dx = art.dx;
            guest.dy = art.dy;
            guest.talking = art.talking;
            guest.amok = s.amok;
            guest.blue = wash ? 0 : basket.progress;
            guest.InvalidateVisual();
            guest.UpdateLayout();
            if (wash && basket.cycle == 3)
            {
                basket.shake = Math.Sin(t * 68) * 5;
                if (!binWindow.IsMouseCaptured)
                {
                    binWindow.Left += Math.Cos(t * 4) * dt * 55;
                    KeepDevice(binWindow, 1);
                }
            }

            if (duration > 0 && u >= duration)
                Eject(t);
            else if (duration > 0 && t > nextGameSpeech && t > voiceEnd)
            {
                EventTalk(wash ? "wash" : "freezeIn", 7);
                nextGameSpeech = t + 2.7;
            }

            if (wash && basket.cycle > 0 && t > nextFx)
            {
                Sound("wash");
                nextFx = t + 1.6;
            }
        }

        if (t < stageAt && !dragging && !basket.loaded)
        {
            double k = 1 - (stageAt - t) / .8;
            pet.Left += boost.X * dt * 185;
            pet.Top -= dt * 410 * Math.Cos(Math.PI * k);
            Limit();
        }

        art.soaked = t < wetUntil;
        art.shrink = t < smallUntil ? .5 + .5 * Clamp(t - smallUntil + 1, 0, 1) : 1;
        if (art.cube)
        {
            if (iceFlight)
                Slide(dt, a);
            if (t >= meltAt && !dragging)
                BreakIce(t);
            else if (t > nextGameSpeech && t > voiceEnd)
            {
                EventTalk("ice", 6);
                nextGameSpeech = t + 5;
            }
        }

        art.blanket = art.pose == "thaw";
        art.pillow = art.pose == "sleep" && art.pillow;
        if (Device == 3)
            Coffee(t, dt, a);
        if (Device == 4)
        {
            otherGate.t = t;
            otherGate.InvalidateVisual();
        }

        basket.InvalidateVisual();
    }
}