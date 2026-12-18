using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Collections.Generic;

partial class Buddy
{
    readonly Dictionary<string, byte[]> clips = new Dictionary<string, byte[]>();
    SoundPlayer clip;
    bool warming;
    string clipVoice;
    string[] clipPhrases =
    {
        "Ty kokot, zase ma chytáš, dopiče?!",
        "Pusť ma, ty jebnutý psychopat!",
        "Čo ma furt chytáš, do piče?!",
        "Nechaj ma na pokoji, ty čurák!",
        "KURVA, ZASE TY?!",
        "Hej! Za kapucňu sa neťahá!",
        "Kam ma to kurva nesieš?!",
        "Ty kokot, ja nie som nákupná taška!",
        "POMOC, TENTO KOKOT MA UNÁŠA!",
        "Dopiče, už ma konečne polož!",
        "Kam ma to nesieš?!",
        "No konečne, ty kokot.",
        "A tu mám teraz akože bývať?",
        "Výborne, presunul si ma o päť centimetrov. Produktívny deň.",
        "AAAAAAAAAAAA!",
        "JA NEVIEM LIETAŤ, DOPIČE!",
        "KURVA, BRZDIIII!",
        "TY VYJEBANÝ KOKOOOOOT!"
    };
    string VoiceKey()
    {
        return RawMode + "/" + s.voice + "/" + s.volume + "/" + s.rate + "/" + s.pitch;
    }

    async void WarmVoices()
    {
        await PrepareClips();
    }

    async Task PrepareClips()
    {
        if (warming || quitting || s.muted || !s.dragTalk || !voices.ContainsKey(s.voice) || s.volume == 0 || VoiceKey() == clipVoice)
            return;
        warming = true;
        clips.Clear();
        string key = clipVoice = VoiceKey(), path = voices[s.voice];
        string[] clipPhrases = RawMode ? System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(System.Linq.Enumerable.Take(repertoire["drag"], 6), System.Linq.Enumerable.Concat(System.Linq.Enumerable.Take(repertoire["carry"], 5), System.Linq.Enumerable.Concat(System.Linq.Enumerable.Take(repertoire["land"], 3), System.Linq.Enumerable.Take(repertoire["fly"], 4))))) : this.clipPhrases;
        int rate = s.rate, pitch = s.pitch, volume = s.volume;
        try
        {
            var cache = await Task.Run(() =>
            {
                var result = new Dictionary<string, byte[]>();
                dynamic speaker = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice"));
                dynamic token = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpObjectToken"));
                token.SetId(path);
                speaker.Voice = token;
                for (int i = 0; i < clipPhrases.Length; i++)
                {
                    if (quitting)
                        break;
                    dynamic stream = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpMemoryStream"));
                    stream.Format.Type = 18;
                    speaker.AudioOutputStream = stream;
                    speaker.Rate = i < 11 ? Math.Min(9, rate + 3) : rate;
                    speaker.Volume = volume;
                    speaker.Speak("<pitch absmiddle=\"" + (i < 11 ? Math.Min(10, pitch + 5) : pitch) + "\">" + clipPhrases[i] + "</pitch>", 8);
                    byte[] bytes = (byte[])stream.GetData();
                    var mem = new MemoryStream();
                    using (var writer = new NAudio.Wave.WaveFileWriter(mem, new NAudio.Wave.WaveFormat(16000, 16, 1)))
                        writer.Write(bytes, 0, bytes.Length);
                    result.Add(clipPhrases[i], mem.ToArray());
                }

                return result;
            });
            if (key == VoiceKey())
                foreach (var pair in cache)
                    clips[pair.Key] = pair.Value;
        }
        catch
        {
        }
        finally
        {
            warming = false;
        }
    }

    bool PlayReady(string text)
    {
        byte[] wav;
        if (s.scaleVoice && (s.size <= 65 || s.size >= 700) || clipVoice != VoiceKey() || !clips.TryGetValue(text, out wav))
            return false;
        try
        {
            clip = new SoundPlayer(new MemoryStream(wav));
            clip.Play();
            voiceStart = Now;
            voiceEnd = Now + wav.Length / 32000.0;
            return true;
        }
        catch
        {
            clip = null;
            return false;
        }
    }

    void StopClip()
    {
        if (clip != null)
        {
            clip.Stop();
            clip.Dispose();
            clip = null;
        }
    }
}