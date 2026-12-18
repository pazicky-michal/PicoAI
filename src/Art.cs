using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

partial class Art : FrameworkElement
{
    public Settings s;
    public string pose = "", mood = "";
    public double t, age, dx, dy;
    public bool talking, silent;
    DrawingContext d;
    static Dictionary<string, Brush> colors = new Dictionary<string, Brush>();
    public static Brush B(string c)
    {
        Brush b;
        if (!colors.TryGetValue(c, out b))
        {
            b = (Brush)new BrushConverter().ConvertFromString(c);
            b.Freeze();
            colors[c] = b;
        }

        return b;
    }

    const string ink = "#18152C", white = "#FFF9F2", mint = "#63FFE2", pink = "#FF567E";
    void O(string c, double x, double y, double w, double h, double l = 0)
    {
        d.DrawEllipse(B(c), l == 0 ? null : new Pen(B(ink), l), new Point(x, y), w, h);
    }

    void R(string c, double x, double y, double w, double h, double r, double l = 0)
    {
        d.DrawRoundedRectangle(B(c), l == 0 ? null : new Pen(B(ink), l), new Rect(x, y, w, h), r, r);
    }

    void L(string c, double x, double y, double a, double b, double w)
    {
        var p = new Pen(B(c), w)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        d.DrawLine(p, new Point(x, y), new Point(a, b));
    }

    void P(string c, string path, double l = 0)
    {
        d.DrawGeometry(B(c), l == 0 ? null : new Pen(B(ink), l) { LineJoin = PenLineJoin.Round }, Geometry.Parse(path));
    }

    void Text(string a, double x, double y, int size, string c)
    {
        d.DrawText(new FormattedText(a, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI Bold"), size, B(c), 1.0), new Point(x, y));
    }

    BitmapDecoder image;
    string path;
    List<int> times = new List<int>();
    public void Load(string file)
    {
        if (path == file)
            return;
        image = null;
        times.Clear();
        if (File.Exists(file))
            using (var stream = File.OpenRead(file))
            {
                var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                int ms = 0;
                foreach (var f in decoder.Frames)
                {
                    int delay = 10;
                    try
                    {
                        delay = Convert.ToInt32(((BitmapMetadata)f.Metadata).GetQuery("/grctlext/Delay"));
                    }
                    catch
                    {
                    }

                    times.Add(ms += Math.Max(20, delay * 10));
                }

                image = decoder;
            }

        path = file;
    }

    protected override void OnRender(DrawingContext dc)
    {
        d = dc;
        d.PushTransform(new ScaleTransform(ActualWidth / 200, ActualHeight / 240));
        double wave = Math.Sin(t * 4), fast = Math.Sin(t * 16), breath = Math.Sin(t * 2.7) * 2;
        double u = Math.Max(0, t - age);
        if (pose == "dead" && deathClock >= 0)
            u = deathClock;
        if (cube)
        {
            breath = wave = fast = 0;
            u = 0;
        }

        bool dead = pose == "dead", jealous = pose == "jealous", peak = pose == "peak", hand = help && s.finger || pose == "finger" || peak && s.finger, back = (hand && u > 1.8 && !peak) || (jealous && u > 2.65), dizzy = pose == "dizzy";
        bool drag = pose == "shake" || pose == "panic" || pose == "fly" || pose == "loop" || pose == "impact" || pose == "drag" || pose == "fall", sleep = pose == "sleep", sit = pose == "sit", walk = rush > 1 || pose == "walk" || pose == "escape" || peak || back && jealous, board = pose == "mute" || (silent && pose == ""), cross = jealous || back || pose == "exit" || pose == "corner", angry = rush != 1 && !cube && !stare && heat > 60 || peak || hand || pose == "impact" || pose == "small" && u > 1 || cross || pose == "rage" || board || mood == "nasratý", big = pose == "big", laugh = rush == 1 || pose == "laugh" && mood != "nasratý", shock = rush >= 2 || pose == "escape" || pose == "small" && u < 1 || drag || pose == "back" || pose == "dodge", sad = pose == "small" || pose == "name" || pose == "bored";
        string skin = green > .06 ? new[]
        {
            "#ABB393",
            "#9CCC77",
            "#92D75C",
            "#80DC42",
            "#70D037"
        }[(int)(green * 4)] : peak || heat >= 95 ? "#FF4654" : s.skin, cloth = s.cloth;
        if (blue > 0)
            skin = blue < .33 ? "#9B9DF2" : blue < .7 ? "#72CAFF" : "#57ACFC";
        if (cube)
            skin = "#63CAFF";
        bool bot = s.kind == "Robot", cat = s.kind == "Kocúr", pixel = s.kind == "Pixel", elf = s.kind == "Škriatok";
        O("#36120B27", 100, 227, 66, 8);
        double flop = dead ? Math.Min(1, Math.Min(u * 2.7, (5.2 - u) * 2)) : trip && dizzy ? Math.Max(0, 1 - Math.Abs(u - 2.6) * 1.5) : trip && pose == "escape" ? Math.Max(0, 1 - Math.Abs(u - 1.1) * 5) : peak ? Math.Max(0, 1 - Math.Abs(u - 3.5) * 2) : 0;
        flop = Math.Max(0, flop);
        d.PushTransform(new TranslateTransform(0, flop * 42));
        d.PushTransform(new ScaleTransform(shrink * (1 + crush * .38) * (1 - .26 * flop), shrink * (1 - crush) * (1 - .26 * flop), 100, 125));
        d.PushTransform(new RotateTransform(spin + lean + flop * (flopLeft ? -83 : 83) + (dizzy ? wave * 15 : 0), 100, 125));
        d.PushTransform(new TranslateTransform(rush >= 5 ? Math.Sin(t * 61) * 6 : drag ? fast * 6 : 0, drag ? wave * 6 : sit ? 9 : sad ? 6 : walk ? -Math.Abs(wave) * 7 : big ? -7 : 0));
        d.PushTransform(new RotateTransform(drag ? wave * 14 : walk ? wave * 5 : sleep ? 7 : 0, 100, 188));
        if (image != null && s.kind == "Vlastný")
        {
            var f = image.Frames[times.FindIndex(z => z > (int)(t * 1000) % times[times.Count - 1])];
            double scale = Math.Min(165.0 / f.PixelWidth, 205.0 / f.PixelHeight);
            d.DrawImage(f, new Rect(100 - f.PixelWidth * scale / 2, 220 - f.PixelHeight * scale, f.PixelWidth * scale, f.PixelHeight * scale));
        }
        else
        {
            if (cat || s.kind == "Démon")
            {
                L(ink, 131, 185, 173, 170, 14);
                L(ink, 173, 170, 177, 142 + wave * 6, 14);
                L(skin, 131, 185, 173, 170, 7);
                L(skin, 173, 170, 177, 142 + wave * 6, 7);
                if (!cat)
                    P(skin, "M164,146 L180,123 190,149 Z", 4);
            }

            for (int i = -1; i <= 1; i += 2)
            {
                double x = 100 + i * (sit ? 39 : walk ? 22 + wave * 11 : 22), y = sit ? 202 : 214 + (peak ? fast * i * 13 : walk ? wave * i * 9 : drag ? fast * i * 13 : 0);
                L(ink, 100 + i * 16, 183, x, y, 27);
                R(ink, x - 19, y - 9, 38, 22, 10, 3);
                L(white, x - 13, y + 8, x + 13, y + 8, 4);
                L(cloth, x - 4, y, x + 6, y, 4);
            }

            R(cloth, 56, 124, 88, 73, s.suit == "Sako" ? 10 : 29, 6);
            R("#33000033", 61, 179, 78, 13, 6);
            if (s.suit == "Sako")
            {
                P(white, "M75,138 L100,184 125,138Z");
                P(pink, "M93,147 L107,147 104,155 108,168 100,179 92,168 96,155Z");
            }
            else if (s.suit == "Mikina")
            {
                L(white, 89, 145, 86, 163, 3);
                L(white, 111, 145, 114, 158, 3);
                R("#400F0B27", 77, 169, 46, 16, 6);
            }
            else
                Text("!", 95, 147, 25, white);
            if (s.extra == "Reťaz")
            {
                O("#FFCE56", 100, 170, 10, 10, 3);
                Text("$", 96, 161, 13, ink);
            }

            d.PushTransform(new TranslateTransform(0, breath + (laugh ? fast * 4 : sleep ? 9 : big ? -6 : 0)));
            d.PushTransform(new RotateTransform(sad ? -9 : cross ? 6 : shock ? -5 : pose == "style" ? wave * 9 : 0, 100, 119));
            if (cat || s.kind == "Démon")
            {
                P(skin, "M37,65 Q15,50 26,9 Q43,32 72,34 L65,62 Z", 5);
                P(skin, "M163,65 Q185,50 174,9 Q157,32 128,34 L135,62 Z", 5);
                if (cat)
                {
                    P(pink, "M33,26 L52,45 34,53 Z");
                    P(pink, "M167,26 L148,45 166,53 Z");
                }
            }

            if (elf)
            {
                P(skin, "M45,76 L5,55 Q10,107 43,106 Z", 5);
                P(skin, "M155,76 L195,55 Q190,107 157,106 Z", 5);
            }

            if (bot)
            {
                L(ink, 100, 40, 100, 14, 7);
                O(mint, 100, 14, 9, 9, 4);
                R(cloth, 16, 72, 168, 34, 10, 5);
            }

            R(skin, 29, 32, 142, 108, pixel ? 2 : bot || s.face == "Hranatá" ? 23 : 51, 6);
            R("#300F002F", 36, 96, 128, 40, pixel ? 1 : 28);
            R(ink, 37, 56, 126, 75, pixel ? 1 : bot ? 19 : 35);
            R("#343054", 48, 61, 97, 9, 5);
            if (s.hair == "Ofina")
                P(s.hairColor, "M36,70 Q37,19 108,24 Q155,23 166,61 L116,44 126,64 84,50 69,69 69,51Z", 4);
            if (s.hair == "Číro")
                P(s.hairColor, "M68,41 L60,17 89,26 98,4 110,25 141,13 129,40Z", 4);
            if (s.hat == "Šiltovka")
            {
                P(cloth, "M39,47 Q47,-3 119,17 Q154,21 161,47 Z", 5);
                R(cloth, 80, 40, 99, 13, 7, 5);
            }

            if (s.hat == "Koruna")
                P("#FFD351", "M65,41 L57,10 85,25 100,4 115,25 143,10 135,41 Z", 4);
            for (int i = -1; i <= 1; i += 2)
            {
                double x = 100 + i * 29, y = 89 + (sad ? 6 : 0);
                if (dead && (u < 3.45 || i == 1))
                {
                    L(white, x - 8, y - 8, x + 8, y + 8, 4);
                    L(white, x - 8, y + 8, x + 8, y - 8, 4);
                }
                else if (dead)
                {
                    double openness = Math.Min(1, (u - 3.45) * 2);
                    O(s.eye, x, y, 13, 15 * openness);
                    O(ink, x + dx * 4, y, 6, 8 * openness);
                }
                else if (!cube && (sleep || t % 3.8 < .12 || laugh && rush < 2))
                {
                    L(s.eye, x - 10, y, x, y + (laugh ? -6 : 4), 4);
                    L(s.eye, x, y + (laugh ? -6 : 4), x + 10, y, 4);
                }
                else
                {
                    O(rush >= 5 ? "#C5FF15" : s.eye, x, y, shock ? 16 : 13, shock ? 20 : sad ? 8 : 15);
                    O(ink, x + (green > .2 || help || pose == "loop" ? Math.Sin(t * 12) * 8 : dx * 5), y + (green > .2 || help || pose == "loop" ? Math.Cos(t * 12) * 8 : pose == "small" ? 8 : dy * 5), shock ? 4 : 6, 8);
                    O(white, x + dx * 5 + 3, y + dy * 5 - 4, 2, 2);
                }

                if (!sleep)
                    L(skin, x - i * 13, angry ? 81 : sad ? 68 : 73, x + i * 13, angry ? 68 : sad ? 79 : big ? 62 : 70, 6);
                if (!dead && s.glasses != "Bez")
                {
                    R(s.glasses == "Slnečné" ? "#E009081D" : "#228DDEFF", x - 24, 72, 48, 34, 12, 3);
                    L(white, x - 14, 84, x - 8, 78, 2);
                }

                if (cat)
                {
                    L(white, 100 + i * 48, 107, 100 + i * 74, 102, 2);
                    L(white, 100 + i * 48, 111, 100 + i * 72, 118, 2);
                }
            }

            if (s.glasses != "Bez")
                L(ink, 94, 83, 106, 83, 5);
            if (dead)
            {
                if (u > 4.35)
                {
                    O("#080719", 100, 116, 17, 9 + 4 * fast);
                    O(pink, 100, 121, 9, 4);
                }
                else
                {
                    double jaw = talking ? 5 + fast * 4 : 0;
                    O("#080719", 100, 116, 14, 2 + jaw);
                    L(white, 89, 115 - jaw, 111, 115 - jaw, 3);
                    R(pink, 99, 116 + jaw, 12, 16, 6);
                }
            }
            else if (!cube && (talking || drag || laugh || sleep))
            {
                double h = sleep ? 4 : talking ? 7 + 5 * fast : 10;
                O("#080719", 100, 115, 13, h);
                O(pink, 100, 115 + h * .55, 8, h * .36);
            }
            else if (angry || sad)
            {
                L(white, 89, 120, 100, 114, 3);
                L(white, 100, 114, 111, 120, 3);
            }
            else
                P(white, "M84,111 Q100,117 119,107 Q106,132 84,111Z");
            if (s.extra == "Náušnica")
                O("#FFCE56", 164, 118, 6, 9, 2);
            d.Pop();
            d.Pop();
        }

        if (back)
        {
            R(skin, 30, 36, 140, 104, 43, 5);
            R("#260B002F", 40, 82, 120, 51, 28);
            R(cloth, 56, 131, 88, 45, 20, 5);
            L(ink, 82, 152, 118, 152, 4);
        }

        if (!cube)
            Extras(u, jealous, peak);
        if (sleep)
            Text("z Z", 136, 6 + wave * 4, 25, mint);
        if (angry && !sleep)
            Text("!", 168, 32 + wave * 3, 25, pink);
        if (board)
        {
            d.PushTransform(new RotateTransform(fast * 6, 100, 167));
            R(white, 38, 146, 124, 46, 7, 5);
            Text("MÁM TICHO?!", 46, 157, 15, ink);
            d.Pop();
        }

        for (int i = -1; i <= 1; i += 2)
        {
            double x = 100 + i * 48, y = 181 + breath;
            if (board)
            {
                x = 100 + i * 61;
                y = 167 + i * fast * 9;
            }
            else if (hand && !back)
            {
                x = 100 + i * 68;
                y = 120 + fast * i * 6;
            }
            else if (pose == "small")
            {
                x = 100 + i * 48;
                y = 126 + wave * 8;
            }
            else if (cross)
            {
                double fold = Math.Min(1, Math.Max(0, (t - age) * 4));
                x = 100 + i * (49 - 71 * fold);
                y = 181 + fold * (i < 0 ? -6 : -26);
            }
            else if (drag || shock)
            {
                x = 100 + i * 82;
                y = 94 + i * fast * 21;
            }
            else if (pose == "palm" && i < 0)
            {
                x = 86;
                y = 82;
            }
            else if (pose == "phone")
            {
                x = 100 + i * 19;
                y = 158;
            }
            else if (big || pose == "style")
            {
                x = 100 + i * 63;
                y = 136 + wave * 8;
            }
            else if (angry || pose == "hello" || pose == "chat")
            {
                x = 100 + i * 70;
                y = 124 + i * fast * 14;
            }
            else if (walk)
                y += wave * i * 17;
            if (big)
            {
                x = 100 + i * 71;
                y = 106 + wave * 5;
                L(ink, 100 + i * 43, 150, x, 155, 28);
                L(cloth, 100 + i * 43, 150, x, 155, 19);
                O(skin, x, 144, 16, 17, 4);
                L(ink, x, 144, x, y, 23);
                L(skin, x, 144, x, y, 14);
            }
            else
            {
                if (rush >= 2)
                    y += Math.Sin(t * 45) * 7;
                L(ink, 100 + i * 41, 150, x, y, 26);
                L(cloth, 100 + i * 41, 150, x, y, 17);
            }

            if (hand && !back && (help || peak || i == 1 || heat >= 65))
                Digit(x, y, skin);
            else
                O(skin, x, y, 13, 14, 4);
        }

        if (pose == "phone")
        {
            R(ink, 82, 120, 36, 57, 6, 3);
            R(mint, 86, 124, 28, 44, 4);
            Text("♥", 92, 135, 17, pink);
        }

        V4Effects(u);
        d.Pop();
        d.Pop();
        d.Pop();
        d.Pop();
        d.Pop();
        if (dead)
            Ghost(u);
        if (s.bar && s.temper)
        {
            R(ink, 44, 2, 112, 12, 6);
            R(heat > 70 ? pink : mint, 47, 5, 106 * heat / 100, 6, 3);
        }

        d.Pop();
    }
}
