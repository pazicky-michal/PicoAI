using System;
using System.Net.Http;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

partial class Buddy
{
    const string LocalUrl = "http://127.0.0.1:11434/";
    static HttpClient loopback = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(75)
    };
    bool Local
    {
        get
        {
            return !s.online && !string.IsNullOrWhiteSpace(s.localModel);
        }
    }

    bool AI
    {
        get
        {
            return Cloud || Local;
        }
    }

    void SwitchLocal(string name)
    {
        PrivacyOff();
        ++serial;
        prepared = false;
        quick.Clear();
        s.online = false;
        s.localModel = name;
        Save();
        Tab(0);
        Status(Local ? "Ollama   •   " + name : "Reakcie a hlas sú pripravené bez kľúča.");
    }

    static string[] DiskModels(dynamic result)
    {
        return ((object[])result["models"]).Select(v => (string)((dynamic)v)["name"]).Where(x => !string.IsNullOrWhiteSpace(x) && x.IndexOf("cloud", StringComparison.OrdinalIgnoreCase) < 0).Distinct().ToArray();
    }

    async void FindModels(StackPanel list)
    {
        list.Children.Clear();
        list.Children.Add(Label("Hľadám lokálne modely…"));
        try
        {
            var jsonText = await loopback.GetStringAsync(LocalUrl + "api/tags");
            var models = DiskModels(json.DeserializeObject(jsonText));
            list.Children.Clear();
            if (models.Length == 0)
                throw new Exception();
            foreach (var model in models)
                list.Children.Add(Btn("Použiť   ·   " + model, () => SwitchLocal(model), true));
        }
        catch
        {
            list.Children.Clear();
            list.Children.Add(Label("Nenašiel som lokálny model. Spusti Ollama a stiahni model, napr. príkazom ollama pull gemma3:4b. Reakcie postavy fungujú aj bez neho.", 13, sub));
        }
    }

    void LocalOptions()
    {
        Add(Label("Bez API kľúča", 18));
        Note("Vstavané reakcie a hlas fungujú hneď. Pre voľný rozhovor cez Ollama vyber nainštalovaný lokálny model. Dostane správy, osobnosť, pamäť a povolené údaje o aplikáciách.");
        var r = Row();
        var list = new StackPanel();
        r.Children.Add(Btn("Vstavané reakcie", () => SwitchLocal(""), !AI));
        r.Children.Add(Btn("Nájsť modely Ollama", () => FindModels(list), Local));
        Add(r);
        Add(list);
        Add(Label("OpenAI   ·   voliteľné", 18));
    }

    bool evading;
    double dodgeStart, dodgeOrigin, dodgeStep;
    void StartDodge(double time)
    {
        evading = true;
        dodgeStart = time;
        dodgeOrigin = pet.Left;
        var a = Area;
        dodgeStep = (pet.Left + pet.Width / 2 < a.Left + a.Width / 2 ? 1 : -1) * Math.Min(90, pet.Width * .62);
    }

    void AnimateDodge(double time)
    {
        if (!evading)
            return;
        double dt = time - dodgeStart;
        double phase = Clamp(Math.Min(dt / .16, (.94 - dt) / .34), 0, 1);
        pet.Left = dodgeOrigin + dodgeStep * phase * phase * (3 - 2 * phase);
        if (dt >= .94)
        {
            evading = false;
            Limit();
        }
    }

    void Welcome()
    {
        React(s.runs++ == 0 ? "hello" : "back");
    }
}