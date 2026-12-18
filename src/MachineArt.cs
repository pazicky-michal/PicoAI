using System;
using System.Windows;
using System.Windows.Media;
using System.Globalization;

partial class Basket
{
    public int mode, cycle;
    public double progress, angle;
    public bool loaded, brewing;
    public Art guest;
    DrawingContext g;
    const string ink = "#161427", shell = "#D9DEF6", metal = "#8685B5", white = "#F6FAFF", foam = "#CBF9FF", mint = "#58FBDC";
    void Box(string c, double x, double y, double w, double h, double r, double border = 0)
    {
        g.DrawRoundedRectangle(Art.B(c), border == 0 ? null : new Pen(Art.B(ink), border), new Rect(x, y, w, h), r, r);
    }

    void Dot(string c, double x, double y, double r, double h)
    {
        g.DrawEllipse(Art.B(c), null, new Point(x, y), r, h);
    }

    void Stroke(string c, double x, double y, double a, double b, double w)
    {
        g.DrawLine(new Pen(Art.B(c), w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, new Point(x, y), new Point(a, b));
    }

    void Letter(string c, string v, double x, double y, double size)
    {
        g.DrawText(new FormattedText(v, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI Bold"), size, Art.B(c), 1), new Point(x, y));
    }

    void Mini(double x, double y, double radius, double spin)
    {
        if (guest == null)
            return;
        g.PushTransform(new RotateTransform(spin, x, y));
        g.DrawRectangle(new VisualBrush(guest) { Stretch = Stretch.Uniform }, null, new Rect(x - radius, y - radius * 1.2, radius * 2, radius * 2.4));
        g.Pop();
    }

    void DrawMachine(DrawingContext dc)
    {
        g = dc;
        g.PushTransform(new ScaleTransform(ActualWidth / 104, ActualHeight / 128));
        g.PushTransform(new TranslateTransform(shake, 0));
        Dot("#450B0928", 52, 120, 47, 5);
        if (mode == 4 || mode == 5)
        {
            Portal(mode == 4 ? "#38D8FF" : "#FF933E");
        }
        else if (mode == 6)
            Cup(51, 63, 1.8);
        else
        {
            Box(ink, 15, 111, 15, 11, 4);
            Box(ink, 73, 111, 15, 11, 4);
            Box(lit ? mint : ink, 4, 7, 96, 112, 13);
            Box(mode == 3 ? "#AF80FF" : shell, 8, 11, 88, 104, 10);
            Box("#31000033", 85, 15, 9, 97, 5);
            Stroke(white, 15, 14, 73, 14, 2);
            if (mode == 1)
                Wash();
            else if (mode == 2)
                Freeze();
            else
                Coffee();
        }

        g.Pop();
        g.Pop();
    }

    void Wash()
    {
        Box(metal, 14, 20, 29, 12, 3);
        Stroke(white, 20, 25, 36, 25, 2);
        Dot(ink, 53, 26, 8, 8);
        Dot(white, 53, 26, 5, 5);
        Stroke(ink, 53, 26, 55, 22, 2);
        Box(ink, 65, 19, 23, 14, 4);
        Letter(cycle == 3 ? "#FF6A9B" : mint, cycle == 0 ? "—" : Math.Ceiling(cycle * 5 * (1 - progress)).ToString() + "s", 69, 20, 8);
        Dot(metal, 51, 73, 37, 37);
        Dot(ink, 51, 73, 34, 34);
        Dot("#32466E", 51, 73, 29, 29);
        g.PushClip(new EllipseGeometry(new Point(51, 73), 29, 29));
        double phi = t * (cycle == 3 ? 24 : cycle == 2 ? 11 : 3);
        for (int i = 0; i < 12; i++)
        {
            double q = i * Math.PI / 6 + (loaded && cycle != 0 ? phi : 0);
            Dot("#99A0DA", 51 + 25 * Math.Cos(q), 73 + 25 * Math.Sin(q), 1.6, 1.6);
        }

        if (loaded)
        {
            double r = cycle == 0 ? 0 : cycle == 3 ? 14 : cycle == 2 ? 11 + 5 * Math.Sin(t * 5) : 7;
            Mini(51 + r * Math.Sin(phi), 73 + r * Math.Cos(phi), cycle == 3 ? 14 : 18, cycle == 0 ? 0 : phi * 57.296);
            if (cycle != 0)
                for (int j = 0; j < 20; j++)
                {
                    double u = (t * (cycle + 1) * .19 + j * .373) % 1;
                    Dot("#BBBCF4FF", 25 + (j * 13 % 52) + 4 * Math.Sin(t + j), 104 - u * 22, 3 + j % 3, 3 + j % 3);
                }
        }

        g.Pop();
        double width = 32 * (1 - .82 * open);
        double center = 19 + width;
        g.DrawEllipse(Art.B("#4229CCFF"), new Pen(Art.B("#A4B5DB"), 4), new Point(center, 73), width, 32);
        Stroke("#B6FFFFFF", center - width * .64, 63, center - width * .38, 55, 3);
        Box(white, center + width - 4, 66, 7, 14, 3, 1);
        if (cycle >= 2)
            for (int i = 0; i < 8; i++)
            {
                double f = (t * 1.8 + i * .27) % 1;
                Dot("#B5E4FDFF", 11 + i * 12, 113 - f * 92, 2 + i % 4, 2 + i % 4);
            }
    }

    void Freeze()
    {
        Box("#214B72", 14, 18, 75, 90, 6, 2);
        Box("#8BE1FF", 18, 22, 66, 80, 5);
        for (int j = 0; j < 6; j++)
        {
            double x = 23 + j * 11;
            Stroke(white, x, 24, x, 31 + 5 * (j % 3), 4);
        }

        if (loaded)
        {
            Mini(51 + Math.Sin(t * 40) * 1.6, 64, 28, 0);
            Box("#7081DFFF", 19, 99 - progress * 70, 64, progress * 70, 6);
        }

        double w = 77 - 67 * open;
        Box("#AA98DCFF", 13, 18, w, 91, 5, 2);
        if (w > 41)
        {
            Box(ink, 21, 24, 46, 16, 5);
            Letter(mint, "−" + (int)(18 + progress * 52) + " °C", 26, 25, 10);
            Letter(white, "❄", 30, 52, 30);
        }

        Stroke(white, 9 + w, 44, 9 + w, 78, 4);
        for (int i = 0; i < 10; i++)
        {
            double f = (t * .42 + i * .21) % 1;
            Dot("#6AE3FAFF", 19 + i * 7 + Math.Sin(t + i) * 6, 111 - 25 * f, 2 + f * 7, 2 + f * 5);
        }
    }

    void Coffee()
    {
        Box(ink, 15, 19, 73, 26, 6);
        Letter(white, "ESPRESSO", 20, 26, 8);
        Dot(mint, 75, 32, 8, 8);
        Dot(ink, 75, 32, 4, 4);
        Box("#332844", 16, 50, 70, 55, 6);
        Box(metal, 31, 46, 42, 13, 4, 2);
        Box(ink, 45, 57, 13, 8, 2);
        if (brewing)
        {
            Stroke("#BE713C", 51, 65, 51, 90, 3);
            Cup(51, 94, .86);
        }
        else
            Letter(mint, "☕   +", 29, 66, 19);
        for (int i = 0; i < 7; i++)
            Stroke("#82819E", 24 + i * 9, 108, 27 + i * 9, 108, 3);
    }

    void Cup(double x, double y, double z)
    {
        g.PushTransform(new TranslateTransform(x, y));
        g.PushTransform(new ScaleTransform(z, z));
        Dot(ink, 17, 1, 11, 10);
        Dot(white, 17, 1, 9, 8);
        Dot("#553653", 17, 1, 5, 4);
        Box(white, -18, -10, 36, 25, 10, 2);
        Dot(ink, 0, -8, 19, 6);
        Dot("#8B462A", 0, -8, 16, 4);
        Letter("#8953F2", "♥", -5, -5, 12);
        Stroke(shell, -20, 16, 20, 16, 3);
        for (int i = -1; i <= 1; i++)
            for (int j = 0; j < 4; j++)
                Dot("#9DFFFFFF", i * 8 + Math.Sin(t * 6 + j) * 2, -14 - j * 4 + Math.Cos(t * 4 + i), 1.8, 3);
        g.Pop();
        g.Pop();
    }

    void Portal(string color)
    {
        g.PushTransform(new RotateTransform(angle, 52, 64));
        Dot("#D00C0B24", 52, 64, 42, 46);
        for (int k = 0; k < 4; k++)
        {
            double r = 43 - k * 7;
            g.DrawEllipse(null, new Pen(Art.B(color), k == 0 ? 4 : 1), new Point(52, 64), r, r);
            for (int j = 0; j < 6; j++)
            {
                double p = t * (1 + k * .7) + j * 1.047;
                Dot(j == 0 ? white : color, 52 + r * Math.Cos(p), 64 + r * Math.Sin(p), 3 - k * .4, 3 - k * .4);
            }
        }

        Stroke(white, 38, 64, 76, 64, 4);
        Stroke(white, 76, 64, 65, 53, 4);
        Stroke(white, 76, 64, 65, 75, 4);
        g.Pop();
    }
}

partial class Art
{
    public bool cube, amok, soaked, sock, help, stare, blanket, drinking, pillow, flopLeft;
    public int cracks, rush;
    public double blue, deathClock = -1;
    public void CopyEffects(Art a)
    {
        cube = a.cube;
        amok = a.amok;
        soaked = a.soaked;
        sock = a.sock;
        help = a.help;
        stare = a.stare;
        blanket = a.blanket;
        drinking = a.drinking;
        pillow = a.pillow;
        cracks = a.cracks;
        rush = a.rush;
        blue = a.blue;
        deathClock = a.deathClock;
        flopLeft = a.flopLeft;
    }

    void V4Effects(double u)
    {
        if (amok && !cube && !stare)
        {
            L(pink, 120, 43, 127, 49, 3);
            L(pink, 127, 49, 134, 42, 3);
            L(pink, 127, 49, 129, 55, 3);
            for (int i = -1; i <= 1; i++)
            {
                double x = 100 + i * 70;
                for (int j = 0; j < 3; j++)
                    L(ink, x - 6 + j * 5, 122 + i * Math.Sin(t * 16) * 14, x - 6 + j * 5, 128 + i * Math.Sin(t * 16) * 14, 2);
            }
        }

        if (soaked)
        {
            for (int i = 0; i < 12; i++)
                O(i % 2 == 0 ? white : "#AAE7FCFF", 55 + i * 8, 37 + 6 * Math.Sin(i * 2), 9, 10);
            for (int i = 0; i < 7; i++)
                O("#86DEFF", 37 + i * 21, 47 + (t * 74 + i * 39) % 151, 3, 6);
            if (sock)
            {
                R("#FFC44E", 51, 41, 23, 57, 6, 3);
                R("#FFC44E", 55, 83, 39, 19, 7, 3);
                L(pink, 55, 52, 71, 52, 4);
            }
        }

        if (blanket)
        {
            R("#C53C7C", 37, 126, 126, 79, 24, 4);
            for (int i = 0; i < 6; i++)
                L("#FF985E", 55 + i * 18, 133, 55 + i * 18, 197, 4);
            for (int i = 0; i < 3; i++)
                L("#FFE294", 47, 144 + i * 22, 153, 144 + i * 22, 2);
        }

        if (drinking)
        {
            double q = Math.Min(1, u * 2);
            d.PushTransform(new TranslateTransform(0, 49 * (1 - q)));
            d.PushTransform(new RotateTransform(-28 * q, 99, 125));
            O(white, 123, 128, 12, 12, 3);
            R(white, 79, 113, 42, 34, 9, 3);
            O("#9B593C", 100, 116, 19, 5);
            Text("♥", 92, 118, 16, pink);
            O(s.skin, 76, 131, 12, 13, 3);
            d.Pop();
            d.Pop();
        }

        if (pillow)
        {
            R("#FEF6FF", 29, 132, 142, 71, 22, 4);
            Text("z Z z", 71, 147, 22, "#9157FF");
        }

        if (help)
        {
            R(white, 60, 130, 80, 38, 7, 3);
            Text("HELP", 69, 132, 23, pink);
        }

        if (rush >= 5)
            for (int j = -1; j <= 1; j++)
            {
                double x = 100 + j * 80;
                L(mint, x, 40, x + j * 11, 79, 4);
                L(white, x + j * 11, 79, x, 83, 4);
                L("#FFDA56", x, 83, x + j * 8, 110 + Math.Sin(t * 50) * 10, 4);
            }

        if (cube)
        {
            R("#5285EAFF", 9, 15, 182, 214, 21, 5);
            R("#23D7FBFF", 15, 19, 170, 201, 20);
            L(white, 22, 73, 63, 28, 5);
            L(white, 136, 208, 176, 168, 4);
            for (int i = 0; i < cracks; i++)
            {
                d.PushTransform(new RotateTransform(i * 73, 100, 122));
                L(white, 100, 122, 86, 87, 3);
                L(white, 86, 87, 110, 66, 3);
                L(white, 110, 66, 98, 35, 3);
                d.Pop();
            }
        }

        if (blanket && u < 1)
            for (int i = 0; i < 12; i++)
            {
                double x = 100 + Math.Cos(i * 2.1) * 90 * u, y = 108 + Math.Sin(i * 2.1) * 108 * u + 40 * u * u;
                L("#A2EAFF", x, y, x + 8, y - 7, 7);
            }
    }
}