using System;
using System.Windows;
using System.Windows.Controls;

partial class Buddy
{
    void Options()
    {
        temperText = Label("", 15);
        Add(Card(temperText));
        ModeSettings();
        AutoSettings();
        Note("Postavu ťahaj ľavým tlačidlom. Pomalé pustenie ju položí, rýchle ju hodí. Ctrl + koliesko mení veľkosť po 10 %. Kôš presúvaš samostatne.");
        Check("Hlášky pri chytení a pustení", s.dragTalk, x => s.dragTalk = x);
        Check("Trasenie a závraty", s.shake, x => s.shake = x);
        Check("Útek a vykúkanie", s.flee, x => s.flee = x);
        Check("Hody, gravitácia a odrazy", s.physics, x => s.physics = x);
        Check("Rotácia v lete", s.flingSpin, x => s.flingSpin = x);
        Check("Falošná smrť po silných nárazoch", s.death, x => s.death = x);
        Check("Prostredník", s.finger, x => s.finger = x);
        Check("Zobraziť predmet na ploche", s.bin, x =>
        {
            ResetGame(true);
            s.bin = x;
            ApplyDevice();
        });
        Check("Reakcie na zmenu veľkosti", s.scaleTalk, x => s.scaleTalk = x);
        Check("Meniť výšku hlasu podľa veľkosti", s.scaleVoice, x => s.scaleVoice = x);
        Check("Ťažké kroky pri veľkej postave", s.steps, x => s.steps = x);
        Check("Zvukové efekty a hudba", s.sfx, x =>
        {
            s.sfx = x;
            if (!x && sound != null)
                sound.Stop();
        });
        Check("Žiarlivosť pri povolenom sledovaní", s.jealous, x => s.jealous = x);
        Check("Dynamická nasratosť", s.temper, x =>
        {
            s.temper = x;
            if (!x)
                peakPending = false;
        });
        Check("Ukazovateľ nad hlavou", s.bar, x => s.bar = x);
        Add(Label("Ukážky animácií", 17));
        var row = new WrapPanel();
        foreach (string p in new[]
        {
            "Závrat|dizzy",
            "Duch|dead",
            "Hnev|peak",
            "Prostredník|finger",
            "Žiarlivosť|jealous"
        }

        )
        {
            var pair = p.Split('|');
            row.Children.Add(Btn(pair[0], () =>
            {
                if (!Free)
                    return;
                if (pair[1] == "dizzy")
                    art.green = 1;
                if (pair[1] == "finger")
                {
                    Finger();
                    return;
                }

                if (pair[1] == "dead")
                {
                    StartDeath();
                    return;
                }

                Act(pair[1], "", 5.5);
                if (pair[1] == "dead")
                    Sound("sad");
            }));
        }

        Add(row);
    }

    void Diagnostics()
    {
        diagnostics = Label("", 14);
        diagnostics.LineHeight = 24;
        Add(Card(diagnostics));
        var row = Row();
        row.Children.Add(Btn("Snímanie a AI", () => Tab(4), true));
        row.Children.Add(Btn("Mikrofón a hlas", () => Tab(3)));
        row.Children.Add(Btn("Zastaviť všetko", PrivacyOff));
        Add(row);
        Check("Automatické komentáre k aktivitám", s.comments, x => s.comments = x);
        Check("Preskakovať prakticky nezmenený obraz", s.changeFilter, x => s.changeFilter = x);
        Note("Panel a postavy PicoAI sú vylúčené. Po zapnutí sledovania prepni na inú aplikáciu. Výsledok zostane pri návrate v tomto paneli. Pre obraz cez Ollama potrebuješ model s podporou obrázkov.");
        Add(Btn("Otestovať model textovou požiadavkou", TestModel));
    }

    async void TestModel()
    {
        if (!AI)
        {
            connection = "Vyber model v Súkromie a AI.";
            return;
        }

        var token = network.Token;
        connection = "Overujem pripojenie…";
        try
        {
            var body = new
            {
                model = Local ? s.localModel : "gpt-4.1-mini",
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = "Odpovedz iba slovom OK."
                    }
                },
                max_tokens = 12
            };
            dynamic r = await Post("chat/completions", new System.Net.Http.StringContent(json.Serialize(body), System.Text.Encoding.UTF8, "application/json"), token);
            string answer = r["choices"][0]["message"]["content"];
            if (string.IsNullOrWhiteSpace(answer))
                throw new Exception("Bez textovej odpovede.");
            if (!token.IsCancellationRequested)
                connection = "Model odpovedal o " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception e)
        {
            if (!token.IsCancellationRequested)
                connection = "Chyba pripojenia: " + e.Message;
        }
    }
}