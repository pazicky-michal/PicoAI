using System;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.IO;
using System.Net.Http;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using NAudio.Wave;

partial class Buddy
{
    WaveInEvent record;
    MemoryStream audio;
    bool testingMic, heard, transcribing;
    double started, lastSound, voiceStart, echoUntil, level, maxLevel, lastPacket, retryAt;
    int loud, failures;
    string micError = "", micResult = "Test zatiaľ neprebehol", inputName = "", speechStatus = "", connection = "";
    CancellationTokenSource inputToken = new CancellationTokenSource();
    TextBlock diagnostics, micLabel, temperText;
    ProgressBar meter;
    static string Permission()
    {
        try
        {
            string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone";
            foreach (var hive in new[]
            {
                Registry.LocalMachine,
                Registry.CurrentUser
            }

            )
                foreach (string suffix in new[]
                {
                    "",
                    @"\NonPackaged"
                }

                )
                    using (var k = hive.OpenSubKey(path + suffix))
                    {
                        if (k != null && "Deny".Equals(k.GetValue("Value")))
                            return "Blokované nastavením Windows";
                    }
        }
        catch
        {
            return "Stav sa nedá načítať";
        }

        return "Bez zisteného zákazu • over testom";
    }

    void MicOptions()
    {
        Add(Label("Vstupné zariadenie", 17));
        var list = new ComboBox
        {
            Height = 34,
            Margin = new Thickness(0, 5, 0, 6)
        };
        list.Items.Add("Predvolený mikrofón Windows");
        int selected = 0;
        try
        {
            for (int i = 0; i < WaveIn.DeviceCount; i++)
            {
                string name = WaveIn.GetCapabilities(i).ProductName;
                list.Items.Add((i + 1) + "   " + name);
                if (name == s.micName && i == s.mic)
                    selected = i + 1;
            }
        }
        catch
        {
        }

        list.SelectedIndex = selected;
        list.SelectionChanged += delegate
        {
            StopInput();
            s.mic = list.SelectedIndex - 1;
            s.micName = s.mic < 0 ? "" : WaveIn.GetCapabilities(s.mic).ProductName;
            Save();
        };
        Add(list);
        Note("Povolenie mikrofónu   ·   " + Permission());
        micLabel = Label("", 14);
        Add(micLabel);
        meter = new ProgressBar
        {
            Maximum = 100,
            Height = 10,
            Foreground = Art.B("#69F1B7"),
            Background = Art.B(dark)
        };
        Add(meter);
        var r = Row();
        r.Children.Add(Btn("Test vstupu • 6 s", () =>
        {
            StopInput();
            testingMic = true;
            StartMic(false);
        }, true));
        r.Children.Add(Btn("Povolenia Windows", () =>
        {
            try
            {
                Process.Start("ms-settings:privacy-microphone");
            }
            catch
            {
                Status("Otvor Súkromie → Mikrofón vo Windows.");
            }
        }));
        r.Children.Add(Btn("Zastaviť", StopInput));
        Add(r);
        Check("Lokálny prepis Whisper • bez odosielania zvuku", s.offlineMic, x =>
        {
            StopInput();
            s.offlineMic = x;
            Tab(3);
        });
        if (Cloud || s.offlineMic)
            Add(Btn("Zapnúť nepretržité počúvanie", () =>
            {
                StopInput();
                StartMic(true);
            }));
        Note("Test je lokálny. Pri vypnutí Whisperu sa zvuk prepisuje cez OpenAI. Prepis sa odošle zvolenému modelu rozhovoru.");
        Check("Obnoviť počúvanie po výpadku", s.reconnect, x => s.reconnect = x);
        Check("Automatický koniec reči po tichu", s.vad, x => s.vad = x);
        Range("Prah reči v %", s.threshold, x => s.threshold = x, 1, 25);
    }

    void UpdateDevices()
    {
        if (record != null)
        {
            if (testingMic && Now - started >= 6)
            {
                EndMic(false);
                testingMic = false;
            }
            else if (Now - lastPacket > 3)
                Failure("Mikrofón nedodáva zvuk.");
        }

        if (listening && record == null && !transcribing && Now >= retryAt && Now > voiceEnd + .45 && !pending && !quitting)
            StartMic(true);
        if (Now < voiceEnd)
            echoUntil = Now + .5;
        if (meter != null && meter.IsVisible)
        {
            meter.Value = Math.Min(100, level * 2);
            string color = micError != "" ? "#FFC765" : Now < voiceEnd ? "#70BBFF" : transcribing || pending ? "#FFDB67" : record != null ? "#63F4B1" : "#FF7694";
            micLabel.Foreground = Art.B(color);
            micLabel.Text = "●  " + (micError != "" ? "Chyba pripojenia • " + micError : Now < voiceEnd ? "Rozprávam" : transcribing || pending ? "Premýšľam" : record != null ? (testingMic ? "Testujem" : heard ? "Počúvam • reč" : "Počúvam") : "Mikrofón vypnutý") + "\n" + inputName + "   " + (int)level + " %   •   " + micResult + "\n" + speechStatus;
        }

        if (diagnostics != null && diagnostics.IsVisible)
            diagnostics.Text = "Snímanie    " + (!watch ? "Vypnuté" : scanState) + "\nAktívne okno    " + active + "\nPosledná snímka    " + lastScan + "\nPosledná úspešná analýza    " + lastAnalysis + "\nAktivita    " + activity + "\nPožiadavky    " + changes + "    •    Preskočené zábery    " + filtered + "\nModel    " + (privateVision ? "SmolVLM • lokálne" : Local ? s.localModel : Cloud ? "OpenAI • gpt-4.1-mini" : "Bez modelu") + "\n" + connection + "\n" + (scanError == "" ? "" : ("Chyba    " + scanError));
        if (temperText != null && temperText.IsVisible)
            temperText.Text = "Nasratosť   " + s.anger + " / 100    •    " + Mood() + "\nChytenia   " + s.grabs + "     Hody   " + s.throws + "     Kôš   " + s.trash;
    }

    void Failure(string reason)
    {
        bool retry = listening && s.reconnect;
        listening = false;
        EndMic(false);
        testingMic = false;
        listening = retry;
        retryAt = Now + Math.Min(45, 3 * Math.Pow(2, Math.Min(4, failures++)));
        micError = reason + (retry ? " Skúsim znova o " + Math.Ceiling(retryAt - Now) + " s." : "");
        Status(micError);
        Indicator();
    }

    void StartMic(bool continuous)
    {
        if (!Cloud && !s.offlineMic && !testingMic)
        {
            Status("Na prepis zapni OpenAI. Vstup otestuješ v karte Hlas.");
            return;
        }

        if (record != null || quitting || transcribing)
            return;
        if (!continuous)
        {
            ++serial;
            StopVoice();
        }

        listening = continuous;
        micError = "";
        level = maxLevel = 0;
        heard = false;
        loud = 0;
        try
        {
            if (Permission().StartsWith("Blok"))
                throw new Exception("Windows blokuje prístup.");
            if (WaveIn.DeviceCount == 0)
                throw new Exception("Nenašiel som vstup.");
            if (s.mic >= 0 && (s.mic >= WaveIn.DeviceCount || WaveIn.GetCapabilities(s.mic).ProductName != s.micName))
                throw new Exception("Zvolený mikrofón je odpojený. Vyber iný.");
            inputName = s.mic < 0 ? "Predvolený vstup" : s.micName;
            audio = new MemoryStream();
            started = lastPacket = Now;
            var w = record = new WaveInEvent
            {
                DeviceNumber = s.mic,
                WaveFormat = new WaveFormat(16000, 16, 1),
                BufferMilliseconds = 50,
                NumberOfBuffers = 4
            };
            w.DataAvailable += (o, e) =>
            {
                var bytes = new byte[e.BytesRecorded];
                Buffer.BlockCopy(e.Buffer, 0, bytes, 0, bytes.Length);
                pet.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (record == w)
                        Packet(bytes);
                }));
            };
            w.RecordingStopped += (o, e) => pet.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (record == w)
                    Failure("Spojenie so vstupom sa prerušilo.");
            }));
            w.StartRecording();
            Indicator();
        }
        catch (Exception e)
        {
            Failure(e.Message);
        }
    }

    static double Peak(byte[] bytes)
    {
        int peak = 0;
        for (int i = 0; i + 1 < bytes.Length; i += 2)
            peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(bytes, i)));
        return peak / 327.68;
    }

    void Packet(byte[] b)
    {
        lastPacket = Now;
        level = Math.Max(Peak(b), level * .62);
        maxLevel = Math.Max(level, maxLevel);
        if (testingMic)
            return;
        if (Now < voiceEnd || Now < echoUntil || Now < effectUntil)
        {
            audio.SetLength(0);
            heard = false;
            loud = 0;
            return;
        }

        audio.Write(b, 0, b.Length);
        if (level >= s.threshold)
        {
            if (++loud >= 3)
            {
                heard = true;
                lastSound = Now;
            }
        }
        else
            loud = 0;
        if (listening && !heard && audio.Length > 20800)
        {
            var tail = audio.ToArray();
            audio.SetLength(0);
            audio.Write(tail, tail.Length - 11200, 11200);
        }

        if (audio.Length >= 800000 || listening && heard && s.vad && Now - lastSound > .8)
            EndMic(true);
    }

    void StopInput()
    {
        inputToken.Cancel();
        inputToken = new CancellationTokenSource();
        listening = false;
        transcribing = false;
        EndMic(false);
        testingMic = false;
        micError = "";
        failures = 0;
        Indicator();
    }

    async void EndMic(bool send)
    {
        var w = record;
        record = null;
        if (w == null)
            return;
        var format = w.WaveFormat;
        try
        {
            w.StopRecording();
            w.Dispose();
        }
        catch
        {
        }

        byte[] bytes = audio == null ? new byte[0] : audio.ToArray();
        if (audio != null)
            audio.Dispose();
        audio = null;
        level = 0;
        if (testingMic)
        {
            micResult = Now - lastPacket > 2 || lastPacket <= started ? "Bez dát" : maxLevel < .3 ? "Prichádza ticho" : "Špička " + maxLevel.ToString("0.0") + " %";
            testingMic = false;
        }

        Indicator();
        if (!send || !Cloud && !s.offlineMic || bytes.Length < 4000 || listening && !heard)
            return;
        var ct = inputToken.Token;
        transcribing = true;
        retryAt = Now + .6;
        Indicator();
        try
        {
            var ms = new MemoryStream();
            using (var writer = new WaveFileWriter(ms, format))
                writer.Write(bytes, 0, bytes.Length);
            if (s.offlineMic)
            {
                string local = await OfflineSpeech(ms.ToArray(), ct);
                if (!ct.IsCancellationRequested && !string.IsNullOrWhiteSpace(local) && !local.StartsWith("["))
                {
                    failures = 0;
                    Chat(local);
                }

                return;
            }

            var form = new MultipartFormDataContent();
            form.Add(new StringContent("whisper-1"), "model");
            form.Add(new StringContent("sk"), "language");
            form.Add(new ByteArrayContent(ms.ToArray()), "file", "voice.wav");
            dynamic result = await Post("audio/transcriptions", form, ct);
            if (ct.IsCancellationRequested)
                return;
            string text = (string)result["text"];
            failures = 0;
            if (!string.IsNullOrWhiteSpace(text))
                Chat(text);
        }
        catch (Exception e)
        {
            if (!ct.IsCancellationRequested)
                Failure("Prepis zlyhal. " + e.Message);
        }
        finally
        {
            if (!ct.IsCancellationRequested)
            {
                transcribing = false;
                Indicator();
            }
        }
    }
}