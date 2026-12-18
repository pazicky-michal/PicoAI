using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Win32;

partial class Buddy
{
    StackPanel body, nav;
    TextBlock status, history;
    TextBox entry;
    int page;
    string[] tabs =
    {
        "Rozhovor",
        "Postava",
        "Osobnosť",
        "Hlas",
        "Súkromie a AI",
        "Pamäť",
        "Štatistiky",
        "Interakcie",
        "Diagnostika",
        "Hlášky"
    };
    const string fg = "#F5F2FF", sub = "#B8B4CD", accent = "#8352F3", dark = "#242232";
    static TextBlock Label(string a, double size = 14, string c = fg)
    {
        return new TextBlock
        {
            Text = a,
            Foreground = Art.B(c),
            FontSize = size,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 5, 0, 6),
            FontWeight = size > 16 ? FontWeights.SemiBold : FontWeights.Normal
        };
    }

    static StackPanel Row()
    {
        return new StackPanel
        {
            Orientation = Orientation.Horizontal
        };
    }

    static Border Card(UIElement child, string c = dark)
    {
        return new Border
        {
            Child = child,
            CornerRadius = new CornerRadius(14),
            Background = Art.B(c),
            Padding = new Thickness(16),
            Margin = new Thickness(0, 5, 0, 8)
        };
    }

    static ControlTemplate template = (ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'><Border x:Name='box' Background='{TemplateBinding Background}' CornerRadius='9' Padding='{TemplateBinding Padding}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Background' Value='#6542BC'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.65'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
    Button Btn(string name, Action f, bool primary = false)
    {
        var b = new Button
        {
            Content = name,
            Template = template,
            Background = Art.B(primary ? accent : "#322F45"),
            Foreground = Brushes.White,
            Padding = new Thickness(14, 10, 14, 10),
            Margin = new Thickness(0, 3, 6, 3),
            Cursor = Cursors.Hand,
            FontWeight = FontWeights.SemiBold
        };
        b.Click += delegate
        {
            Touch();
            f();
        };
        return b;
    }

    void Add(UIElement u)
    {
        body.Children.Add(u);
    }

    void Note(string a)
    {
        Add(Label(a, 13, sub));
    }

    void Status(string a)
    {
        if (status != null)
            status.Text = a;
    }

    void Choices(string title, string values, string val, Action<string> f)
    {
        Add(Label(title));
        var wrap = new WrapPanel();
        foreach (string x in values.Split('|'))
        {
            var b = Btn(x, () =>
            {
                f(x);
                foreach (Button child in wrap.Children)
                    child.Background = Art.B((string)child.Content == x ? accent : "#322F45");
            }, val == x);
            if (x.StartsWith("#"))
            {
                b.Content = "●";
                b.Tag = x;
                b.Foreground = Art.B(x);
                b.FontSize = 22;
                b.Padding = new Thickness(11, 2, 11, 4);
                b.ToolTip = x;
                b.Click += delegate
                {
                    foreach (Button child in wrap.Children)
                        child.Background = Art.B((string)child.Tag == x ? accent : "#322F45");
                };
            }

            wrap.Children.Add(b);
        }

        Add(wrap);
    }

    TextBox Field(string text, int height = 40)
    {
        var b = new TextBox
        {
            Text = text,
            Background = Art.B(dark),
            CaretBrush = Brushes.White,
            Foreground = Brushes.White,
            Padding = new Thickness(10),
            BorderBrush = Art.B("#48435D"),
            Height = height,
            VerticalScrollBarVisibility = height > 40 ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
            TextWrapping = height > 40 ? TextWrapping.Wrap : TextWrapping.NoWrap,
            AcceptsReturn = height > 40,
            Margin = new Thickness(0, 4, 0, 5)
        };
        Add(b);
        return b;
    }

    void Range(string title, int val, Action<int> f, int min = 0, int max = 100)
    {
        var l = Label(title + "   ·   " + val);
        Add(l);
        var slider = new Slider
        {
            Minimum = min,
            Maximum = max,
            Value = val,
            IsSnapToTickEnabled = true,
            Margin = new Thickness(0, 1, 0, 10)
        };
        slider.ValueChanged += delegate
        {
            l.Text = title + "   ·   " + (int)slider.Value;
            f((int)slider.Value);
        };
        Add(slider);
    }

    void Check(string title, bool initial, Action<bool> f)
    {
        var c = new CheckBox
        {
            Content = title,
            IsChecked = initial,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 9, 0, 9)
        };
        c.Click += delegate
        {
            f(c.IsChecked == true);
        };
        Add(c);
    }

    void Open(int n)
    {
        if (quitting)
            return;
        if (panel == null)
        {
            panel = new Window
            {
                Title = Product,
                Width = 868,
                Height = Math.Min(730, SystemParameters.WorkArea.Height - 20),
                MinWidth = 720,
                MinHeight = 450,
                Background = Art.B("#151420"),
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 14,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            panel.Closing += (o, e) =>
            {
                if (!ending)
                {
                    e.Cancel = true;
                    panel.Dispatcher.BeginInvoke(new Action(Exit));
                }
            };
            panel.PreviewKeyDown += (o, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    if (BusyGame || inside || flying || wheel != null)
                    {
                        ResetGame(true);
                        e.Handled = true;
                        return;
                    }

                    StopVoice();
                    PrivacyOff();
                    panel.Hide();
                }
            };
            var root = new DockPanel();
            panel.Content = root;
            var side = new DockPanel
            {
                Width = 221,
                Background = Art.B("#1E1C2C"),
                LastChildFill = true
            };
            DockPanel.SetDock(side, Dock.Left);
            root.Children.Add(side);
            var footer = new StackPanel
            {
                Margin = new Thickness(16)
            };
            DockPanel.SetDock(footer, Dock.Bottom);
            side.Children.Add(footer);
            footer.Children.Add(Btn("Skryť panel", () =>
            {
                panel.Hide();
                Save();
            }));
            footer.Children.Add(Btn("×  Ukončiť " + Product, Exit));
            nav = new StackPanel
            {
                Margin = new Thickness(17, 10, 10, 0)
            };
            side.Children.Add(new ScrollViewer { Content = nav, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            status = Label("", 13, "#71EED4");
            status.Margin = new Thickness(27, 8, 18, 14);
            DockPanel.SetDock(status, Dock.Bottom);
            root.Children.Add(status);
            body = new StackPanel
            {
                Margin = new Thickness(29, 20, 29, 22)
            };
            root.Children.Add(new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        }

        Tab(n);
        panel.Show();
        panel.Activate();
    }

    void Tab(int n)
    {
        page = n;
        nav.Children.Clear();
        body.Children.Clear();
        history = null;
        nav.Children.Add(Label(Product, 22));
        nav.Children.Add(Label(Cloud ? "●   OPENAI" : Local ? "●   OLLAMA" : "●   BEZ KĽÚČA", 11, "#74EED4"));
        preview = new Art
        {
            s = s,
            Height = 85,
            Width = 71,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        try
        {
            preview.Load(s.file);
        }
        catch
        {
            Status("Náhľad sa nedá načítať.");
        }

        nav.Children.Add(preview);
        string[] icons =
        {
            "◉",
            "✦",
            "☺",
            "♫",
            "◈",
            "≡",
            "▥",
            "✸",
            "◎",
            "❝"
        };
        for (int j = 0; j < tabs.Length; j++)
        {
            int k = j;
            var b = Btn(icons[k] + "    " + tabs[k], () => Tab(k), n == k);
            b.Padding = new Thickness(12, 6, 12, 6);
            b.HorizontalContentAlignment = HorizontalAlignment.Left;
            nav.Children.Add(b);
        }

        Add(Label(tabs[n], 27));
        Status(hot ? "Ctrl + Alt + M    •    prepnúť hlas      /      Esc    •    vypnúť senzory a skryť panel" : "Skratka je obsadená. Hlas prepneš cez ikonu pri hodinách.");
        if (n == 0)
        {
            Note("Ťahaj postavu myšou, kolieskom zmeň veľkosť. Pravé tlačidlo otvorí ponuku.");
            if (!Cloud)
                Note(Local ? "Lokálny model   ·   " + s.localModel : "Hlas a reakcie fungujú bez kľúča. Pre voľný rozhovor vyber Ollama alebo OpenAI v karte Súkromie a AI.");
            history = Label("", 14);
            history.LineHeight = 22;
            var log = new ScrollViewer
            {
                MaxHeight = 175,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = history
            };
            history.SizeChanged += delegate
            {
                log.ScrollToBottom();
            };
            Add(Card(log));
            Refresh();
            entry = Field("");
            entry.MaxLength = 2000;
            Action submit = () =>
            {
                string q = entry.Text;
                entry.Clear();
                Chat(q);
            };
            entry.KeyDown += (o, e) =>
            {
                if (e.Key == Key.Enter)
                    submit();
            };
            var r = Row();
            r.Children.Add(Btn("Odoslať  ↵", submit, true));
            var ptt = Btn("Drž a hovor", () =>
            {
            });
            ptt.PreviewMouseLeftButtonDown += delegate
            {
                if (!listening)
                    StartMic(false);
            };
            ptt.PreviewMouseLeftButtonUp += delegate
            {
                if (!listening)
                    EndMic(true);
            };
            ptt.LostMouseCapture += delegate
            {
                if (!listening)
                    EndMic(true);
            };
            if (Cloud || s.offlineMic)
                r.Children.Add(ptt);
            r.Children.Add(Btn("Prerušiť", () =>
            {
                Interrupt();
            }));
            r.Children.Add(Btn("Prepnúť hlas", Mute));
            Add(r);
            if (Cloud || s.offlineMic)
            {
                Note(s.offlineMic ? "Zvuk prepisuje lokálny Whisper. Text dostane zvolený model rozhovoru." : "Zvuk na prepis sa odosiela do OpenAI.");
                Add(Btn("Nepretržité počúvanie  •  zapnúť / vypnúť", () =>
                {
                    if (listening)
                        StopInput();
                    else
                        StartMic(true);
                }));
            }

            Add(Label("Vyskúšaj reakcie", 17));
            var a = new WrapPanel();
            foreach (var pair in new[]
            {
                "Spánok|sleep",
                "Mobil|phone",
                "Facepalm|palm",
                "Hnev|rage",
                "Smiech|laugh",
                "Nuda|bored",
                "Malý|small",
                "Veľký|big",
                "Urazený|corner",
                "Ťahanie|drag",
                "Oblečenie|style",
                "Návrat|back",
                "Rozlúčka|exit"
            }

            )
            {
                var v = pair.Split('|');
                a.Children.Add(Btn(v[0], () => React(v[1])));
            }

            Add(a);
        }

        if (n == 1)
        {
            Add(Label("Meno"));
            var name = Field(s.name);
            name.MaxLength = 24;
            Add(Btn("Premenovať", () =>
            {
                if (name.Text.Trim() != "")
                {
                    s.name = name.Text.Trim();
                    React("name");
                    Save();
                }
            }, true));
            Choices("Postava", "Démon|Robot|Kocúr|Škriatok|Pixel" + (s.file == "" ? "" : "|Vlastný"), s.kind, x =>
            {
                s.kind = x;
                React("style");
            });
            Add(Btn("Nahrať PNG alebo GIF", () =>
            {
                var d = new OpenFileDialog
                {
                    Filter = "Avatar|*.png;*.gif"
                };
                if (d.ShowDialog() == true)
                    try
                    {
                        art.Load(d.FileName);
                        s.file = d.FileName;
                        s.kind = "Vlastný";
                        Tab(1);
                    }
                    catch
                    {
                        Status("Obrázok sa nedá načítať.");
                    }
            }));
            Range("Veľkosť v %", (int)Math.Round(s.size / 1.9), p => Resize((int)Math.Round(p * 1.9)), 25, 400);
            string colors = "#A17AFF|#FF647F|#FFAA42|#F4D3B0|#975F4D|#71EED4|#448AFD|#FAFAFF|#7347EF|#343143";
            Choices("Tvár", "Okrúhla|Hranatá", s.face, x => s.face = x);
            Choices("Pokožka", colors, s.skin, x => s.skin = x);
            Choices("Oči", colors, s.eye, x => s.eye = x);
            Choices("Vlasy", "Bez|Ofina|Číro", s.hair, x => s.hair = x);
            Choices("Farba vlasov", colors, s.hairColor, x => s.hairColor = x);
            Choices("Oblečenie", "Mikina|Sako|Tričko", s.suit, x =>
            {
                s.suit = x;
                React("style");
            });
            Choices("Farba oblečenia", colors, s.cloth, x =>
            {
                s.cloth = x;
                React("style");
            });
            Choices("Okuliare", "Bez|Číre|Slnečné", s.glasses, x => s.glasses = x);
            Choices("Na hlavu", "Bez|Šiltovka|Koruna", s.hat, x => s.hat = x);
            Choices("Doplnky", "Bez|Reťaz|Náušnica", s.extra, x => s.extra = x);
            Choices("Bubliny", "#26223A|#562EA6|#972354|#155353|#262626", s.bubble, x =>
            {
                s.bubble = x;
                React("hello");
            });
            Check("Občas sa prechádzať a sadať na okná", s.move, x =>
            {
                s.move = x;
                Touch();
            });
            Check("Uhýbať kurzoru", s.dodge, x => s.dodge = x);
        }

        if (n == 2)
        {
            Choices("Režim", "Chill|Sarkastický|Toxic|Brutal|Gamer|Motivátor|Vlastný|🔥 ABSOLÚTNY KOKOT", s.mode, x =>
            {
                s.mode = x;
                if (x == furious)
                {
                    s.swear = s.vulgar = s.aggression = 100;
                    Tab(2);
                }
                prepared = false;
                quick.Clear();
            });
            Note("Pokyny pre vlastný režim");
            var c = Field(s.custom, 80);
            c.TextChanged += delegate
            {
                s.custom = c.Text;
            };
            Range("Vulgarita", s.vulgar, x => s.vulgar = x);
            Range("Sarkazmus", s.sarcasm, x => s.sarcasm = x);
            Range("Otravnosť", s.noise, x => s.noise = x);
            Range("Frekvencia komentárov", s.freq, x => s.freq = x);
            Range("Agresivita humoru", s.aggression, x => s.aggression = x);
            Range("Náhodnosť reakcií", s.random, x => s.random = x);
            Note("Nové vety vytvára Ollama alebo OpenAI.");
        }

        if (n == 3)
        {
            Note("Lokálny syntetický hlas Windows. Pre slovenčinu použi hlas Filip.");
            if (voices.Count > 0)
                Choices("Hlas", string.Join("|", voices.Keys), s.voice, x => s.voice = x);
            Range("Hlasitosť", s.volume, x => s.volume = x);
            Range("Výška hlasu", s.pitch, x => s.pitch = x, -10, 10);
            Range("Rýchlosť", s.rate, x => s.rate = x, -6, 8);
            Add(Btn("Vyskúšať hlas", () =>
            {
                s.muted = false;
                StopInput();
                Say("Ahoj, počuješ ma? Toto je skúška slovenského hlasu.", 8);
            }, true));
            Add(Btn("Umlčať / zapnúť", Mute));
            MicOptions();
        }

        if (n == 4)
        {
            Add(Btn("Stav snímania a chyby   →   Diagnostika", () => Tab(8)));
            LocalOptions();
            Note("Kľúč sa uloží cez Windows DPAPI pre tento účet. OpenAI účtuje spotrebu API. Po zapnutí posielame správy, osobnosť, poznámky, posledné reakcie a pri sledovaní aj názvy aplikácií. Pri cloudovom prepise odosiela mikrofón zvuk. AI pripraví aj krátke reakcie vopred.");
            var pw = new PasswordBox
            {
                Background = Art.B(dark),
                Foreground = Brushes.White,
                Padding = new Thickness(10)
            };
            Add(pw);
            var row = Row();
            row.Children.Add(Btn("Uložiť a zapnúť", () =>
            {
                if (pw.Password.Trim().Length < 12)
                {
                    Status("Zadaj platný API kľúč.");
                    return;
                }

                PrivacyOff();
                quick.Clear();
                prepared = false;
                s.secret = Protect(pw.Password.Trim());
                pw.Clear();
                s.localModel = "";
                s.online = true;
                Save();
                Tab(4);
            }, true));
            row.Children.Add(Btn(Cloud ? "Vypnúť OpenAI" : "Použiť uložený kľúč", () =>
            {
                PrivacyOff();
                quick.Clear();
                prepared = false;
                if (s.secret != "")
                {
                    s.localModel = "";
                    s.online = !s.online;
                }

                Save();
                Tab(4);
            }));
            row.Children.Add(Btn("Zmazať kľúč", () =>
            {
                PrivacyOff();
                quick.Clear();
                prepared = false;
                s.secret = "";
                s.online = false;
                Save();
                Tab(4);
            }));
            Add(row);
            Add(Label("Aktívne okno", 18));
            Note("Po štarte vždy vypnuté. Vylúčené časti názvov procesov a titulkov oddeľ čiarkou. Filter nezachytí všetky tajné údaje. Pred citlivou prácou snímanie zastav.");
            var ex = Field(s.exclude, 80);
            ex.TextChanged += delegate
            {
                s.exclude = ex.Text;
                PrivacyOff();
            };
            Range("Interval v sekundách", s.interval, x => s.interval = x, 3, 5);
            Add(Btn("Sledovať iba aplikácie a čas", () =>
            {
                PrivacyOff();
                watch = true;
                Indicator();
                Status("Sledovanie aplikácií zapnuté.");
            }));
            Add(Btn("Analyzovať obraz lokálne • SmolVLM", () =>
            {
                PrivacyOff();
                privateVision = watch = images = true;
                Indicator();
                Status("Lokálny obraz zapnutý. Prepni na iné okno.");
            }, true));
            Add(Btn("Povoliť odosielanie obrazu…", () =>
            {
                if (!AI)
                {
                    Status("Vyber OpenAI alebo multimodálny model Ollama.");
                    return;
                }

                if (MessageBox.Show("Odosielať aktívne okno každé " + s.interval + " s pri zmenách do " + (Local ? "Ollama • " + s.localModel : "OpenAI (platené API)") + "? Snímka môže obsahovať osobné údaje. Snímky neukladáme. Povolenie trvá do zastavenia alebo ukončenia.", "Povoliť prenos?", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
                {
                    PrivacyOff();
                    watch = images = true;
                    Indicator();
                    Status("Prenos obrazu zapnutý.");
                }
            }));
            Add(Btn("Zastaviť sledovanie aj mikrofón", PrivacyOff, true));
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                Check("Spúšťať po prihlásení do Windows", k != null && k.GetValue("PiCoAI") != null, on =>
                {
                    using (var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                    {
                        if (on)
                            key.SetValue("PiCoAI", "\"" + exe + "\"");
                        else
                            key.DeleteValue("PiCoAI", false);
                    }
                });
        }

        if (n == 5)
        {
            Note("Trvalé poznámky • meno, hry, zvyky a sľuby");
            var memo = Field(s.notes, 105);
            Note("Posledných 160 záznamov • jeden na riadok");
            var logs = Field(string.Join(Environment.NewLine, s.history), 265);
            Add(Btn("Uložiť zmeny", () =>
            {
                s.notes = memo.Text;
                s.history = logs.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Reverse().Take(160).Reverse().ToList();
                Save();
                Status("Pamäť uložená.");
            }, true));
            Add(Btn("Vymazať pamäť aj štatistiky", () =>
            {
                if (MessageBox.Show("Vymazať poznámky, históriu a časy?", "Pamäť", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    PrivacyOff();
                    quick.Clear();
                    s.notes = "";
                    s.history.Clear();
                    s.lastHundred.Clear();
                    s.knownJokes.Clear();
                    generated.Clear();
                    s.spokenOrder.Clear();
                    commentExpiry = 0;
                    s.stats.Clear();
                    s.trash = s.throws = s.grabs = s.anger = 0;
                    Save();
                    Tab(5);
                }
            }));
        }

        if (n == 6)
        {
            Note("Čas v popredí počas povoleného sledovania. Pre obnovenie znovu otvor kartu.");
            foreach (var pair in s.stats.OrderByDescending(x => x.Value))
            {
                Add(Label(pair.Key + "    " + TimeSpan.FromSeconds(pair.Value)));
                Add(new ProgressBar { Maximum = s.stats.Values.Max(), Value = pair.Value, Height = 6, Foreground = Art.B(accent) });
            }

            if (s.stats.Count == 0)
                Add(Btn("Nastaviť sledovanie", () => Tab(4)));
        }

        if (n == 7)
            Options();
        if (n == 8)
            Diagnostics();
        if (n == 9)
            LinesPanel();
        ((ScrollViewer)body.Parent).ScrollToTop();
    }

    void Refresh()
    {
        if (history != null)
            history.Text = string.Join("\n\n", s.history.Skip(Math.Max(0, s.history.Count - 5)));
    }
}
