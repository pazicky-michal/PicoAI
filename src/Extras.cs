using System;
using System.Windows.Media;

partial class Art
{
    public double green, lean, spin, crush, heat, shrink = 1;
    public bool trip;
    public void CopyMotion(Art a)
    {
        CopyEffects(a);
        green = a.green;
        lean = a.lean;
        spin = a.spin;
        crush = a.crush;
        heat = a.heat;
        trip = a.trip;
        shrink = a.shrink;
    }

    void Digit(double x, double y, string skin)
    {
        R(skin, x - 5, y - 36, 10, 35, 5, 4);
        R(skin, x - 16, y - 10, 32, 25, 9, 4);
        for (int n = -1; n <= 1; n++)
            R(skin, x + n * 9 - 4, y - 10, 9, 14, 4, 2);
        L(ink, x - 12, y + 4, x - 2, y + 7, 2);
    }

    void Ghost(double u)
    {
        double amount = Math.Max(0, Math.Min(1, Math.Min((u - .42) * 1.3, (4.8 - u) * 1.25)));
        d.PushOpacity(amount * .88);
        d.PushTransform(new TranslateTransform(12 * Math.Sin(t * 4), 112 * (1 - amount) + 5 * Math.Cos(t * 3)));
        P("#D4FFF6", "M65,88 L65,49 C65,5 135,5 135,49 L135,88 118,77 100,90 83,77 Z", 3);
        for (int i = -1; i <= 1; i++)
            O(ink, 100 + i * 14 + dx * 4, 46 + dy * 5, 5, 8);
        O(ink, 100, 64, 5, 7);
        d.Pop();
        d.Pop();
    }

    void Extras(double u, bool jealous, bool peak)
    {
        if (green > .07)
            for (int i = 0; i < 4; i++)
            {
                double a = t * 5 + i * 1.57;
                Text("★", 89 + 68 * Math.Cos(a), 10 + 12 * Math.Sin(a), 23, "#FFDC42");
            }

        if (jealous)
        {
            P(pink, "M97,34 Q55,10 80,5 Q88,2 94,11 L90,18 98,22Z", 2);
            P(pink, "M105,34 L107,21 99,17 105,9 Q120,-1 125,12 Q128,21 105,34Z", 2);
            if (u < 2.65)
            {
                for (int i = -1; i <= 1; i++)
                    O("#60DAFE", 100 + i * 30, 104 + u * 52 % 26, 4, 8);
                if (u > 1.1)
                    P(white, "M50,111 L79,101 100,129 67,140Z", 2);
            }
        }

        if (peak || heat >= 95)
            for (int j = -1; j <= 1; j++)
                for (int i = 0; i < 4; i++)
                {
                    double z = (u * 70 + i * 16) % 62;
                    O("#CCFFFFFF", 100 + j * (78 + Math.Sin(z * .15) * 7), 89 - z, 4 + z * .12, 5 + z * .12);
                }

        if (pose == "banana")
        {
            P("#FCE35E", "M103,31 Q71,10 55,55 Q75,39 98,42 Q125,38 128,66 Q145,19 109,32 L115,14 107,11 Z", 3);
        }

        if (pose == "rise" || pose == "banana")
            for (int i = 0; i < 6; i++)
                O("#99FBE8CA", 100 + (i % 2 == 0 ? 1 : -1) * (57 + (u * 50 + i * 8) % 34), 180 - i * 9, 4, 4);
    }
}