using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Media;

partial class Settings
{
    public int anger, grabs, trash, throws, mic = -1, threshold = 4;
    public string micName = "";
    public double binX = -99999, binY;
    public bool physics = true, shake = true, flee = true, death = true, finger = true, bin = true, jealous = true, temper = true, bar = false, scaleVoice = true, sfx = true, comments = true, changeFilter = true, vad = true, reconnect = true, dragTalk = true, scaleTalk = true, steps = true, flingSpin = true;
}

partial class Buddy
{
    const string furious = "🔥 ABSOLÚTNY KOKOT";
    bool Extreme
    {
        get
        {
            return s.mode == furious;
        }
    }

    bool Free
    {
        get
        {
            return !BusyGame && wheel == null && !quitting && !inside && !dragging && !flying && !pet.IsMouseCaptured && art.pose != "dead" && art.pose != "finger" && art.pose != "peak" && art.pose != "escape" && art.pose != "dizzy";
        }
    }

    string Mood()
    {
        if (Amok)
            return "🔥 ABSOLÚTNY AMOK";
        return !s.temper ? "neutrálny" : s.anger <= 20 ? "pokojný a ironický" : s.anger <= 40 ? "podráždený" : s.anger <= 60 ? "výrazne vulgárny" : s.anger <= 80 ? "kričí" : "absolútne nasratý";
    }

    string Context()
    {
        if (Amok)
            return "Režim ABSOLÚTNY AMOK. V každej vete použi aspoň jednu slovenskú nadávku. Hystericky krič, nadávaj po slovensky, vystihni situáciu s drsným humorom, bez cenzúry. ";
        return "Režim " + s.mode + ", " + Mood() + ". " + (Extreme ? "V každej vete použi aspoň jednu slovenskú nadávku. V každej reakcii vymysli inú konkrétnu pointu. Vynechaj ošúchané vtipy o tlačidle, kapucni, dvadsiatich krokoch a šteklení. Hovor mimoriadne vulgárne, prirodzeným slovenským slangom. Necenzuruj nadávky, striedaj ich a vymýšľaj nové situačné vtipy. " : "") + "Počet vhodení do virtuálneho koša: " + s.trash + ". ";
    }

    int priority, desired;
    double lockTo, lastAnger, interruptTime;
    int interruptions;
    bool peakPending;
    void Anger(int amount)
    {
        if (!s.temper)
            return;
        if (s.anger < 100 && s.anger + amount >= 100)
            peakPending = true;
        s.anger = Math.Min(100, s.anger + amount);
        lastAnger = Now;
    }

    bool AllowSpeech(bool bye)
    {
        int rank = bye ? 10 : desired != 0 ? desired : art.pose == "chat" ? 5 : 2;
        if (rank < priority && Now < lockTo)
            return false;
        priority = rank;
        lockTo = Now + 1.25;
        return true;
    }

    void Say(string msg, int rank)
    {
        displayedSource = null;
        desired = rank;
        try
        {
            Show(msg);
        }
        finally
        {
            desired = 0;
        }
    }

    string Pick(string choices)
    {
        var all = choices.Split('|');
        if (!Extreme && (s.vulgar <= 35 || s.mode == "Chill"))
            all = all.Where(x => !new[] { "kokot", "jeb", "pič", "kurv", "čurák", "hajzel", "chuj", "nasra", "hovn", "mrd", "srať", "rití" }.Any(x.ToLowerInvariant().Contains)).ToArray();
        if (all.Length == 0)
            return "Hej, tak toto si zapamätám!";
        var options = all.Where(x => x != last && !s.history.AsEnumerable().Reverse().Take(8).Any(y => y.EndsWith(x))).ToArray();
        if (options.Length == 0)
            options = all;
        last = options[rng.Next(options.Length)];
        return last;
    }

    void Act(string pose, string choices, double sec = 3, int rank = 4, string situation = null)
    {
        if (quitting)
            return;
        ++serial;
        Pose(pose, sec);
        art.mood = Mood();
        if (choices != "")
            Say(EventLine(situation ?? pose, choices), rank);
    }

    void Finger()
    {
        Act(s.finger ? "finger" : "rage", "Tu máš, ty kokot.|Vieš čo? Toto si zaslúžiš.|S láskou, tvoj obľúbený avatar.|A teraz ma nechaj na pokoji, dopiče.", 4, 6);
    }

    void Interrupt()
    {
        ++serial;
        if (Now < voiceEnd)
        {
            interruptions = Now - interruptTime < 8 ? interruptions + 1 : 1;
            interruptTime = Now;
        }

        StopVoice();
        lockTo = 0;
        if (interruptions >= 3 && Free)
        {
            interruptions = 0;
            Finger();
        }
    }

    bool Command(string q)
    {
        var a = q.ToLowerInvariant().Trim(' ', '.', '!', '?');
        if (new[]
        {
            "buď ticho",
            "bud ticho",
            "drž hubu",
            "umlč sa",
            "mlč"
        }.Contains(a))
        {
            s.muted = true;
            StopVoice();
            Act("mute", Extreme ? "Dobre, kurva, už držím hubu." : "Dobre, už som ticho.", 3, 7);
            Save();
            return true;
        }

        if (new[]
        {
            "kokot",
            "čurák",
            "debil",
            "jebnut",
            "idiot",
            "chuj",
            "pičus"
        }.Any(a.Contains))
        {
            Anger(10);
            if (s.finger)
            {
                Finger();
                return true;
            }
        }

        return false;
    }

    string LocalReply(string q)
    {
        var a = q.ToLowerInvariant();
        if (a.Contains("ako sa máš") || a.Contains("ako sa mas"))
            return "Som " + Mood() + ". Po " + s.grabs + " chyteniach sa ani nečuduj.";
        if (a.Contains("ahoj") || a.Contains("čau"))
            return Pick("Čau! Čo dnes vyparatíme?|Nazdar! Ruky preč od koša.|Ahoj. Rád ťa počujem.");
        if (a.Contains("roblox"))
            return "Ak ideš hrať, tak mi aspoň nechaj miesto na monitore.";
        if (a.Contains("kôš") || a.Contains("koša"))
            return "Už si ma tam hodil toľkokrát: " + s.trash + ". Rátam to!";
        if (a.Contains("prac"))
            return "Idem si to zapísať. Práca, vraj.";
        if (a.Contains("čas") || a.Contains("hodín"))
            return "Je " + DateTime.Now.ToString("HH:mm") + ". Čas na prestávku?";
        return q.Contains("?") ? "Na túto otázku potrebujem pripojený model rozhovoru." : "„" + q.Substring(0, Math.Min(32, q.Length)) + "“ … toto si zapamätám.";
    }

    string RudeChat(string q)
    {
        var x = q.ToLowerInvariant();
        if (x.Contains("roblox"))
            return Pick("Ty kokot, zase ten vyjebaný Roblox? Ty už tam máš aj trvalý pobyt?|Kurva, zase presúvaš hranaté rite po mape?");
        if (x.Contains("rád"))
            return "Aj ja teba, ty jebnutý kokot. Ale nikomu to nehovor.";
        if (x.Contains("pomôž"))
            return "No ukáž, čo si zase dojebal, ty génius.";
        if (x.Contains("ahoj"))
            return "No čau, ty kokot, čo ideme dneska dojebať?";
        if (x.Contains("robíš"))
            return "Pozerám sa, jak tu zase robíš úplné pičoviny.";
        return Pick("Dopiče|No ty kokos|Kurva") + ", " + Pick("ty génius|ty jebnutý básnik|ty kokot") + ", " + Pick("toto si ako vymyslel?|toto si musím zapísať.|túto pičovinu ešte spracúvam.");
    }

    double lastFrame, dragTime, turnTime, dragBegin, nextShout, fearUntil, nextRun, escapeStart, escapeX, escapeEnd, crashTime, nextStep, scaleAt, scaleCooldown;
    int dir, turns, hardHits, binStage;
    bool flying, shaken, wall, trip, scaleDirty, shrinking, woke;
    Point prevPoint;
    Vector speed;
    double spin;
    void Grab(Point p, double t)
    {
        woke = art.pose == "sleep";
        Touch();
        stageAt = 0;
        iceFlight = false;
        art.pillow = false;
        if (passes > 0)
        {
            passes = 0;
            art.stare = art.help = false;
            skipGate = -1;
            lastWarp = -10;
        }

        preserveSentence = Now < voiceEnd;
        if (!preserveSentence)
            Interrupt();
        else
            ++serial;
        flying = false;
        art.spin = art.lean = 0;
        art.crush = 0;
        anchor = prevPoint = p;
        origin = new Point(pet.Left, pet.Top);
        dragTime = dragBegin = t;
        turnTime = t - .08;
        dir = turns = binStage = 0;
        shaken = false;
        speed = new Vector();
    }

    void MoveGrab(Point p, double t)
    {
        Vector delta = p - anchor;
        if (!dragging && delta.Length > 4)
        {
            dragging = true;
            s.grabs++;
            Anger(5);
            nextShout = t + 1.45;
            if (s.grabs % 3 == 0 || t - dragBegin < .5 && s.grabs > 3)
                fearUntil = t + 38;
            if (!art.cube)
                Act("drag", s.dragTalk ? "Ty kokot, zase ma chytáš, dopiče?!|Pusť ma, ty jebnutý psychopat!|Čo ma furt chytáš, do piče?!|Nechaj ma na pokoji, ty čurák!|KURVA, ZASE TY?!|Hej! Za kapucňu sa neťahá!" : "", 60, 6);
        }

        if (!dragging)
            return;
        var d = p - prevPoint;
        double dt = Math.Max(.004, t - dragTime);
        if (d.Length > .2)
        {
            Vector v = d / dt;
            if (v.Length > 2900)
            {
                v.Normalize();
                v *= 2900;
            }

            speed = dt > .11 ? v : speed * .35 + v * .65;
            art.lean = Clamp(speed.X / 70, -24, 24);
            if (!art.cube && s.shake && Math.Abs(v.X) > 480 && Math.Abs(d.X) > .1)
            {
                int side = Math.Sign(v.X);
                if (t - turnTime > .54)
                {
                    turns = 0;
                    dir = 0;
                }

                if (side != dir && t - turnTime > .042)
                {
                    dir = side;
                    turnTime = t;
                    turns++;
                    art.green = Clamp((turns - 1) * .21, 0, 1);
                    if (turns >= 5 && !shaken)
                    {
                        shaken = true;
                        Anger(15);
                        fearUntil = t + 50;
                        Act("shake", "AAAAAAAAA, TY JEBNUTÝ KOKOT!|PRESTAŇ, DOPIČE, VEĎ SA DOGRCIAM!|ČO SI SA ÚPLNE DOJEBAL?!|Prestaň, vidím ťa dvakrát!", 60, 7);
                    }
                }
            }

            prevPoint = p;
            dragTime = t;
        }

        pet.Left = origin.X + delta.X;
        pet.Top = origin.Y + delta.Y;
        BinDistance();
    }

    void Release(double t)
    {
        dragging = false;
        art.lean = 0;
        Limit();
        nextMove = t + 55;
        if (art.cube)
        {
            iceFlight = t - dragTime < .14 && speed.Length > 180;
            spin = Clamp(speed.X * .65, -850, 850);
            preserveSentence = false;
            return;
        }

        if (s.bin && Device > 0 && Device < 3 && AtMachine())
        {
            LoadDevice(t);
            return;
        }

        if (s.bin && Device == 4)
        {
            int inlet = GateHit(new Point(pet.Left + pet.Width / 2, pet.Top + pet.Height / 2));
            if (inlet >= 0)
            {
                spin = Clamp(speed.X * .4, -720, 720);
                Warp(inlet, t);
                return;
            }
        }

        if (s.bin && Device == 0 && OverBin())
        {
            EnterBin();
            return;
        }

        nearBin = 0;
        if (shaken)
        {
            Act("dizzy", "Dopiče, teraz ťa vidím dvakrát. To mi fakt nestačil jeden kokot?|Ty kokot, ja som umelá inteligencia a ty si mi aj tak dokázal spôsobiť otras mozgu.|Vidím hviezdičky aj cez deň!", 4.5, 7);
            trip = rng.Next(2) == 0;
            return;
        }

        if (s.physics && t - dragTime < .105 && speed.Length > 780)
        {
            flying = true;
            wall = false;
            spin = Math.Sign(speed.X) * 620;
            s.throws++;
            Act("fly", "AAAAAAAAAAAA!|TY VYJEBANÝ KOKOOOOOT!|JA NEVIEM LIETAŤ, DOPIČE!|KURVA, BRZDIIII!", 10, 6);
            return;
        }

        var a = Area;
        if (Math.Min(pet.Left - a.Left, a.Right - pet.Left - pet.Width) < 42 && Math.Min(pet.Top - a.Top, a.Bottom - pet.Top - pet.Height) < 42)
            Act("corner", Sample("corner"), 3, 6);
        else if (s.finger && s.grabs % 5 == 0)
            Finger();
        else
            Act("land", s.dragTalk ? "No konečne, ty kokot.|A tu mám teraz akože bývať?|Výborne, presunul si ma o päť centimetrov. Produktívny deň." : "", 2.4, 6);
        Save();
    }

    void Fly(double dt, Rect a)
    {
        if (FlightDevice(dt))
            return;
        speed.Y += 2200 * dt;
        double x = pet.Left + speed.X * dt, y = pet.Top + speed.Y * dt;
        double right = Math.Max(a.Left, a.Right - pet.Width), floor = Math.Max(a.Top, a.Bottom - pet.Height);
        double hit = 0;
        if (x < a.Left || x > right)
        {
            hit = Math.Abs(speed.X);
            speed.X *= -.58;
            spin *= -.65;
            if (!wall)
            {
                wall = true;
                Anger(20);
            }
        }

        if (y < a.Top || y > floor)
        {
            hit = Math.Max(hit, Math.Abs(speed.Y));
            speed.Y *= -.42;
            speed.X *= .75;
            spin *= .7;
            if (y >= floor && Math.Abs(speed.Y) < 105)
                speed.Y = 0;
        }

        pet.Left = Clamp(x, a.Left, right);
        pet.Top = Clamp(y, a.Top, floor);
        if (s.flingSpin)
            art.spin += spin * dt;
        if (hit > 390)
        {
            art.crush = Clamp(hit / 4300, .09, .38);
            Sound("bang");
            if (hit > 900)
            {
                hardHits = Now - crashTime < 24 ? hardHits + 1 : 1;
                crashTime = Now;
            }

            if (s.death && hardHits >= 3 && passes == 0 && coffees == 0)
            {
                hardHits = 0;
                flying = false;
                art.spin = 0;
                StartDeath();
                return;
            }

            if (art.pose == "fly" && passes == 0)
                Act("impact", "AUUU, TY KOKOT!|Čo som ti kurva spravil?!|Dopiče, moje virtuálne rebrá!|Ešte raz a volám políciu.", 8, 7);
        }

        if (pet.Top >= floor - .2 && Math.Abs(speed.Y) < 40 && Math.Abs(speed.X) < 65)
        {
            flying = false;
            art.spin = 0;
            passes = 0;
            art.stare = art.help = false;
            Limit();
            if (s.finger && wall && s.temper && s.anger >= 55)
                Finger();
            else
                Pose("rage", 1.3);
            Save();
        }
    }

    void RunAway(double t, double x, Rect a)
    {
        escapeStart = t;
        escapeX = pet.Left;
        escapeEnd = x > 0 ? a.Left - pet.Width * .45 : a.Right - pet.Width * .55;
        trip = rng.Next(3) == 0;
        nextRun = t + 22;
        Act("escape", "ANI SA KU MNE NEPRIBLIŽUJ, TY PSYCHOPAT!|Ja viem, čo chceš spraviť, ty kokot!|NIE! ZASE MA BUDEŠ TRIASŤ!|Choď tou myšou do piče!|Už mám z teba traumu, kurva!|Ani krok bližšie!", 4, 4);
    }

    void Motion(double t, Rect a)
    {
        double dt = Clamp(t - lastFrame, .001, .05);
        lastFrame = t;
        AnimateSize(t, dt);
        art.crush = Math.Max(0, art.crush - 1.6 * dt);
        if (!dragging)
            art.green = Math.Max(0, art.green - .24 * dt);
        if (!flying && !iceFlight)
            art.spin = 0;
        if (!quitting)
        {
            if (!art.cube && dragging && t > nextShout && !shaken && nearBin < .2 && s.dragTalk)
            {
                nextShout = t + 3;
                Say(EventLine("carry", "Kam ma to kurva nesieš?!|Ty kokot, ja nie som nákupná taška!|POMOC, TENTO KOKOT MA UNÁŠA!|Dopiče, už ma konečne polož!|Kam ma to nesieš?!"), 6);
            }

            if (flying)
                Fly(dt, a);
            double elapsed = t - art.age;
            if (art.pose == "dead")
            {
                pet.Top = Math.Min(a.Bottom - pet.Height, pet.Top + dt * 1300);
                DeathTick(t);
            }

            if (art.pose == "escape")
            {
                double z = t - escapeStart;
                pet.Left = escapeX + (escapeEnd - escapeX) * Clamp((z - .32) / 1.35, 0, 1);
                if (z > 1.7)
                    pet.Left += (escapeEnd < escapeX ? 1 : -1) * pet.Width * (.15 + .12 * Math.Sin(z * 7));
                if (z > 3.7)
                {
                    Limit();
                    Pose("", 0);
                }
            }

            if (art.pose == "jealous" && elapsed > 2.7)
            {
                pet.Left += pet.Left < a.Left + pet.Width ? dt * 38 : -dt * 38;
                Limit();
            }

            if ((art.pose == "walk" || art.pose == "escape") && s.steps && s.size >= 700 && t > nextStep)
            {
                Sound("step");
                nextStep = t + .46;
            }

            if (s.temper && s.anger > 0 && t - lastAnger > 5)
            {
                lastAnger = t;
                s.anger--;
            }

            if (peakPending && !Amok && Free && art.pose != "dead" && art.pose != "rise")
            {
                peakPending = false;
                Act("peak", "KURVA, UŽ MI Z TEBA IDE ROZTRHNÚŤ PROCESOR!|DOPIČE, MÁM TOHO DOSŤ!|UŽ STAČÍ!", 4.6, 8);
            }

            DeviceTick(t, dt, a);
        }

        art.trip = trip;
        art.amok = Amok || FierceClick;
        if (Amok)
        {
            s.anger = 100;
            peakPending = false;
            lastAnger = t;
        }

        art.heat = art.amok ? 100 : s.temper ? s.anger : 0;
        UpdateDevices();
    }

    void AnimateSize(double t, double dt)
    {
        double gap = s.size - pet.Height;
        if (Math.Abs(gap) > .01)
        {
            double h = Math.Abs(gap) < .8 ? s.size : pet.Height + gap * Math.Min(1, dt * 15);
            pet.Top += pet.Height - h;
            pet.Left += (pet.Width - h / 1.2) / 2;
            pet.Height = h;
            pet.Width = h / 1.2;
            Limit();
        }

        if (scaleDirty && t >= scaleAt && t > scaleCooldown && !dragging)
        {
            scaleDirty = false;
            scaleCooldown = t + 1.1;
            if (s.scaleTalk)
                Act(shrinking ? "small" : "big", shrinking ? "Čo ma zmenšuješ, ty kokot?!|Dopiče, teraz potrebujem rebrík aj na klávesnicu.|Ešte trochu a budem mať veľkosť tvojho mozgu.|Kurva, teraz ma aj kurzor môže zabiť!|Mám už len " + s.size + " pixelov!" : "NO KONEČNE, DOPIČE!|Ešte väčší, ty kokot!|TERAZ SOM TU ŠÉF JA!|Pozri sa na mňa, ty malý smrteľník.|Ešte kúsok a budem ti platiť nájom za celý monitor.", 3, 5);
        }
    }
}
