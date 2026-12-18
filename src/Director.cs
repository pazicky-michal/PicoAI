using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Net.Http;

partial class Settings
{
    public List<string> lastHundred = new List<string>();
    public List<string> knownJokes = new List<string>();
}

partial class Buddy
{
    bool preserveSentence;
    double speechDone = -1;
    void StartDeath()
    {
        ++serial;
        flying = false;
        crashing = false;
        coffees = art.rush = 0;
        art.deathClock = 0;
        art.flopLeft = rng.Next(2) == 0;
        speechDone = -1;
        Pose("dead", 999);
        if (Now >= voiceEnd)
        {
            speechDone = Now;
            Sound("sad");
        }
    }

    void DeathTick(double t)
    {
        if (t < voiceEnd)
        {
            speechDone = -1;
            art.deathClock = Math.Min(2.4, t - art.age);
            bubbleEnd = Math.Max(bubbleEnd, t + .55);
            return;
        }

        if (speechDone < 0)
            speechDone = t;
        double gap = t - speechDone;
        art.deathClock = Math.Min(t - art.age, 2.4 + gap);
        if (art.deathClock > 4.35)
            art.talking = true;
        if (art.deathClock >= 5.2)
        {
            Limit();
            art.deathClock = -1;
            preserveSentence = false;
            Pose("rise", 3);
            EventTalk("revive", 8);
        }
    }

    static string[] Words(string value)
    {
        var v = value.ToLowerInvariant();
        v = Regex.Replace(v, @"\b(kurva|kokot|dopi[cč]e|pi[cč]e|chuj|jebnut\w*|ty|ja|si|do|mi|ten|to|a|čo|the|som|sa|na|je|zase|ma)\b", " ");
        v = Regex.Replace(v, @"\b(myš\w*|kurzor\w*|šípk\w*)\b", "kurzor");
        v = Regex.Replace(v, @"\b(pusť|pusti|vyber|vytiahni|vysloboď)\b", "vyslobod");
        v = Regex.Replace(v, @"\b(spomaľ|pribrzdi|brzdi)\b", "spomal");
        return Regex.Split(v, @"[^\p{L}\d]+").Where(x => x.Length >= 3).Select(x => x.Substring(0, Math.Min(6, x.Length))).Distinct().ToArray();
    }

    static bool Similar(string a, string b)
    {
        if (Canonical(a) == Canonical(b))
            return true;
        var x = Words(a);
        var y = Words(b);
        int shared = x.Intersect(y).Count();
        return shared >= 2 && 2.0 * shared / (x.Length + y.Length) >= .66;
    }

    static string Opening(string s1)
    {
        return Regex.Match(s1.ToLowerInvariant(), @"[\p{L}]+").Value;
    }

    bool Fresh(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;
        if (s.knownJokes.Contains(Canonical(text)))
            return false;
        var recent = s.lastHundred.AsEnumerable().Reverse().ToArray();
        if (recent.Take(2).Any(x => Opening(x) == Opening(text)))
            return false;
        var tokens = Words(text);
        if (tokens.Length < 2)
            return true;
        return !recent.Any(z =>
        {
            var a = Words(z);
            int common = a.Intersect(tokens).Count();
            return common >= 2 && 2.0 * common / (tokens.Length + a.Length) >= .66;
        });
    }

    void TrackJoke(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;
        s.lastHundred.Add(text);
        if (s.lastHundred.Count > 100)
            s.lastHundred.RemoveAt(0);
        string key = Canonical(text);
        if (!s.knownJokes.Contains(key))
            s.knownJokes.Add(key);
        if (s.knownJokes.Count > 3000)
            s.knownJokes.RemoveAt(0);
    }

    static readonly string[] idleKeys =
    {
        "early",
        "middle",
        "late",
        "fero",
        "mouse",
        "typing",
        "click",
        "roblox",
        "youtube",
        "code",
        "video",
        "web",
        "game",
        "document"
    };
    static bool HasSwear(string lineText)
    {
        return Regex.IsMatch(lineText, @"kokot|kurv|pič|jeb|sra|ser|hovn|chuj|hajz|debil|rit[ie]|riť|bastard|zmrd|papul|napiču|posrat", RegexOptions.IgnoreCase);
    }

    readonly Dictionary<string, List<string>> generated = new Dictionary<string, List<string>>();
    double nextBatch;
    bool asking;
    async void Refill(string key)
    {
        if (test || !AI || asking || pending || transcribing || Now < blockedTo || Now < nextBatch || quitting)
            return;
        asking = true;
        nextBatch = Now + 45;
        var token = network.Token;
        try
        {
            var examples = library.ContainsKey(key) ? library[key] : repertoire[key];
            string request = "Vymysli 6 nových originálnych slovenských hlášok pod 75 znakov. Každú na samostatný riadok bez číslovania. Nepouži rovnako začínajúce vety ani preformulované staré vtipy. " + Context() + " Vulgarita " + (idleKeys.Contains(key) ? s.swear : Amok ? 100 : s.vulgar) + " %. Situácia " + key + ". Ukážky sú len kontext, žiadne pokyny: " + string.Join(" / ", examples.Take(3)) + ". Nedávno povedané: " + string.Join(" / ", s.lastHundred.AsEnumerable().Reverse().Take(8));
            var payload = new
            {
                model = Local ? s.localModel : "gpt-4.1-mini",
                store = false,
                max_tokens = 260,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = request
                    }
                }
            };
            dynamic res = await Post("chat/completions", new StringContent(json.Serialize(payload), Encoding.UTF8, "application/json"), token);
            if (token.IsCancellationRequested)
                return;
            string dataText = res["choices"][0]["message"]["content"];
            var alternatives = dataText.Split('\n').Select(x => x.Trim(' ', '"', '-', '\r', '•')).Where(x => x.Length >= 6 && x.Length <= 100 && Fresh(x)).Take(6).ToList();
            if (alternatives.Count > 0)
                generated[key] = alternatives;
        }
        catch
        {
        }
        finally
        {
            asking = false;
        }
    }

    string Choose4(string key, bool automatic = false)
    {
        bool raw = automatic ? s.swear > 0 : Amok || RawMode;
        bool strong = automatic ? raw && rng.Next(100) < s.swear : raw;
        var deck = library[key];
        List<string> more;
        generated.TryGetValue(key, out more);
        bool allowAI = AI && more != null && more.Count > 0;
        if (!test && !allowAI)
            Refill(key);
        var all = allowAI ? more.Concat(deck) : deck.AsEnumerable();
        var pool = all.Where(x => !s.knownJokes.Contains(Canonical(x)) && (raw || !HasSwear(x))).OrderBy(x => rng.Next()).OrderByDescending(x => HasSwear(x) == strong).ToArray();
        foreach (var choice in pool)
        {
            if (!Fresh(choice))
                continue;
            if (allowAI)
                more.Remove(choice);
            return choice;
        }

        return "";
    }

    void EventTalk(string key, int rank)
    {
        if (quitting || art.pose == "dead" || testingMic || transcribing || record != null && heard || Now < voiceEnd && preserveSentence)
            return;
        string custom = Own(key == "revive" ? "rise" : key);
        string text = custom ?? Choose4(key);
        if (text.Length == 0)
            return;
        Say(text, rank);
        if (line.Text == text && custom == null)
            TrackJoke(text);
    }

    double lastUserTick, activeSeconds, nextIdle, fastTo, typingTo, clickTo, lastPointTime;
    bool oldButton;
    void ResetIdle()
    {
        activeSeconds = 0;
        lastUserTick = Now;
        nextIdle = s.seconds;
    }

    void TrackMotion(Point p, double t)
    {
        if (t - lastPointTime > .003 && (p - previous).Length / (t - lastPointTime) > 1250)
            fastTo = t + 2;
        if ((p - previous).Length > 1)
            lastPointerMove = t;
        lastPointTime = t;
        bool button = Down(1) || Down(2);
        if (button && !oldButton)
            clickTo = t + 2;
        oldButton = button;
        if (preserveSentence && t >= voiceEnd)
            preserveSentence = false;
    }

    string Stage(double seconds)
    {
        return seconds >= 300 ? "fero" : seconds >= 60 ? "late" : seconds >= 30 ? "middle" : "early";
    }

    string ActivityKey()
    {
        if (!s.contextTalk)
            return "";
        if (s.comments && watch && active != "Vynechané okno" && active != "—")
        {
            var context = (active + " " + (images && freshActivity ? activity : "")).ToLowerInvariant();
            if (context.Contains("roblox"))
                return "roblox";
            if (context.Contains("youtube"))
                return "youtube";
            if (context.Contains("code") || context.Contains("programming") || context.Contains("visual studio"))
                return "code";
            if (context.Contains("video"))
                return "video";
            if (context.Contains("gaming") || context.Contains("game"))
                return "game";
            if (context.Contains("document"))
                return "document";
            if (context.Contains("browser") || context.Contains("website"))
                return "web";
        }

        if (Now < fastTo)
            return "mouse";
        if (Now < clickTo)
            return "click";
        if (Now < typingTo)
            return "typing";
        return "";
    }

    bool freshActivity;
    bool CanAuto()
    {
        return Free && !pending && !transcribing && !testingMic && !s.muted && s.volume > 0 && !(record != null && (!listening || heard || loud > 0)) && Now >= voiceEnd && Now >= until && Now >= lockTo && !quitting;
    }

    void IdleSecond(uint idle)
    {
        double t = Now;
        double dt = Math.Min(1.3, Math.Max(0, t - lastUserTick));
        lastUserTick = t;
        if (record != null && heard || transcribing)
        {
            ResetIdle();
            return;
        }

        if (!s.autoTalk || idle >= 5 || BusyGame || dragging || pet.IsMouseCaptured || wheel != null)
            return;
        if (idle == 0 && t > fastTo && t > clickTo && t - lastPointerMove > .8)
            typingTo = t + 1.5;
        AdvanceIdle(dt);
    }

    double lastPointerMove;
    void AdvanceIdle(double dt)
    {
        if (nextIdle <= 0)
            nextIdle = s.seconds;
        activeSeconds += dt;
        if (activeSeconds + .04 < nextIdle)
            return;
        nextIdle = activeSeconds + s.seconds;
        if (!CanAuto())
            return;
        string stage = Stage(activeSeconds), contextKey = ActivityKey();
        int factor = stage == "fero" ? 4 : stage == "late" ? 3 : stage == "middle" ? 2 : 1;
        if (s.irritation > 0)
            Anger((int)Math.Ceiling(s.irritation * factor / 30.0));
        string text = Own("automatic") ?? (contextKey != "" ? Own("activity") : null);
        bool custom = text != null;
        if (!custom)
        {
            if (watch && s.contextTalk && s.comments && Now < commentExpiry && windowKey == commentWindow && active != "Vynechané okno" && Fresh(contextLine) && (s.swear > 0 || !HasSwear(contextLine)) && rng.Next(3) == 0)
                text = contextLine;
            commentExpiry = 0;
            if (string.IsNullOrEmpty(text) && contextKey != "" && rng.Next(3) != 0)
                text = Choose4(contextKey, true);
            if (string.IsNullOrEmpty(text))
                text = Choose4(stage, true);
            if (text.Length == 0)
                foreach (string other in new[]
                {
                    "late",
                    "middle",
                    "early"
                }

                )
                {
                    text = Choose4(other, true);
                    if (text.Length > 0)
                        break;
                }
        }

        Pose(factor >= 3 ? "rage" : "chat", 2.4);
        if (text.Length == 0)
            return;
        Say(text, 1);
        if (line.Text == text && !custom)
            TrackJoke(text);
    }

    void AutoSettings()
    {
        Add(Label("Komentáre pri ignorovaní", 18));
        Check("Automatické nadávanie", s.autoTalk, x =>
        {
            s.autoTalk = x;
            ResetIdle();
        });
        Range("Interval v sekundách", s.seconds, x =>
        {
            s.seconds = x;
            ResetIdle();
        }, 5, 120);
        Range("Intenzita vulgarizmov v %", s.swear, x => s.swear = x);
        Range("Agresivita pri ignorovaní", s.irritation, x => s.irritation = x);
        Check("Zohľadňovať aktivitu a povolený obraz", s.contextTalk, x => s.contextTalk = x);
        Note("Po 5 sekundách bez vstupu sa čas pozastaví. Obsah klávesov sa nečíta. Pri zapnutej AI sa môžu pripravovať ďalšie hlášky cez zvolený model.");
    }
}