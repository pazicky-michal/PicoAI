using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

partial class Buddy
{
    void Picture(string name)
    {
        basket.RenderTransform = Transform.Identity;
        basket.Measure(new Size(basket.Width, basket.Height));
        basket.Arrange(new Rect(0, 0, basket.Width, basket.Height));
        basket.InvalidateVisual();
        basket.UpdateLayout();
        Snap(basket, name + ".png");
        art.t = Now;
        art.InvalidateVisual();
        pet.UpdateLayout();
        Snap(art, name + "-avatar.png");
    }

    void CheckVoice()
    {
        dynamic original = voice;
        try
        {
            voice = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice"));
            dynamic stream = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpMemoryStream"));
            stream.Format.Type = 18;
            voice.AudioOutputStream = stream;
            s.muted = false;
            s.volume = 85;
            verifyVoice = true;
            s.mode = furious;
            s.vulgar = 100;
            s.spokenOrder["laugh"] = Enumerable.Range(0, repertoire["laugh"].Length).ToList();
            lockTo = voiceEnd = 0;
            taps = interruptions = 0;
            Pose("", 0);
            var priorText = line.Text;
            var mouse = System.Windows.Input.Mouse.PrimaryDevice;
            pet.RaiseEvent(new System.Windows.Input.MouseButtonEventArgs(mouse, 0, System.Windows.Input.MouseButton.Left)
                { RoutedEvent = UIElement.MouseLeftButtonDownEvent });
            pet.RaiseEvent(new System.Windows.Input.MouseButtonEventArgs(mouse, 1, System.Windows.Input.MouseButton.Left)
                { RoutedEvent = UIElement.MouseLeftButtonUpEvent });
            Verify(art.pose == "laugh" && line.Text != priorText && bubble.IsVisible, "WPF click after full exhaustion displays bubble");
            Verify(FierceClick && art.mood == "nasratý" && StrongWord.IsMatch(line.Text), "angry first click with profanity");
            Verify(voiceEnd > Now, "voice started");
            StartDeath();
            DeathTick(Now);
            Verify(art.pose == "dead" && speechDone < 0, "death leaves SAPI running");
            Verify((bool)voice.WaitUntilDone(10000), "SAPI finished");
            byte[] dataBytes = (byte[])stream.GetData();
            Verify(dataBytes.Length > 32000 && Peak(dataBytes) > 1, "voice PCM " + s.voice + " " + dataBytes.Length);
            voiceEnd = 0;
            DeathTick(Now);
            Verify(art.pose == "dead" && speechDone >= 0, "pause after voice");
        }
        finally
        {
            verifyVoice = false;
            voice = original;
            voiceEnd = 0;
            ResetGame(true);
        }
    }

    bool verifyVoice;
    void CheckFour()
    {
        CheckVoice();
        s.mode = furious;
        s.bin = true;
        s.autoTalk = true;
        s.muted = false;
        s.anger = 0;
        s.size = 190;
        s.customLines.Clear();
        s.lineModes.Clear();
        var a = Area;
        double time = Now;
        Switch(0);
        ShowWheel(false);
        wheel.UpdateLayout();
        var face = (Canvas)wheel.Content;
        face.RenderTransform = Transform.Identity;
        face.UpdateLayout();
        Snap(face, "wheel.png");
        Verify(face.Children.Count == 8, "5 menu choices, label and close");
        HideWheel();
        Switch(1);
        LoadDevice(time);
        ShowWheel(true);
        wheel.UpdateLayout();
        Verify(((Canvas)wheel.Content).Children.Count == 6, "3 wash controls");
        HideWheel();
        for (int i = 1; i <= 3; i++)
        {
            if (i > 1)
                LoadDevice(time);
            StartWash(i, time);
            DeviceTick(time + 2, .04, a);
            Picture("wash" + i);
            Verify(basket.loaded && basket.cycle == i && s.anger == 100, "program " + i + " + amok");
            DeviceTick(time + i * 5 - .05, .04, a);
            Verify(basket.loaded, "duration " + i * 5);
            DeviceTick(time + i * 5 + .05, .04, a);
            Verify(art.soaked && !basket.loaded && pet.IsHitTestVisible && art.shrink == (i == 3 ? .5 : 1), "wash exit " + i);
            DeviceTick(time + 30, .04, a);
            Verify(!art.soaked && art.shrink == 1, "dry and full size");
        }

        LoadDevice(time);
        Switch(2);
        Verify(!basket.loaded && pet.Opacity == 1 && basket.cycle == 0, "switch during wash");
        LoadDevice(time);
        DeviceTick(time + 2.5, .04, a);
        Picture("frost");
        Verify(basket.guest.blue > .45 && basket.guest.blue < .55, "half frozen");
        DeviceTick(time + 5.1, .04, a);
        Picture("cube");
        Verify(art.cube && !basket.loaded, "ice after five seconds");
        speed = new Vector(1300, 0);
        spin = 500;
        iceFlight = true;
        pet.Left = a.Right - pet.Width - 1;
        Slide(.025, a);
        Verify(speed.X < 0 && art.spin != 0, "ice bounce and spin");
        for (int n = 0; n < 4; n++)
            Crack();
        Verify(art.cube && art.cracks == 4, "four clicks");
        Crack();
        Verify(!art.cube && art.blanket, "fifth click");
        LoadDevice(time);
        DeviceTick(time + 5.1, .04, a);
        DeviceTick(time + 32, .04, a);
        Verify(!art.cube && art.blanket, "natural thaw");
        Switch(3);
        Brew();
        Picture("brew");
        Coffee(Now + 1.3, .04, a);
        Verify(!basket.brewing, "cup prepared");
        for (int i = 1; i <= 5; i++)
        {
            Drink(time);
            Verify(coffees == i && art.rush == i && art.drinking, "coffee " + i);
            Coffee(time + 1.25, .04, a);
            Picture("level" + i);
            Verify(!art.drinking && art.rush == i, "coffee motion " + i);
        }

        Coffee(time + 14.95, .04, a);
        Verify(coffees == 5, "caffeine before deadline");
        Coffee(time + 15.1, .04, a);
        pet.Top = a.Bottom - pet.Height;
        Coffee(time + 15.3, .04, a);
        Verify(coffees == 0 && art.pillow && art.pose == "sleep", "coffee crash and sleep");
        Switch(4);
        s.directions[5] = 90;
        speed = new Vector(300, 400);
        spin = 312;
        Warp(4, time);
        Verify(passes == 1 && Math.Abs(speed.Length - 500) < .001 && speed.Y > 499 && spin == 312, "gate speed direction rotation");
        for (int i = 2; i <= 20; i++)
        {
            Warp(4, time + i);
            if (i == 3)
                Verify(passes == 3, "third warp");
            if (i == 10)
            {
                Verify(art.help, "HELP after 10");
                Picture("help");
            }
        }

        Verify(art.stare && art.pose == "phone" && !art.help, "phone after 20");
        Picture("phone20");
        Grab(Cursor(), Now);
        Verify(passes == 0 && !flying && !art.help, "grab out");
        ResetGame(true);
        binWindow.Left = a.Left + a.Width * .52;
        binWindow.Top = a.Bottom - basket.Height;
        orange.Left = binWindow.Left;
        orange.Top = a.Top;
        speed = new Vector(0, 400);
        pet.Left = GateCenter(4).X - pet.Width / 2;
        pet.Top = GateCenter(4).Y - pet.Height / 2;
        Verify(FlightDevice(.02) && pet.Top < a.Top + a.Height / 2, "portal collision");
        for (int i = 0; i < 1200 && passes < 25; i++)
            Fly(.016, a);
        Verify(passes >= 25 && art.stare && flying, "continuous vertical portal flight through 25 passages");
        KeepDevice(binWindow, 4);
        KeepDevice(orange, 5);
        Save();
        var cfg = json.Deserialize<Settings>(File.ReadAllText(data));
        Verify(cfg.appliance == 4 && cfg.deviceX[5] == orange.Left, "saved mode and gates");
        Switch(0);
        Verify(!art.cube && !art.amok && !flying && pet.IsHitTestVisible && art.shrink == 1, "escape cleanup");
        foreach (var names in new[]
        {
            "washNear wash washSmall washOut",
            "freezeNear freezeIn ice thaw",
            "sip buzz crazy power nap",
            "warp loop help resign"
        }

        )
        {
            var unique = names.Split(' ').SelectMany(x => library[x]).Select(Canonical).Distinct().Count();
            Verify(unique >= 30, names + " " + unique + " unique");
        }

        var idle = idleKeys.SelectMany(x => library[x]).Select(Canonical).Distinct().Count();
        Verify(idle >= 150, "automatic repertoire " + idle);
        Verify(Stage(10) == "early" && Stage(30) == "middle" && Stage(60) == "late" && Stage(300) == "fero", "escalation");
        lockTo = until = voiceEnd = 0;
        ResetIdle();
        s.seconds = 10;
        s.muted = false;
        int count = s.history.Count;
        string before = line.Text;
        AdvanceIdle(9.8);
        Verify(line.Text == before, "no early comment");
        AdvanceIdle(.2);
        Verify(line.Text != before, "10 seconds");
        before = line.Text;
        voiceEnd = Now + 1;
        AdvanceIdle(10);
        voiceEnd = 0;
        Verify(line.Text == before, "no overlap");
        transcribing = true;
        AdvanceIdle(10);
        transcribing = false;
        Verify(line.Text == before, "wait during STT");
        double elapsed = activeSeconds;
        IdleSecond(25);
        Verify(elapsed == activeSeconds, "inactive pause");
        Touch();
        Verify(activeSeconds == 0, "interaction resets timer");
        for (int i = 0; i < 120; i++)
            TrackJoke("Téma číslo " + i);
        Verify(s.lastHundred.Count == 100 && Similar("Pusť ma von, ty kokot!", "Vytiahni ma von, kurva!"), "100 memory and related phrases");
        Tab(7);
        panel.UpdateLayout();
        Snap(panel, "options.png");
    }
}

