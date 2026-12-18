using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;

partial class Settings
{
    public bool offlineMic = true;
}

partial class Buddy
{
    bool privateVision;
    Process server;
    string endpoint, access;
    static object extractLock = new object ();
    static string Unpack(string id)
    {
        lock (extractLock)
        {
            var dir = Path.Combine(home, id + "-30b");
            if (!File.Exists(Path.Combine(dir, "complete")))
            {
                Directory.CreateDirectory(dir);
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(id + ".zip"))
                using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    foreach (var e in archive.Entries)
                        if (e.Name != "")
                            e.ExtractToFile(Path.Combine(dir, e.Name), true);
                }

                File.WriteAllText(Path.Combine(dir, "complete"), "3.0");
            }

            return dir;
        }
    }

    static ProcessStartInfo Engine(string dir, string name, string args)
    {
        return new ProcessStartInfo(Path.Combine(dir, name), args)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = dir,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8
        };
    }

    static void EndProcess(Process p)
    {
        try
        {
            if (p != null && !p.HasExited)
                p.Kill();
        }
        catch
        {
        }
    }

    static Task<string> OfflineSpeech(byte[] wav, CancellationToken cancel)
    {
        return Task.Run(() =>
        {
            var dir = Unpack("speech");
            cancel.ThrowIfCancellationRequested();
            using (var p = Process.Start(Engine(dir, "whisper-cli.exe", "-m sk.bin -l sk -t 4 -nt -np -of memory -f -")))
            using (cancel.Register(() => EndProcess(p)))
            {
                var err = p.StandardError.ReadToEndAsync();
                var output = p.StandardOutput.ReadToEndAsync();
                p.StandardInput.BaseStream.Write(wav, 0, wav.Length);
                p.StandardInput.Close();
                if (!p.WaitForExit(55000))
                {
                    EndProcess(p);
                    throw new IOException("Časový limit lokálneho prepisu.");
                }

                cancel.ThrowIfCancellationRequested();
                if (p.ExitCode != 0)
                    throw new IOException("Whisper " + p.ExitCode + " " + err.Result.Substring(0, Math.Min(120, err.Result.Length)));
                return output.Result.Trim();
            }
        }, cancel);
    }

    void StopServer()
    {
        EndProcess(server);
        if (server != null)
            server.Dispose();
        server = null;
        privateVision = false;
    }

    async Task<string> OfflineView(Frame picture, CancellationToken token)
    {
        if (server == null || server.HasExited)
        {
            var dir = await Task.Run(() => Unpack("eyes"));
            token.ThrowIfCancellationRequested();
            if (!privateVision)
                throw new OperationCanceledException();
            var tcp = new TcpListener(IPAddress.Loopback, 0);
            tcp.Start();
            int port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            tcp.Stop();
            endpoint = "http://127.0.0.1:" + port;
            access = Guid.NewGuid().ToString("N");
            server = Process.Start(Engine(dir, "llama-server.exe", "-m model.gguf --mmproj mm.gguf -c 2048 -t 4 -np 1 --no-webui --no-warmup --host 127.0.0.1 --port " + port + " --api-key " + access));
            server.BeginErrorReadLine();
            server.BeginOutputReadLine();
            try
            {
                server.PriorityClass = ProcessPriorityClass.BelowNormal;
            }
            catch
            {
            }

            for (int i = 0; i < 100; i++)
            {
                await Task.Delay(150, token);
                if (server == null || server.HasExited)
                    throw new IOException("Lokálny model sa nespustil. Skontroluj runtime Visual C++ x64.");
                try
                {
                    using (var r = await loopback.GetAsync(endpoint + "/health", token))
                        if (r.IsSuccessStatusCode)
                            break;
                }
                catch (HttpRequestException)
                {
                }
            }
        }

        var payload = new
        {
            model = "smol",
            temperature = 0,
            max_tokens = 38,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new
                        {
                            type = "image_url",
                            image_url = new
                            {
                                url = "data:image/jpeg;base64," + Convert.ToBase64String(picture.jpg)
                            }
                        },
                        new
                        {
                            type = "text",
                            text = "Describe the main visible computer activity or application in one short English sentence. Do not copy any text or private data."
                        }
                    }
                }
            }
        };
        using (var req = new HttpRequestMessage(HttpMethod.Post, endpoint + "/v1/chat/completions"))
        {
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", access);
            req.Content = new StringContent(json.Serialize(payload), Encoding.UTF8, "application/json");
            using (var res = await loopback.SendAsync(req, token))
            {
                res.EnsureSuccessStatusCode();
                dynamic obj = json.DeserializeObject(await res.Content.ReadAsStringAsync());
                return ((string)obj["choices"][0]["message"]["content"]).Trim();
            }
        }
    }

    string OfflineComment(string description, string app)
    {
        var d = description.ToLowerInvariant();
        if (d.Contains("game") || d.Contains("gaming"))
            return Pick("Držím palce. Ovládanie už máš v malíčku?|Herný režim? Tak ukáž reflexy!");
        if (d.Contains("video"))
            return Pick("Koľko videí ešte dáme pred prestávkou?|Pozeráš video? Daj mi aspoň pukance.");
        if (d.Contains("code") || d.Contains("programming"))
            return Pick("Nezabudni to aj uložiť, génius.|Toľko kódu a stále mi dlhuješ lepšiu mikinu.");
        if (d.Contains("browser") || d.Contains("website"))
            return Pick("Ktorá karta je tá pracovná?|Internet je veľký. Zablúdiť stihneš za tri kliky.");
        if (d.Contains("document") || d.Contains("text"))
            return Pick("Čítam ti cez plece. Mám obrátiť stranu?|Keby som mal okuliare, tak si ich teraz nasadím.");
        return AppComment(app);
    }
}