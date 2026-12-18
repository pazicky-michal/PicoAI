using System;
using System.Linq;
using System.Text.RegularExpressions;

partial class Buddy
{
    string displayedSource, customSource;
    bool FierceClick
    {
        get { return Extreme && (art.pose == "laugh" || art.pose == "rage" || art.pose == "finger"); }
    }

    static readonly Regex StrongWord = new Regex(
        @"\b(?:kokot\w*|chuj\w*|kurv\w*|(?:do|na|v)?pič\w*|(?:vy|do|za|roz|po|od|pre|na|u|z)?jeb\w*|hajz\w*|debil\w*|čurák\w*|zmrd\w*|hovn\w*|srať|zasrat\w*|posrat\w*|serieš|serte|seriem|nasrat\w*|do riti|riť)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex SentenceBody = new Regex(@"[^\s.!?…][^.!?…\r\n]*");
    static readonly string[] Outbursts = {
        "ty chuj", "do piče", "ty kokot", "kurva", "ty hajzel", "do riti",
        "ty jebnutý génius", "ty debil", "dopiče", "ty posratý expert", "ty čurák"
    };
    int lastOutburst = -1;
    string FierceText(string text)
    {
        return SentenceBody.Replace(text, m => {
            var body = m.Value.TrimEnd();
            if (!body.Any(char.IsLetter) || StrongWord.IsMatch(body)) return m.Value;
            int pick;
            do { pick = rng.Next(Outbursts.Length); } while (pick == lastOutburst);
            lastOutburst = pick;
            var word = Outbursts[pick];
            if (body.Length > 20 && rng.Next(3) == 0 && char.IsUpper(body[0]) && char.IsLower(body[1]))
                return char.ToUpper(word[0]) + word.Substring(1) + ", " + char.ToLower(body[0]) + m.Value.Substring(1);
            return body.TrimEnd(',', ':') + ", " + word + m.Value.Substring(body.Length);
        });
    }

    void CheckFierce()
    {
        var clicks = new[]{"laugh","rage","finger"}.SelectMany(k => repertoire[k]).ToArray();
        Verify(clicks.Length == 102 && clicks.All(x => StrongWord.IsMatch(x)), "102 explicit click lines");
        foreach (var phrase in repertoire.Values.Concat(library.Values).SelectMany(x => x))
        {
            var result = FierceText(phrase);
            foreach (var part in Regex.Split(result, @"[.!?…\r\n]+"))
                if (part.Any(char.IsLetter) && !StrongWord.IsMatch(part)) throw new Exception("mild: " + part);
        }
        Verify(FierceText("Čau! Čo chceš? Ty chuj.").Split(',').Length == 3, "multi sentence enforcement");
        Verify(!StrongWord.IsMatch("Špička a obsah registra"), "word boundaries");
        var mode = s.mode;
        var level = s.vulgar;
        s.mode = furious;
        s.vulgar = 100;
        lockTo = 0;
        Show("Kam ideš? Počkaj!");
        Verify(StrongWord.Matches(line.Text).Count == 2, "two spoken sentences, two swear words");
        customSource = "To je moja vlastná veta.";
        Show(customSource);
        Verify(line.Text == customSource, "custom text left intact");
        customSource = null;
        s.mode = "Chill";
        Show("Kam ideš? Počkaj!");
        Verify(line.Text == "Kam ideš? Počkaj!", "Chill unchanged");
        s.mode = mode;
        s.vulgar = level;
    }
}

