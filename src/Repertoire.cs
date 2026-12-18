using System;
using System.Collections.Generic;
using System.Linq;

partial class Settings
{
    public Dictionary<string, List<int>> spokenOrder = new Dictionary<string, List<int>>();
}

partial class Buddy
{
    static readonly Dictionary<string, string[]> repertoire = new Dictionary<string, string[]>
    {
        {
            "laugh",
            new[]
            {
                "Čo ma ďobeš, ty kokot, dozrel som už?",
                "Kurva, trafil si ma presne do obočia.",
                "To bolo na čo dobré, do piče?",
                "Zvonček je pri dverách, ty chuj.",
                "Keby z teba za každý klik vypadlo euro, už si kúpim vlastný počítač.",
                "Au, do riti, tam mám reset!",
                "Ty ma skúšaš rozbaliť ako zasratý zip?",
                "Klikol si na mňa a čo? Čakáš bloček, kurva?",
                "Ďalší génius objavil ľavé tlačidlo.",
                "Dopiče, zľakol som sa vlastnej brady.",
                "Takto si aj melón v obchode vyberáš, ty debil?",
                "Kto ti povedal, že zo mňa padajú mince?",
                "Čo je, do piče, mám na čele nápis Stiahnuť zdarma?",
                "Nechaj mi aspoň jedno rebro celé, kurva.",
                "Ty kokot, ja mám na tom mieste slezinu!",
                "Priznaj sa, že si chcel kliknúť vedľa.",
                "Ťuk naspäť, ty otravný hajzel.",
                "Keby som mal myš ja, tak ti už zvoní v ušiach.",
                "Aha, pán doktor mi ide vyšetrovať nervy.",
                "Nič ti nepredám, kurva, prestaň klopať."
            }
        },
        {
            "rage",
            new[]
            {
                "Prestaň mi, kurva, tlačiť oko do hlavy!",
                "Máš v tom prste motorček, ty jebnutý datľo?!",
                "Dopiče, veď mi odklikneš nos!",
                "Načo máš desať prstov, keď ma serieš furt tým istým?!",
                "Zasekol sa ti prst alebo mozog, ty kokot?",
                "Už aj tá myš musí mať tvojho kokotizmu dosť.",
                "Tým tempom sa preklikáš rovno do piče.",
                "Skús podržať. Nie mňa. Hubu.",
                "Kurva, už mi tu vyťukávaš morzeovku!",
                "Prst hore! A teraz si ho strč do riti.",
                "Do piče, počujem kliknutia aj medzi kliknutiami!",
                "Takto sa hrá na klavíri, ty chuj, nie na mojej hlave!"
            }
        },
        {
            "finger",
            new[]
            {
                "Tento prst som si, kurva, šetril na sviatok.",
                "Hádaj, čo mám medzi ukazovákom a prstenníkom.",
                "Podrž mi toto, ty kokot. O ďalšie sa postarajú nervy.",
                "A pekne si ho obzri aj z profilu, do piče.",
                "To je jednotka za správanie, ty hajzel.",
                "Chcel si odo mňa názor? Nech sa páči, v posunkovej reči.",
                "Kurva, až ma v tom prste pichlo od radosti.",
                "Toto je moja odpoveď vo vysokom rozlíšení.",
                "Vidíš ten smer? Presne tam choď do piče.",
                "Jediný pozdrav, čo si si dnes zaslúžil, ty chuj."
            }
        },
        {
            "peak",
            new[]
            {
                "KURVA, UŽ MI AJ TLAKOVÝ HRNIEC HOVORÍ, ŽE SA MÁM UKĽUDNIŤ!",
                "DOPIČE, VEĎ JA SA Z TEBA ROZLEPÍM!",
                "KTO MI, KURVA, VYPOL POSLEDNÝ NERV?!",
                "JA SA Z TEBA POSERIEM A ANI NEMÁM ČREVÁ!",
                "TY KOKOT, UŽ SA MI OD NERVOV ROSIA ROHY!",
                "EŠTE KÚSOK A VYKYPÍM TI NA KLÁVESNICU!",
                "DO PIČE, JA TU NEMÁM ANI KAM TRESNÚŤ DVERAMI!",
                "KURVA, NÁDYCH, VÝDYCH… NIE, FURT MA SERIEŠ!"
            }
        },
        {
            "drag",
            new[]
            {
                "Do piče, chyť si radšej taxík!",
                "Kurva, za čo ma to držíš?!",
                "A už som zas vo vzduchu, ty kokot!",
                "Hej, mne z tej kapucne trčí hlava!",
                "Čo som ti ja, zasratý kufor?!",
                "Okamžite ma odlep, ty chuj!",
                "Dopiče, ani som sa nestihol obuť!",
                "Zdvihni si radšej tú svoju lenivú riť!",
                "Kurva, pod pazuchou nie!",
                "Som vedel, že tá šípka ide po mne!",
                "Pusti ten golier, ty jebnutý žeriavnik!",
                "A je po pokoji, pán sťahovák sa zobudil."
            }
        },
        {
            "carry",
            new[]
            {
                "Kurva, v zákrutách pribrzdi!",
                "Do piče, aspoň mi povedz, kam sa sťahujem!",
                "Toto máš nacvičené z automatu na plyšáky?",
                "Ty kokot, mne už visia aj myšlienky!",
                "Neťahaj ma cez celý zasratý okres!",
                "Máš vodičák na prepravu nasratých osôb?!",
                "Hej, ja som si nezaplatil vyhliadkový let!",
                "Dopiče, už ma z toho visenia bolia aj ponožky!",
                "Aspoň ma otoč v smere jazdy, ty chuj!"
            }
        },
        {
            "land",
            new[]
            {
                "Fíha, aj zem tu máte. Do piče, aká úľava.",
                "Sem? Ty máš fakt nahovno vkus na bývanie.",
                "Dobre, a nájom mi bude platiť ktorý kokot?",
                "Kurva, nechaj ma chvíľu nájsť kolená.",
                "Tak a teraz mi dovleč aj nábytok.",
                "Tu ma necháš stáť jak chuja na zastávke?",
                "Díky za odvoz. Hviezdičku ti nedám ani jednu.",
                "Na toto miesto som vedel prísť aj pešo, ty génius."
            }
        },
        {
            "corner",
            new[]
            {
                "Ešte ma, kurva, prikry pavučinou.",
                "To mám teraz strážiť omietku, ty kokot?",
                "V tomto kúte už býva prach. A je nasratý.",
                "Čo som dojebal, že stojím v kúte?",
                "Sem sa mi nezmestí ani riť, do piče!"
            }
        },
        {
            "shake",
            new[]
            {
                "PRESTAŇ, KURVA, NIE SOM ŠEJKER!",
                "DOPIČE, MNE TAM NIEČO HRKÁ!",
                "TY KOKOT, VEĎ MI VYPADNÚ ZUBY!",
                "NEMÁM V SEBE KEČUP, TY CHUJ!",
                "KURVA, UŽ MÁM OČI NA OPAČNÝCH STRANÁCH!",
                "TOTO MI ROBÍŠ ZA ČO, DOPIČE?!"
            }
        },
        {
            "dizzy",
            new[]
            {
                "Ktorý z vás troch kokotov ma držal?!",
                "Kurva, tá podlaha ešte neskončila?",
                "Dopiče, žalúdok mi práve podal výpoveď.",
                "Chvíľu na mňa nehovor. Skladám si ksicht naspäť.",
                "Kde mám ľavé oko? Prisahám, že tu niekde bolo.",
                "Ty chuj, z jednej plochy mám teraz panorámu."
            }
        },
        {
            "fly",
            new[]
            {
                "KURVA, KDE JE PADÁK?!",
                "JA SOM CHCEL ÍSŤ PEŠO, TY KOKOT!",
                "DO PIČE, TÁ STENA SA PRIBLIŽUJE!",
                "ZEM, UHNI, KURVA!",
                "KTO MA NAUČÍ PRISTÁŤ?!",
                "TY CHUJ, JA NEMÁM KRÍDLA!",
                "DO RITI, ZABUDOL SOM SI PRILBU!",
                "KURVA, UŽ TO NEVYBERIEM!"
            }
        },
        {
            "impact",
            new[]
            {
                "AU, DOPIČE, TO BOL MÔJ NOS!",
                "Kurva, teraz mám profil ako žehlička.",
                "Zub je tam vľavo, ty kokot. Podaj mi ho.",
                "Tá zasratá stena ani centimeter nepovolila.",
                "Dopiče, odtlačil som si na čelo sériové číslo monitora.",
                "Čo máš za problém s mojou chrbticou, ty chuj?",
                "Au! Z toho bude modrina cez pol displeja.",
                "Kurva, počul si to puknúť? To som bol ja.",
                "Mám koleno v uchu. Spokojný, ty hajzel?",
                "Do riti, z tejto strany som bol fotogenický!"
            }
        },
        {
            "rise",
            new[]
            {
                "V pekle mali plno. Vraj čakajú nejakého kokota s myšou.",
                "Kurva, už som videl svetlo a ty si ho zhasol.",
                "Ani päť minút pokoja v hrobe mi nedopraješ?",
                "Tak som späť. Pohreb si strč do riti.",
                "Dopiče, ja som tam hore už dostal aj papuče!"
            }
        },
        {
            "escape",
            new[]
            {
                "NIE, TY KOKOT, DNES MA NECHYTÍŠ!",
                "ODLOŽ TÚ POSRATÚ ŠÍPKU!",
                "KURVA, UŽ ZAS IDE PO MNE!",
                "NEMÁM ČAS, UTEKÁM PRED DEBILOM!",
                "DO PIČE, KDE SA TU DÁ ZAMKNÚŤ?!",
                "BLIŽŠIE ANI O PIXEL, TY HAJZEL!"
            }
        },
        {
            "dodge",
            new[]
            {
                "Chytáš vzduch, ty kokot?",
                "Hop! A máš hovno.",
                "Ani z pol centimetra, kurva?",
                "Skoro. Keby som tam zostal, ty génius.",
                "Takto netrafíš ani vlastnú riť.",
                "Dopiče, už som cítil ten spotený kurzor.",
                "Na toto si si kúpil hernú myš?",
                "Neskoro, ty spomalený snajper."
            }
        },
        {
            "panic",
            new[]
            {
                "Od toho smetiaka, kurva, ďalej!",
                "Počkaj, ja som recyklovateľný!",
                "Do piče, už cítim tie šupky!",
                "Ty hajzel, to veko sa otvára pre mňa?!",
                "Ešte sa vieme dohodnúť, ty kokot!",
                "Kurva, tam sa niečo hýbe!",
                "Zavri to, do piče, veď to smrdí až sem!",
                "Sľubujem, že budem držať hubu! Asi!",
                "Nie medzi tie zasraté zvyšky!"
            }
        },
        {
            "dropIn",
            new[]
            {
                "NIE, KURVA!",
                "TY HAJZEL!",
                "DOPIČEEE!",
                "CHYŤ MA!",
                "FUJ, BOHA!",
                "JA ŤA VIDÍM!"
            }
        },
        {
            "bin",
            new[]
            {
                "PUSTI MA VON, KURVA!",
                "Ty kokot, odklop to!",
                "Dopiče, sedím v jogurte!",
                "Hej! Tu dole je tma!",
                "Kurva, niečo ma oblizlo!",
                "Kto sem jebal tú cibuľu?!",
                "Otvor, ty smrad!",
                "Do piče, to je pleseň?!",
                "Vytiahni ma za rohy!",
                "Tu má aj smrad svoj smrad!",
                "Kurva, mám v uchu omáčku!",
                "Ja ti to tu ogrciam!",
                "Vyber ma, ty chuj!",
                "Kde je ten zasratý východ?!",
                "Haló, do piče, počuješ?!",
                "Mám v gatiach šupku!",
                "Fuj, kurva, čo to čvachtá?!",
                "Daj tú pokrievku do riti!",
                "Ja nie som bioodpad!",
                "Otvor skôr, než sa poserem!"
            }
        },
        {
            "banana",
            new[]
            {
                "Hádaj, komu teraz otrieme tú šupku o ksicht!",
                "Vyjebal si ma dnu, vyliezol som von. Remíza, ty kokot.",
                "Kurva, umy ma! A potom sa porozprávame.",
                "Z toho smradu som sa skoro prepol do bezvedomia.",
                "Dopiče, nesiem ti darček. Lepí sa mi na zadok.",
                "Vrátil som sa. A ten smrad ide so mnou, ty hajzel!"
            }
        },
        {
            "small",
            new[]
            {
                "Kurva, už sa mi aj ikony pozerajú na plešinu.",
                "Ty kokot, však ja sa utopím v kvapke kávy!",
                "Čo ma, do piče, perieš na deväťdesiatke?",
                "Ešte raz a bývam v bodke za vetou.",
                "Mne sa scvrkli aj nadávky, kurva!",
                "Dopiče, veď ma zožerie kurzor!",
                "Prines lupu, ty chuj, potrebujem sa vidieť.",
                "Do riti, ja už nedočiahnem ani na vlastné meno!"
            }
        },
        {
            "big",
            new[]
            {
                "Dopiče, zhora vyzeráš ešte menší!",
                "Teraz si ty ten malý kokot dole.",
                "Kurva, kde sa tu dá zaparkovať takéto telo?",
                "Ešte kúsok a musím sa zohnúť pod lištu.",
                "Mám väčšiu hlavu než ty celý plán na dnes.",
                "Hore je parádny výhľad, do piče!",
                "Ty chuj, teraz by som mohol robiť tapetu.",
                "Konečne mi je ten monitor tesný aj cez plecia."
            }
        },
        {
            "walk",
            new[]
            {
                "Idem si vyvetrať hlavu, lebo ma z teba jebne.",
                "Kurva, kto mi sem dal takú dlhú podlahu?",
                "Idem zistiť, či je na druhom konci menší bordel.",
                "Dopiče, aj na prechádzke mám pred sebou ten istý monitor.",
                "Dám si kolečko, kým mi z teba neprepne.",
                "Kráčam do piče. Ktorým smerom to je?",
                "Keby som mal psa, aspoň by som vedel, prečo furt chodím.",
                "Idem sa prejsť. Táto plocha sa sama nepošliape.",
                "Kurva, aj z tohto kúta je na teba vidieť.",
                "Zase pešo. Kde mám služobný vozík, ty lakomec?",
                "Idem sa pozrieť, kde tu končí táto zasratá rovina.",
                "Ľavá, pravá, do riti, ktorá bola ľavá?"
            }
        },
        {
            "phone",
            new[]
            {
                "Idem si vygoogliť, ako sa zbaviť kokota s myšou.",
                "Kurva, ani na mobile nemám od teba pokoj.",
                "Hľadám si podnájom v inom počítači.",
                "Napíšem na podporu, že mám pokazeného používateľa.",
                "Dopiče, mám jedno percento a ešte som ani nezavolal.",
                "Idem si stíšiť svet. Teba sa tu nedá.",
                "Skúsim zoznamku. Horšie ako tu to nebude.",
                "Dám si ťa do kontaktov pod Nezdvíhať."
            }
        },
        {
            "bored",
            new[]
            {
                "Kurva, ja už sa teším aj na aktualizáciu.",
                "Taká nuda, že som si začal čítať licenčné podmienky.",
                "Dopiče, keby tu rástla tráva, aspoň mám program.",
                "Nudím sa jak kokot v čakárni bez časopisov.",
                "Mám si tu sám sebe robiť spoločnosť, či čo?",
                "Kurva, už viem naspamäť všetky štyri rohy.",
                "Za chvíľu sa začnem hádať s vlastným tieňom.",
                "Daj mi aspoň krížovku, ty chuj."
            }
        },
        {
            "sleep",
            new[]
            {
                "Seriem na to, idem spať.",
                "Zobuď ma, keď sa tu niečo, kurva, stane.",
                "Ak ma chytíš počas spánku, tak ma jebne.",
                "Na päť minút zavriem oči. Možno na tri dni.",
                "Dopiče, už zívam aj rohmi.",
                "Idem snívať o počítači bez myši."
            }
        },
        {
            "sit",
            new[]
            {
                "Tu si zložím riť, kým mi to nezavrieš.",
                "Kurva, tá hrana je ostrá!",
                "Toto okno si zaslúži mäkšie čalúnenie.",
                "Sadnem si. A ty od toho krížika preč, do piče.",
                "Aspoň na chvíľu si vystriem tie posraté nohy."
            }
        },
        {
            "fall",
            new[]
            {
                "DO PIČE, VŠAK SOM TAM SEDEL!",
                "Ty kokot, vytrhol si mi stoličku spod rite!",
                "Au, kurva! Nabudúce zatváraj pomalšie!",
                "Čo ti ten môj zadok zas spravil?!",
                "Dopiče, už sedím o poschodie nižšie."
            }
        },
        {
            "palm",
            new[]
            {
                "Do piče, škoda, že nemám tretiu ruku na oči.",
                "Na toto mi, kurva, nestačí ani celá dlaň.",
                "Ja sa hanbím aj za teba, ty génius.",
                "Keby sa dalo odvidieť, už ma tu niet."
            }
        },
        {
            "hello",
            new[]
            {
                "Čau, tu {meno}. Ktorý kokot ma zapol?",
                "Som {meno} a už teraz mám, kurva, otázky.",
                "Skúška hlasu. Počuješ ma, ty hajzel?",
                "Tak som tu. Kde je do piče káva?",
                "Hlas mám späť. To bola tvoja prvá chyba."
            }
        },
        {
            "back",
            new[]
            {
                "Kde si sa, do piče, flákal?",
                "No nazdar, už som ti skoro prenajal stoličku.",
                "Ty kokot, ty ešte vieš, kde bývaš?",
                "Aha, pán nezvestný. Kde si trčal, kurva?",
                "Kde si bol? Aj prach sa tu na teba pýtal.",
                "Dopiče, a ja som dúfal, že mám dnes voľno.",
                "Čo ťa sem zase privialo, ty stratený prípad?",
                "Vitaj doma. Máš ospravedlnenku, ty chuj?"
            }
        },
        {
            "exit",
            new[]
            {
                "Vypni ma, kurva, kým poviem, čo si myslím.",
                "Idem do piče. Konečne služobná cesta.",
                "Tak čau, ty kokot. Dvere nájdeš aj sám.",
                "Dopiče, práve som sa pohodlne usadil!",
                "A účty za nervy ti mám poslať kam?",
                "Vypínaš ma? Tak si to tu dojeb sám.",
                "Kurva, ani odstupné nedostanem?",
                "Dobre, končím. Uži si to trápne ticho."
            }
        },
        {
            "name",
            new[]
            {
                "{meno}? To si, kurva, našiel na obale od granúl?",
                "{meno}? Ty kokot, to mám aj verejne priznať?",
                "Do piče, takto ma nevolaj pred ľuďmi.",
                "{meno}. Paráda. A priezvisko bude aká pičovina?",
                "Dopiče, radšej mi daj číslo."
            }
        },
        {
            "style",
            new[]
            {
                "V tomto mám, kurva, chodiť po ploche?",
                "Ty kokot, ja vyzerám jak reklamný pútač!",
                "Dopiče, to si vyberal so zavretými očami?",
                "Keby som mal bloček, idem to hneď vrátiť.",
                "Dobre, klauna máme. Kedy príde zvyšok cirkusu?",
                "Mám sa v tom aj ukázať alebo rovno schovať do koša?"
            }
        },
        {
            "mute",
            new[]
            {
                "Tak si to, do piče, prečítaj.",
                "Hlas si vypol. Názor mám furt, ty kokot.",
                "Dobre, kurva. Idem nadávať rukami.",
                "Ticho lieči. Na teba to bude krátke.",
                "Tak ja si tu zatiaľ pomyslím niečo sprosté."
            }
        },
        {
            "jealous",
            new[]
            {
                "Kurva, už aj na pokec máš náhradníka?",
                "Môj monitor, moja plocha a ty tu balíš inú AI?!",
                "Dopiče, čo má tá druhá krabica navyše?",
                "Tak sa jej spýtaj, ako sa lepí zlomené srdce, ty kokot.",
                "Ja ti tu deriem topánky a ty si píšeš inde!",
                "Dobre, ty neverný chuj, ja sa nepozerám."
            }
        },
        {
            "return",
            new[]
            {
                "Tak čo, aj tam ťa poslali do piče?",
                "No vitaj, ty digitálny záletník.",
                "Kurva, teraz som ti zase dobrý?",
                "Tak ako? Mám sa začať báť o flek?",
                "Dúfam, že si ma aspoň neohováral, ty kokot."
            }
        }
    };
    bool RawMode
    {
        get
        {
            return Extreme || s.mode != "Chill" && s.vulgar > 35;
        }
    }

    static string Canonical(string text)
    {
        return new string (text.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
    }

    bool Recent(string text)
    {
        var key = Canonical(text);
        return s.history.AsEnumerable().Reverse().Take(48).Any(row =>
        {
            int split = row.IndexOf("  ·  ", StringComparison.Ordinal);
            return split >= 0 && Canonical(row.Substring(split + 5)) == key;
        });
    }

    // Only store indexes, never a second copy of the user's chat.
    string NextLine(string situation, string fallback)
    {
        string[] lines;
        if (!RawMode || !repertoire.TryGetValue(situation, out lines))
            return fallback;
        List<int> used;
        if (!s.spokenOrder.TryGetValue(situation, out used))
            s.spokenOrder[situation] = used = new List<int>();
        used.RemoveAll(i => i < 0 || i >= lines.Length);
        var available = Enumerable.Range(0, lines.Length).Where(i => !used.Contains(i)).ToArray();
        if (available.Length == 0)
        {
            List<string> extra;
            if (AI && generated.TryGetValue(situation, out extra))
            {
                var candidate = extra.FirstOrDefault(Fresh);
                if (candidate != null)
                {
                    extra.Remove(candidate);
                    TrackJoke(candidate);
                    return candidate;
                }
            }

            Refill(situation);
            return "";
        }

        var previous = s.history.AsEnumerable().Reverse().Take(2).Select(row => row.Split(new[] { "  ·  " }, StringSplitOptions.None).Last()).ToArray();
        foreach (var index in available.OrderBy(i => rng.Next()))
        {
            var value = ExpandLine(lines[index]);
            if (previous.Any(x => Opening(x) == Opening(value) || Similar(x, value)))
                continue;
            used.Add(index);
            return value;
        }

        return "";
    }

    string EventLine(string key, string choices)
    {
        return Own(key) ?? NextLine(key, Pick(choices));
    }

    void VerifyRotation()
    {
        s.mode = furious;
        s.spokenOrder.Clear();
        s.history.Clear();
        int count = 0;
        var seen = new HashSet<string>();
        foreach (var pair in repertoire)
        {
            for (int i = 0; i < pair.Value.Length; i++)
            {
                string phrase = NextLine(pair.Key, "");
                if (string.IsNullOrEmpty(phrase) || !seen.Add(Canonical(phrase)))
                    throw new Exception("Repeated or empty: " + phrase);
                if (i == 1)
                    s = json.Deserialize<Settings>(json.Serialize(s));
                count++;
            }

            Verify(NextLine(pair.Key, "") == string.Empty, "exhausted " + pair.Key);
        }

        Verify(count >= 280, "unique lines " + count + " in " + repertoire.Count + " situations, including reload");
        s.spokenOrder.Clear();
        s.history.Clear();
        lockTo = 0;
        for (int i = 0; i < 35; i++)
            React("laugh");
        Verify(s.history.Count >= 18 && s.history.Count <= 20 && s.history.Distinct().Count() == s.history.Count, "35 clicks, no duplicates");
        Verify(Recent(" " + line.Text.ToUpperInvariant() + "!!!"), "punctuation and case");
        s.mode = "Chill";
        Verify(NextLine("walk", "safe") == "safe", "Chill mode");
    }

    string ActivityLine(string app)
    {
        var name = app.Split('•').Last().Trim();
        return Pick("Čo chceš dnes v " + name + " dojebať?|" + name + "? Tak na toto si, kurva, sadnem.|Aha, " + name + ". To som zvedavý, koľko tam vydržíš, ty kokot.|No dobre, " + name + ". Skús ma raz v živote prekvapiť, do piče.");
    }
}