using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Net.Http;
using NAudio.Wave;

partial class Buddy
{
    void Log(string msg)
    {
        File.AppendAllText("checks.txt", msg + Environment.NewLine);
    }

    void Verify(bool value, string label)
    {
        if (!value)
            throw new Exception(label);
        Log("OK  " + label);
    }

    async Task DeviceChecks()
    {
        var args = Environment.GetCommandLineArgs();
        var form = new System.Windows.Forms.Form
        {
            Text = "PiCo QA",
            Width = 640,
            Height = 370,
            ShowInTaskbar = false,
            BackColor = System.Drawing.Color.MidnightBlue
        };
        var label = new System.Windows.Forms.Label
        {
            Text = "CHECKLIST    3 / 5",
            Left = 40,
            Top = 80,
            Width = 570,
            Height = 110,
            Font = new System.Drawing.Font("Arial", 32),
            ForeColor = System.Drawing.Color.White
        };
        form.Controls.Add(label);
        form.Show();
        form.Refresh();
        var h = form.Handle;
        Frame frame = null;
        try
        {
            frame = await Task.Run(() => Capture(h));
            var b = await Task.Run(() => Capture(h));
            Verify(!Different(frame.grid, b.grid) && frame.jpg.Length > 1000, "PrintWindow JPEG + unchanged image");
            form.BackColor = System.Drawing.Color.DarkOrange;
            form.Refresh();
            var c = await Task.Run(() => Capture(h));
            Verify(Different(b.grid, c.grid), "changed image");
            string key, service;
            Verify(Identify(h, out key, out service) == "", "exclude PiCo process");
        }
        catch (Exception e)
        {
            Log("CAPTURE ERROR " + e.Message);
        }
        finally
        {
            form.Close();
            form.Dispose();
        }

        if (!args.Contains("--devices"))
            return;
        await PrepareClips();
        Log("Clips generated " + clips.Count);
        Log("Input devices " + WaveIn.DeviceCount + " / " + Permission());
        testingMic = true;
        StartMic(false);
        await Task.Delay(1700);
        Log("Mic " + (record != null && lastPacket > started ? "received PCM" : "NO SIGNAL DATA") + " " + micError + " peak " + maxLevel.ToString("0.00") + " %");
        StopInput();
        byte[] wav = null;
        try
        {
            dynamic token = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpObjectToken"));
            token.SetId(voices[s.voice]);
            voice.Voice = token;
            dynamic stream = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpMemoryStream"));
            stream.Format.Type = 18;
            voice.AudioOutputStream = stream;
            voice.Speak("Ahoj, toto je skúška slovenského hlasu. Dnes je pekný deň.", 0);
            byte[] pcm = (byte[])stream.GetData();
            var m = new MemoryStream();
            using (var writer = new WaveFileWriter(m, new WaveFormat(16000, 16, 1)))
                writer.Write(pcm, 0, pcm.Length);
            wav = m.ToArray();
            Verify(Peak(pcm) > 1 && wav.Length > 16000, "TTS " + s.voice + " bytes " + pcm.Length);
        }
        catch (Exception e)
        {
            Log("TTS ERROR " + e.Message);
        }

        if (wav != null)
            try
            {
                var text = await OfflineSpeech(wav, CancellationToken.None);
                Log("OFFLINE STT " + text);
                Verify(text.Contains("skúška") && text.Contains("hlas"), "offline Slovak transcription");
            }
            catch (Exception e)
            {
                Log("OFFLINE STT ERROR " + e.Message);
            }

        if (frame != null)
            try
            {
                privateVision = true;
                var visionText = await OfflineView(frame, CancellationToken.None);
                Log("OFFLINE VISION " + visionText);
                Verify(visionText.Length > 2, "vision output");
            }
            catch (Exception e)
            {
                Log("OFFLINE VISION ERROR " + e.Message);
            }
            finally
            {
                StopServer();
            }

        if (!args.Contains("--live"))
            return;
        try
        {
            var stored = json.Deserialize<Settings>(File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PiCoAI", "settings.json")));
            if (!stored.online || string.IsNullOrEmpty(stored.secret))
            {
                Log("no enabled key");
                return;
            }

            s.secret = stored.secret;
            if (frame != null)
                try
                {
                    string text = await Vision(frame, "QA", CancellationToken.None);
                    Log("Vision result " + text);
                }
                catch (Exception e)
                {
                    Log("VISION ERROR " + e.Message);
                }

            if (wav != null)
                try
                {
                    var f = new MultipartFormDataContent();
                    f.Add(new StringContent("whisper-1"), "model");
                    f.Add(new StringContent("sk"), "language");
                    f.Add(new ByteArrayContent(wav), "file", "voice.wav");
                    dynamic answer = await Post("audio/transcriptions", f, CancellationToken.None);
                    Log("STT result " + (string)answer["text"]);
                }
                catch (Exception e)
                {
                    Log("STT ERROR " + e.Message);
                }
        }
        finally
        {
            s.secret = "";
        }
    }

    void RunChecks()
    {
        s.bin = false;
        s.muted = false;
        s.anger = 0;
        Resize(190);
        for (int i = 0; i < 30; i++)
            AnimateSize(Now + 1, .04);
        Verify(Math.Abs(pet.Height - 190) < 1 && art.pose == "small", "smooth size + reaction");
        var a = Area;
        pet.Left = a.Left + 320;
        pet.Top = a.Top + 120;
        var start = new Point(pet.Left + 20, pet.Top + 20);
        Grab(start, 1);
        MoveGrab(new Point(start.X + 40, start.Y), 1.2);
        Verify(dragging && art.pose == "drag" && line.Text.Length > 0, "drag + local response");
        var left = pet.Left;
        Release(1.6);
        Verify(!flying && pet.Left == left, "slow release");
        Grab(start, 2);
        for (int i = 0; i < 7; i++)
            MoveGrab(new Point(start.X + (i % 2 == 0 ? 105 : -105), start.Y), 2.1 + i * .09);
        Log("turns=" + turns + " dizzy=" + shaken + " green=" + art.green + " held=" + dragging);
        Verify(shaken && art.green > .7, "shake");
        Release(3);
        Verify(art.pose == "dizzy", "dizziness");
        RunAway(3, 120, a);
        Verify(art.pose == "escape" && escapeEnd < pet.Left, "escape direction");
        Grab(start, 4);
        MoveGrab(new Point(start.X + 160, start.Y - 80), 4.06);
        Release(4.07);
        Verify(flying && speed.X > 0, "throw");
        pet.Left = a.Right - pet.Width - 1;
        Fly(.02, a);
        Verify(speed.X < 0 && wall && art.crush > 0, "wall bounce + squash");
        for (int i = 0; i < 250 && flying; i++)
            Fly(.016, a);
        Verify(!flying, "physics stops");
        hardHits = 2;
        crashTime = Now;
        flying = true;
        speed = new Vector(2000, 0);
        pet.Left = a.Right - pet.Width - 1;
        Fly(.02, a);
        Verify(art.pose == "dead", "fake death");
        voiceEnd = Now + 1;
        art.age = Now - 7;
        Motion(Now, a);
        Verify(art.pose == "dead" && voiceEnd > Now && art.deathClock <= 2.4, "speech continues during death");
        voiceEnd = 0;
        Motion(Now, a);
        Verify(art.pose == "dead" && art.deathClock < 3.45, "pause after voice");
        Motion(Now + 3.1, a);
        Verify(art.pose == "rise", "revival");
        s.bin = true;
        pet.Left = binWindow.Left + 50 - pet.Width / 2;
        pet.Top = binWindow.Top + 62 - pet.Height * .65;
        Verify(OverBin(), "bin collision");
        Release(Now);
        Verify(inside && s.trash == 1, "bin entry");
        var cries = new System.Collections.Generic.HashSet<string>();
        foreach (double offset in new[]
        {
            1.32,
            3.64,
            5.96
        }

        )
        {
            UpdateBin(binTime + offset, .04);
            cries.Add(line.Text);
        }

        Verify(binCount == 3 && cries.Count == 3, "3 unique complaints");
        UpdateBin(binTime + 3, .04);
        Verify(shut && basket.fist, "lid + gesture");
        UpdateBin(binTime + 10, .04);
        Verify(!inside && art.pose == "banana" && pet.Opacity == 1, "bin exit");
        s.anger = 0;
        amokTo = 0;
        peakPending = false;
        Pose("", 0);
        Jealous(Rival("ChatGPT — web"));
        Verify(art.pose == "jealous" && s.anger == 15, "jealousy");
        Jealous("");
        Verify(art.pose == "return", "jealous return");
        Chat("ty kokot");
        Verify(art.pose == "finger" && s.anger == 25, "insult + gesture");
        s.mode = furious;
        lockTo = 0;
        Chat("ahoj");
        Verify(line.Text.Contains("kokot"), "extreme chat");
        Chat("Buď ticho.");
        Verify(s.muted, "voice command mute");
        s.muted = false;
        Anger(90);
        Motion(Now, a);
        Verify(s.anger == 100 && art.pose == "peak", "anger cap + peak");
        s.anger = 45;
        lastAnger = Now - 7;
        Motion(Now, a);
        Verify(s.anger == 44, "anger decay");
        lockTo = until = commentAfter = 0;
        Pose("", 0);
        string msg = AppComment("Roblox");
        Comment(msg);
        Verify(contextLine == msg && commentExpiry > Now, "activity available for scheduled comment");
        int n = s.history.Count;
        Comment(msg);
        Verify(s.history.Count == n, "no unscheduled speech");
        s.kind = "Démon";
        art.green = 0;
        art.crush = art.spin = art.lean = 0;
        art.silent = false;
        foreach (string p in new[]
        {
            "dead",
            "finger",
            "jealous",
            "banana",
            "escape",
            "peak",
            "dizzy",
            "shake",
            "fly",
            "big",
            "impact",
            "panic",
            "rise",
            "small",
            "land"
        }

        )
        {
            Pose(p, 5);
            art.t = art.age + (p == "dead" ? 2 : 1.2);
            art.green = p == "dizzy" ? 1 : 0;
            art.heat = p == "peak" ? 100 : 0;
            art.InvalidateVisual();
            pet.UpdateLayout();
            Snap(art, "v3-" + p + ".png");
        }

        Save();
        var cfg = json.Deserialize<Settings>(File.ReadAllText(data));
        s.customLines["bin"] = "Pusť ma von, dopiče!\nHej, už {kos}-krát!";
        s.lineModes["bin"] = 2;
        binUsed.Clear();
        var c1 = Complaint();
        var c2 = Complaint();
        Verify(c1 != c2 && (c1 + c2).Contains("Hej, už 1-krát!") && (c1 + c2).Contains("Pusť ma von"), "own rotation and substitutions");
        s.customLines["name"] = "Volám sa {meno}!";
        s.lineModes["name"] = 2;
        lockTo = 0;
        React("name");
        Verify(line.Text == "Volám sa " + s.name + "!", "named situation");
        Save();
        var storedLines = json.Deserialize<Settings>(File.ReadAllText(data));
        Verify(storedLines.lineModes["bin"] == 2 && storedLines.customLines["bin"] == s.customLines["bin"], "line persistence");
        s.lineModes["name"] = 0;
        Verify(Own("name") == null, "automatic");
        s.lineModes["name"] = 1;
        var mixed = Enumerable.Range(0, 200).Count(i => Own("name") != null);
        Verify(mixed > 0 && mixed < 100, "mostly automatic mix");
        CheckFierce();
        VerifyRotation();
        CheckFour();
        Verify(cfg.trash == 1 && cfg.anger == 44 && cfg.mode == furious, "settings roundtrip");
    }
}
