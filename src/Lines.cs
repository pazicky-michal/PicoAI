using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

partial class Settings
{
    public Dictionary<string, string> customLines = new Dictionary<string, string>();
    public Dictionary<string, int> lineModes = new Dictionary<string, int>();
    public bool binComplaints = true;
}

partial class Buddy
{
    static readonly string[] situations =
    {
        "automatic|Pri ignorovaní",
        "menu|Kruhová ponuka",
        "washNear|Pred praním",
        "wash|V bubne",
        "washSmall|Zrazenie",
        "washOut|Po praní",
        "freezeNear|Pred mrazničkou",
        "freezeIn|Mrazenie",
        "ice|Hokej v ľade",
        "thaw|Rozmrazenie",
        "sip|Prvé espresso",
        "buzz|Druhá a tretia káva",
        "crazy|Štvrtá káva",
        "power|Piata káva",
        "nap|Kávový útlm",
        "warp|Prvý portál",
        "loop|Tretí prelet",
        "help|Desiaty prelet",
        "resign|Dvadsiaty prelet",
        "bin|Vnútri koša",
        "panic|Približovanie ku košu",
        "dropIn|Vhodenie do koša",
        "banana|Vyskočenie z koša",
        "drag|Chytenie",
        "carry|Počas prenášania",
        "land|Položenie",
        "corner|Položenie do rohu",
        "shake|Trasenie",
        "dizzy|Závrat po trasení",
        "fly|Hodenie",
        "impact|Náraz",
        "rise|Oživenie",
        "escape|Útek pred kurzorom",
        "dodge|Uhnutie",
        "small|Zmenšenie",
        "big|Zväčšenie",
        "hello|Prvé privítanie a zapnutie hlasu",
        "back|Návrat a opätovné spustenie",
        "exit|Ukončenie",
        "laugh|Smiech po kliknutí",
        "rage|Opakované klikanie",
        "finger|Prostredník",
        "peak|Maximálny hnev",
        "jealous|Žiarlivosť na inú AI",
        "return|Návrat od inej AI",
        "name|Premenovanie",
        "style|Zmena oblečenia",
        "mute|Umlčanie • iba text",
        "bored|Nuda",
        "sleep|Spánok",
        "phone|Mobil",
        "walk|Prechádzka",
        "sit|Sadnutie na okno",
        "fall|Pád z okna",
        "palm|Facepalm",
        "activity|Komentár k aktivite"
    };
    static readonly string[] lineOptions =
    {
        "Automaticky",
        "Občas aj moje",
        "Iba moje"
    };
    readonly Dictionary<string, string> previousLine = new Dictionary<string, string>();
    string currentSituation = "bin";
    const string binLines = "Pusť ma von, dopiče!|Otvor to, ty kokot!|Do piče, tu to smrdí!|Hej, ešte žijem!|Kde je tá kľučka?!|Kurva, zdvihni to veko!|Ja nie som odpad!|Haló! Tu sa nedá dýchať!|Vytiahni ma von!|Fuj, čo to tu lezie?!|Dopiče, čo si sem vyhodil?!|Pusť ma von! Hneď!";
    readonly HashSet<string> binUsed = new HashSet<string>();
    double nextComplaint;
    int binCount;
    string[] OwnLines(string key)
    {
        string raw;
        if (!s.customLines.TryGetValue(key, out raw) || string.IsNullOrWhiteSpace(raw))
            return new string[0];
        return raw.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    int Mode(string key)
    {
        int value;
        return s.lineModes.TryGetValue(key, out value) ? (int)Clamp(value, 0, 2) : 0;
    }

    string ExpandLine(string value)
    {
        return value.Replace("{koš}", s.trash.ToString()).Replace("{kos}", s.trash.ToString()).Replace("{hnev}", s.anger.ToString()).Replace("{meno}", s.name);
    }

    string Own(string key)
    {
        int mode = Mode(key);
        if (mode == 0 || mode == 1 && rng.Next(3) != 0)
            return null;
        var options = OwnLines(key);
        if (options.Length == 0)
            return null;
        string prev;
        previousLine.TryGetValue(key, out prev);
        var fresh = options.Where(x => x != prev && (key != "bin" || !binUsed.Contains(ExpandLine(x)))).ToArray();
        if (fresh.Length == 0)
            fresh = options.Where(x => x != prev).ToArray();
        if (fresh.Length == 0)
            fresh = options;
        string choice = fresh[rng.Next(fresh.Length)];
        previousLine[key] = choice;
        return customSource = ExpandLine(choice);
    }

    string Complaint()
    {
        string msg = Own("bin");
        if (msg == null)
        {
            string key = "bin" + (binCount + 1);
            if (AI && quick.ContainsKey(key) && !Recent(quick[key]) && !binUsed.Contains(quick[key]))
            {
                msg = quick[key];
                quick.Remove(key);
            }
            else
            {
                var pool = binLines.Split('|').Where(v => !binUsed.Contains(v)).ToArray();
                msg = NextLine("bin", Pick(pool.Length > 0 ? string.Join("|", pool) : binLines));
            }
        }

        binUsed.Add(msg);
        binCount++;
        return msg;
    }

    void LinesPanel()
    {
        Note("Vyber situáciu a napíš jednu hlášku na každý riadok. Zmeny sa ukladajú automaticky.");
        var keys = situations.Select(x => x.Split('|')[0]).ToArray();
        var select = new ComboBox
        {
            Height = 36,
            FontSize = 15,
            Margin = new Thickness(0, 8, 0, 9),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        foreach (var x in situations)
            select.Items.Add(x.Split('|')[1]);
        select.SelectedIndex = Array.IndexOf(keys, currentSituation);
        Add(select);
        var modes = Row();
        Add(modes);
        var hint = Label("", 13, sub);
        Add(hint);
        var field = Field("", 145);
        field.MaxLength = 5000;
        field.AcceptsReturn = true;
        var count = Label("", 13, sub);
        Add(count);
        Note("V texte môžeš použiť {meno}, {kos} pre počet vhodení a {hnev} pre aktuálnu nasratosť.");
        var controls = Row();
        Add(controls);
        var note = Label("", 14, "#74EED4");
        Add(note);
        Check("Nechať ho frflať po celý čas v koši", s.binComplaints, x =>
        {
            s.binComplaints = x;
            Save();
        });
        bool loading = false;
        Action paint = () =>
        {
            int mode = Mode(currentSituation);
            int i = 0;
            foreach (Button b in modes.Children)
                b.Background = Art.B(i++ == mode ? accent : "#322F45");
            hint.Text = new[]
            {
                "PicoAI si vyberá sám. Tvoje uložené vety zostanú odložené.",
                "Približne každá tretia reakcia bude tvoja. Zvyšok vyberie PicoAI.",
                "PicoAI strieda tvoje vety. Ak zoznam vyprázdniš, poradí si sám."
            }[mode];
            int n = OwnLines(currentSituation).Length;
            count.Text = "Počet vlastných hlášok   " + n + (currentSituation == "bin" ? "    •    V koši najlepšie fungujú krátke vety." : "");
        };
        for (int i = 0; i < 3; i++)
        {
            int m = i;
            modes.Children.Add(Btn(lineOptions[i], () =>
            {
                s.lineModes[currentSituation] = m;
                paint();
                Save();
            }));
        }

        Action load = () =>
        {
            loading = true;
            currentSituation = keys[select.SelectedIndex];
            string value;
            field.Text = s.customLines.TryGetValue(currentSituation, out value) ? value : "";
            note.Text = "";
            paint();
            loading = false;
        };
        field.TextChanged += delegate
        {
            if (loading)
                return;
            bool empty = OwnLines(currentSituation).Length == 0;
            s.customLines[currentSituation] = field.Text;
            if (empty && field.Text.Trim().Length > 0 && Mode(currentSituation) == 0)
                s.lineModes[currentSituation] = 1;
            note.Text = "";
            paint();
        };
        field.LostFocus += delegate
        {
            Save();
        };
        select.SelectionChanged += delegate
        {
            if (select.SelectedIndex >= 0)
                load();
        };
        controls.Children.Add(Btn("Vyskúšať vetu", () =>
        {
            var lines = OwnLines(currentSituation);
            string sample = null;
            if (lines.Length > 0)
            {
                int index = field.GetLineIndexFromCharacterIndex(field.CaretIndex);
                sample = index >= 0 ? field.GetLineText(index).Trim() : "";
                if (sample == "")
                    sample = lines[0];
                sample = ExpandLine(sample);
            }
            else if (library.ContainsKey(currentSituation))
                sample = library[currentSituation][0];
            else if (RawMode && repertoire.ContainsKey(currentSituation))
                sample = ExpandLine(repertoire[currentSituation][rng.Next(repertoire[currentSituation].Length)]);
            else if (currentSituation == "bin")
                sample = Pick(binLines);
            else if (phrases.ContainsKey(currentSituation))
                sample = Sample(currentSituation);
            if (sample == null)
            {
                note.Text = "Najprv napíš vlastnú vetu.";
                return;
            }

            note.Text = sample;
            if (!inside && !quitting)
            {
                ++serial;
                Say(sample, 9);
            }
        }, true));
        controls.Children.Add(Btn("Vymazať moje vety", () =>
        {
            if (field.Text.Length > 0 && MessageBox.Show("Zmazať vlastné hlášky iba pre vybranú situáciu?", Product, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                field.Clear();
                s.lineModes[currentSituation] = 0;
                previousLine.Remove(currentSituation);
                paint();
                Save();
            }
        }));
        load();
    }
}
