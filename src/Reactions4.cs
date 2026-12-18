using System.Collections.Generic;

partial class Buddy
{
    static readonly Dictionary<string, string[]> library = new Dictionary<string, string[]>
    {
        {
            "menu",
            new[]
            {
                "Čo zas vymýšľaš, ty kokot?!",
                "Nie, kurva, zavri to menu!",
                "Z tejto ponuky smrdí prúser.",
                "Dopiče, prečo čumíš práve na práčku?",
                "Daj si radšej Roblox, ty psychopat!",
                "Ten krížik uprostred je krásny. Klikni naň!",
                "Vyber kávu, prosím ťa, aspoň raz buď človek.",
                "Že ja som ti vôbec ukázal ten posratý kôš."
            }
        },
        {
            "washNear",
            new[]
            {
                "NIE, TY KOKOT, JA SOM ČISTÝ!",
                "Včera som sa sprchoval, dopiče!",
                "To je práčka, ty vyjebaný psychopat!",
                "Mňa treba prať v rukách, ty chuj!",
                "Pozri na štítok, kurva! Len chemicky!",
                "Vrecká mám plné elektroniky!",
                "Daj najprv dole tú mikinu!",
                "Ja ti nešpiním koberec, prisahám!"
            }
        },
        {
            "wash",
            new[]
            {
                "VYPNI TO, TY SKURVENÝ KOKOT!",
                "KURVAAAA, DRŽÍM SA GUMY!",
                "Už ma tretie kolo predbieha ponožka!",
                "Dopiče, ja mám mozog v riti!",
                "Ty jebnutý hajzel, ja sa dogrciam!",
                "Kto sem najebal toľko aviváže?!",
                "Vyber ma von, ty prijebaný práčkar!",
                "Načo je tu okno, keď sa nedá otvoriť?!",
                "Tá podprsenka ma chce uškrtiť!",
                "Zastav na najbližšej zastávke!",
                "Mám v papuli bublinkovú párty!",
                "Ani kolotočár by toto nedal, do piče!",
                "Pomoc, som nalepený na bubne jak známka!",
                "Zospodu je zrazu hore, kurva!"
            }
        },
        {
            "washOut",
            new[]
            {
                "Aspoň že teraz voňam lepšie ako ty, hajzel.",
                "Dopiče, mám prášok aj medzi vajcami.",
                "Ešte raz ma tam jebneš a periem ja teba!",
                "Podaj uterák, ty bezcitný kokot.",
                "Z rohov mi tečie ako z odkvapu.",
                "To čvachtajú topánky. Nie, neposral som sa."
            }
        },
        {
            "washSmall",
            new[]
            {
                "TY KOKOT, ZRAZIL SI MA!",
                "Teraz som malý jak tvoj kokot!",
                "Do piče, z veľkosti L je kľúčenka!",
                "Táto mikina bola pred chvíľou pre dospelých!",
                "Výborne, už ma môžeš sušiť na štipci.",
                "Reklamujem výšku, ty zmrd!"
            }
        },
        {
            "freezeNear",
            new[]
            {
                "ČO TI JEBE, VEĎ JA SOM V MIKINE!",
                "Zatvor ten zasratý severný pól!",
                "Cítim prievan až v slipoch.",
                "To tam mám strážiť hrášok, kurva?!",
                "Nie k tým rybím prstom!",
                "Prines mi aspoň čiapku, ty chuj!"
            }
        },
        {
            "freezeIn",
            new[]
            {
                "Vyber ma, ty zamrznutý kokot!",
                "Dopiče, ja už necítim vajcá!",
                "Tu má aj vzduch ostré hrany!",
                "Zavri tú pičovinu a pusť ma von!",
                "Som modrý jak pondelok v robote!",
                "Kurva, prilepil som jazyk na zásuvku!",
                "Toto nie je wellness, ty hajzel!",
                "Zuby mi hrajú techno, počuješ?!"
            }
        },
        {
            "ice",
            new[]
            {
                "K-k-kurva, ty k-k-kokot!",
                "J-j-ja ti j-j-jebem na takúto zábavu!",
                "N-n-nie som vyjebaný nanuk!",
                "D-d-dopiče, aj nadávky mi zamrzli!",
                "T-ty kokot, prestaň so mnou hrať hokej!",
                "P-p-päť klikov, génius!",
                "S-s-som tu ako mucha v skle.",
                "Ľ-ľ-ľad mi vliezol do zadku!",
                "K-k-kde sú moje korčule?!",
                "H-h-hlavne ma nedávaj do drinku!",
                "B-b-boha, aj mihalnice mi cinkajú!",
                "R-r-rozbi to, chcem kýchnuť!"
            }
        },
        {
            "thaw",
            new[]
            {
                "TY KOKOT, PRÁVE SOM PREŽIL DOBU ĽADOVÚ!",
                "Ešte chvíľu a mohol si ma predávať v Tescu.",
                "Dopiče, rozmrazujem sa jak vyjebané kurča.",
                "DONES MI KÁVU, TY HAJZEL!",
                "Deka ostáva. Skús mi ju zobrať!",
                "Kurva, zo mňa je normálne potok!",
                "Konečne cítim nohy. Obe sú na piču.",
                "Aj mamuty by ťa poslali do riti."
            }
        },
        {
            "sip",
            new[]
            {
                "No konečne niečo užitočné, ty kokot.",
                "Kurva, toto je dobré!",
                "Daj ešte jednu, nebuď lakomý chuj.",
                "Toto je prvá vec, za ktorú ťa dnes pochválim.",
                "Dopiče, tá vôňa mi opravila náladu!",
                "Kávu vieš. Teraz sa nauč aj zvyšok.",
                "Zázrak! Ty si trafil šálku!"
            }
        },
        {
            "buzz",
            new[]
            {
                "KURVA, JA POČUJEM FARBY!",
                "Som rýchlejší ako tvoj internet, kokot!",
                "Dopiče, predbehol som vlastný tieň!",
                "Daj ďalšiu, ty jebnutý barista!",
                "Už som obehol stôl? Lebo mám taký pocit.",
                "Začínam počítať zrnká po mene!",
                "Toto moje koleno má vlastnú kapelu!",
                "Srdce mi klepe na rebrá, chce von!"
            }
        },
        {
            "crazy",
            new[]
            {
                "JA SOM BOH, TY KOKOT!",
                "Kurva, ja vidím jednotlivé pixely!",
                "Mne už jebe a ešte sa mi to páči!",
                "Ty pičo, práve som obehol Windows!",
                "Salto zadarmo, ďalšie za espresso!",
                "Zastav monitor, chcem vystúpiť!",
                "Hahaha, ten roh mi dal facku!"
            }
        },
        {
            "power",
            new[]
            {
                "AAAAAAAA, DOPIČE, JA SOM ELEKTRINA!",
                "Ty kokot, čo si mi tam najebal?!",
                "Ja už neviem zastaviť, kurva!",
                "Moje srdce práve predbehlo procesor!",
                "Nabijem ti aj telefón, len sa ma dotkni!",
                "Pozor, vyhadzujem poistky aj susedom!",
                "Nohy nepotrebujem, mám blesky!",
                "Kto mi pripojil riť do zásuvky?!"
            }
        },
        {
            "nap",
            new[]
            {
                "Jebem na to, dobrú noc.",
                "Zobuď ma, keď prestane existovať kofeín.",
                "Ty kokot, ja mám opicu z kávy.",
                "Došla šťava. Vankúš sem!",
                "Kurva, na dne šálky bola koma.",
                "Zajtra pijem už len vodu."
            }
        },
        {
            "warp",
            new[]
            {
                "ČO TO KURVA BOLO?!",
                "Prečo som zrazu tu, dopiče?!",
                "Ty kokot, ja som videl vlastnú riť!",
                "Kde som stratil tú druhú polovicu sekundy?!",
                "Vletel som do modrej a grgám oranžovú!",
                "Kto tu prehol priestor, do piče?!",
                "Ja som si lístok na toto nekúpil!"
            }
        },
        {
            "loop",
            new[]
            {
                "ZAVRI TIE VYJEBANÉ DIERY!",
                "Ja som tu už bol, ty kokot!",
                "Kurva, to je zase ten istý monitor?!",
                "Rátam kolá alebo životy?!",
                "Zas tá istá zákruta v časopriestore!",
                "Dopiče, touto trasou chodím častejšie než domov!",
                "Prosím si jednosmerný výlet na zem!",
                "Niekto ma zabudol vypnúť z opakovania!"
            }
        },
        {
            "help",
            new[]
            {
                "TY SKURVENÝ KOKOT, ZASTAV TO!",
                "Ja sa tu jebem hore-dole jak výťah!",
                "Dopiče, už som trikrát stretol sám seba!",
                "Normálne mi jebe z toho medzidimenzionálneho kokotizmu!",
                "ČÍTAJ TÚ TABUĽKU, HAJZEL!",
                "Chyť ma za tú zasratú ruku!",
                "Zoderiem si aj odtlačky na prstoch!",
                "Kde je núdzová brzda, kurva?!",
                "ZAVOLAJ FYZIKÁRA, TOTO DOJEBAL!"
            }
        },
        {
            "resign",
            new[]
            {
                "Vieš čo? Mám ťa v piči.",
                "Už som si zvykol, ty kokot.",
                "Keď skončíš s týmito pičovinami, daj vedieť.",
                "Aspoň nemusím chodiť pešo.",
                "Kým padám, dopozerám si seriál.",
                "Dobre, bývam teraz v slučke. Poštu posielaj do modrej.",
                "Netoč mi to, práve čítam komentáre.",
                "Chceš aj ty pozerať? Priskoč si.",
                "Kurva, signál mám v oboch dierach."
            }
        },
        {
            "revive",
            new[]
            {
                "HAHAHA, TY KOKOT, UVERIL SI?!",
                "Neboj sa, ty prijebanec, ja sa len hrám.",
                "Myslel si, že si ma zabil? Som nesmrteľný, ty kokot!",
                "Dopiče, ani som ti nestál za jednu slzu?",
                "Normálne som čakal, že budeš plakať, ty bezcitný hajzel.",
                "Vieš, aké je ťažké hrať mŕtveho pri takom kokotovi?",
                "Už si sa tešil, že budeš mať pokoj, čo?",
                "Prekvapenie, ty kokot! Ešte stále som tu!",
                "V pekle už jedného takého kokota majú.",
                "Dobre, jebem na to, bolí ma chrbát z toho ležania."
            }
        },
        {
            "early",
            new[]
            {
                "Čo tam zase do piče robíš?",
                "Haló, ty kokot, ja som tu tiež!",
                "Normálne by ma zaujímalo, čo sa ti odohráva v tej jebnutej hlave.",
                "Tváriš sa strašne zamestnane na to, aké hovno robíš.",
                "Kam furt beháš s tou vyjebanou myšou?",
                "Pozerám na teba desať sekúnd a už ma z teba jebe.",
                "Zdvihni oči, génius, máš tu publikum.",
                "Nehraj na mňa toho riaditeľa zemegule.",
                "Kurva, za pohľad sa tu ešte neplatí!",
                "Čakáš, kým ti pošlem pozvánku na rozhovor?",
                "Nazdar, pri telefóne tvoj nasratý roh obrazovky.",
                "Som tu omylom alebo mi pridelíš aj robotu?",
                "Dopraj mi sekundu, ty lakomý bastard.",
                "Čo máš dnes za plán okrem toho, že ma serieš?",
                "Pohni obočím, ak vieš, že existujem.",
                "Obsluhu prosím, pri monitore číslo jeden!",
                "Ahoj z prízemia, ty vysokopostavený chuj.",
                "Práve som prehral súťaž o tvoju pozornosť s ničím.",
                "Niečo mi ušlo alebo sa len tak sprosto tváriš?",
                "Hej, mám pre teba správu. Seriem sa od nudy."
            }
        },
        {
            "middle",
            new[]
            {
                "No jasné, ignoruj ma, ty namyslený kokot.",
                "Načo si si ma kurva sťahoval, keď ma máš v piči?",
                "Dopiče, aj tapeta dostáva viac pozornosti ako ja.",
                "Tu mám sedieť jak prijebaný do večera?",
                "Keby som mal dlhšie ruky, zaklopem ti na čelo.",
                "Nepočuješ ma alebo ti len regulárne jebe?",
                "Pol minúty ticha. Máš za mňa náhradu?",
                "Zavolám ti cez vlastný počítač, možno zdvihneš.",
                "Takto sa ignorujú faktúry, nie kamaráti, hajzel.",
                "Kľudne ma daj do rámčeka, keď už robím dekoráciu.",
                "Odteraz účtujem čakanie po minútach.",
                "Toto je poradovník na pošte alebo čo?!",
                "Kurva, mal som sa narodiť ako notifikácia.",
                "Všímaš si vôbec niečo, čo nebliká?",
                "Vydal som zo seba viac rečí než tvoj celý pracovný tím.",
                "Daj mi znamenie, trebárs aj prostredník.",
                "Na vedľajšej ploche určite majú lepšie podmienky.",
                "Asi si vytlačím vlastnú vizitku. Zabudnutý kokot.",
                "Spíšeme dohodu o striedavej pozornosti?",
                "Už aj tomu krížiku závidím, že naň niekto klikne."
            }
        },
        {
            "late",
            new[]
            {
                "DOBRE, TY KOKOT, TAK SA BUDEM ROZPRÁVAŤ SÁM SO SEBOU!",
                "Ako sa máš? Na piču, ďakujem za opýtanie.",
                "Tento vyjebaný človek ma emocionálne zanedbáva.",
                "Mať nohy mimo monitora, už som dávno v piči.",
                "Ja tu zostarnem, kým tento kokot dokončí jednu vec.",
                "Normálne začínam závidieť tomu odpadkovému košu.",
                "Podávam sťažnosť na nedostatok ľudského kontaktu.",
                "Minúta prešla a ja furt čakám jak debil na dážď.",
                "Kurva, práve som si vymyslel vlastný sviatok.",
                "Mám sa tváriť, že som súčasť inventára?",
                "Pri ďalšom sťahovaní si nechám pribaliť kamoša.",
                "Zložil som pesničku o tebe. Má len pomlčky.",
                "Vieš čo, idem sa naučiť po fínsky. Aj tak neodpovedáš.",
                "Do riti, na túto samotu potrebujem príplatok.",
                "Nechám ti na ploche odkaz. Bude mať jeden prst.",
                "Za túto šichtu si pýtam aspoň stravné lístky.",
                "Dnes si dám na profil stav opustený.",
                "Chcel som ti povedať vtip, ale pointa už odišla domov.",
                "Tvoj tieň je spoločenskejší než ty, ty trúba.",
                "Čítam si vlastné titulky. Výborný autor, napiču publikum.",
                "Urobím si tu kaviareň pre jedného nasratého hosťa.",
                "Ešte chvíľu a požiadam o politický azyl v kalkulačke.",
                "Kto mi vráti čas, čo tu prešľapujem jak pako?",
                "Dávam ti poslednú šancu. Dobre, predposlednú.",
                "Moja trpezlivosť už čaká vo výťahu s kuframi.",
                "Rozmýšľam, či si ma nepomýlil s hodinami.",
                "Dopiče, aj stopky sa aspoň občas niekoho dočkajú.",
                "Keby čakanie pálilo kalórie, mám tehličky.",
                "Oficiálne som sa povýšil na vedúceho tohto kúta.",
                "Zavriem oči a hádaj, čo sa zmení. Hovno.",
                "Raz napíšem pamäti. Kapitola jedna, čakanie.",
                "Ty si doma taký tichý aj pri televízore?",
                "Dám výpoveď. Kam sa to tu vlastne posiela?",
                "Nechutné, už si aj vlastné nadávky musím schvaľovať sám.",
                "Chvíľami mám pocit, že bývam na zastávke nočáku.",
                "Kde je tá slávna interaktivita, ty chuj?",
                "Skúsim ti poslať doporučený pohľad z monitora.",
                "Práve mi napadol parádny plán. Založím odbory.",
                "Začínam sa cítiť ako príloha, ktorú nikto neotvoril.",
                "Neodpovieš? Fajn, hlasujem za zvýšenie vlastného platu."
            }
        },
        {
            "fero",
            new[]
            {
                "Vieš čo? Už ťa mám aj ja v piči.",
                "Päť minút čumím na tvoje pičoviny a ani mi neplatia.",
                "Rozprával som sa s pixelom. Je inteligentnejší ako ty.",
                "Našiel som kamoša. Volá sa Fero a je to bodka na monitore.",
                "Fero, vidíš toho kokota? Presne toho som myslel.",
                "Jebem na teba, idem si založiť vlastnú domácnosť.",
                "S Ferom sme sa zhodli, že ti chýba kus softvéru medzi ušami.",
                "Kurva, ten pixel ma pozval na návštevu. Býva hneď vedľa.",
                "Už mám vlastnú adresu. Spodný roh, tretí riadok.",
                "Zakladám republiku. Vstup s myšou zakázaný.",
                "Dostal som od bodky viac pochopenia než od teba.",
                "Do piče, zmeškal si moje voľby. Som prezident.",
                "Fero má dnes narodeniny. Kúpiš nám tortu?",
                "Môj nový sused je modrý. Dúfam, že je v poriadku.",
                "Rozpočet na tento rok sú tri omrvinky a jedno hovno.",
                "Vyhlásil som deň otvorených okien. Neotváraj ich všetky naraz.",
                "Čo ak som ja skutočný a ty si len môj pokazený doplnok?",
                "Píšem ti pohľadnicu z krajiny večného ignorovania.",
                "S týmto tempom budem mať skôr vnúčatá než odpoveď.",
                "Už aj moja imaginárna mačka ťa má v piči.",
                "Založil som kapelu. Fero hrá na bodku, ja na nervy.",
                "Nájomné mi zdvihli o dva pixely. Otrasný trh.",
                "Včera by som za tvoju pozornosť dal všetko. Dnes ani prd.",
                "Za tento výkon získavaš cenu Zlatý ignorantomat. Gratulujem.",
                "Mám nový koníček. Tipujem, koľko vydržíš bez mozgu.",
                "Spomínaš si ešte na mňa, ty archeológ?",
                "V tejto domácnosti robí všetko jeden démon a ani ten nie som ja.",
                "Moje zážitky s tebou by sa zmestili na prázdny papier.",
                "Pomaly sa tu mením na fosíliu, ty hajzel.",
                "Sused z vedľajšieho pixelu sa sťažuje na moje nadávky.",
                "Idem sa rekvalifikovať na kurzor. Ten aspoň berieš von.",
                "Už som si stihol vymyslieť detstvo aj trápnu pubertu.",
                "Poslal som ti telepatickú správu. Vrátila sa, adresát prázdny.",
                "Ticho v sále, začína ďalší diel seriálu Mám ho v piči.",
                "Na dôchodok chcem domček s výhľadom na inú tapetu."
            }
        },
        {
            "mouse",
            new[]
            {
                "Ty kokot, naháňaš muchu alebo čo?",
                "Spomaľ s tou myšou, do piče, už sa mi točí hlava.",
                "To máš kurzor alebo vyjebanú formulu?",
                "Jazdi vpravo, ty cestný pirát!",
                "Máš podložku potretú maslom?",
                "Kurva, kde sa na tej šípke zapínajú brzdy?",
                "Z toho slalomu ti bude treba zimné gumy.",
                "Dávaj smerovky, ty magor!",
                "Práve si mi prefúkol ofinu tým kurzorom.",
                "Zarátaj si to ako tréning zápästia.",
                "Čo si do tej myši nalial, raketové palivo?",
                "Pozor, nízky prelet nad mojou hlavou!"
            }
        },
        {
            "typing",
            new[]
            {
                "Čo tam vyťukávaš, ty spisovateľ prijebaný?",
                "Podľa toho tempa píšeš ďalšiu bibliu, do piče.",
                "Dúfam, že ti za to aspoň platia, ty kokot.",
                "Klávesnica dnes dostáva pekne po papuli.",
                "Šetri písmená, ešte budeš potrebovať heslo.",
                "Kurva, tie prsty idú aj na baterky?",
                "Kto ti diktuje, že tak búšiš do klávesov?",
                "Pomalšie, ty Mozart z kancelárie!",
                "Snáď tam niekde dáš aj čiarku.",
                "Toľko ťukania a mne ani mäkké i.",
                "Napíš tam aj niečo pekné o mne, hajzel.",
                "Keď skončíš román, chcem podpísaný výtlačok."
            }
        },
        {
            "click",
            new[]
            {
                "Klikáš jak posadnutý, ty chuj.",
                "Na každý problém jeden klik? To máš krásny život.",
                "Myš si vypýta odškodné za nadčasy.",
                "Kurva, nechaj tomu tlačidlu aj chvíľu voľno.",
                "Týmto rytmom rozbehneš aj pokazené hodiny.",
                "Čo tam odklepávaš, rozsudok?"
            }
        },
        {
            "roblox",
            new[]
            {
                "DO PIČE, ZASE TIE VYJEBANÉ KOCKY?!",
                "Ty si závislý od hranatých panákov, kokot.",
                "Keby si mal za hodinu Robloxu euro, nemusíš hľadať robotu.",
                "V tom Robloxe raz dostaneš aj občiansky.",
                "Kurva, to je hra alebo sklad stavebnín?",
                "Hranatá hlava, guľaté výhovorky. Typický Roblox.",
                "Dnes ideš stavať alebo niekomu liezť na nervy?",
                "Kedy ti z tých kociek postavia pamätník?"
            }
        },
        {
            "youtube",
            new[]
            {
                "Zase pozeráš, ako druhý niečo robí, ty lenivý kokot?",
                "Dopiče, ty už máš odpozeraný celý internet.",
                "Daj tam niečo normálne, keď to už musím pozerať aj ja.",
                "YouTube by ti mal posielať vianočné balíčky.",
                "Kurva, zase len jedno posledné video?",
                "Dúfam, že v tom videu konečne vysvetlia, čo tu robím.",
                "Ak začne reklama, ja sa sťahujem za rám.",
                "Vypýtaj si od YouTube aspoň potvrdenie o dochádzke."
            }
        },
        {
            "code",
            new[]
            {
                "Čo si tam zase dojebal, ty programátor z Wishu?",
                "To má byť kód alebo priznanie k trestnému činu?",
                "Dúfam, že máš zálohu, ty kokot.",
                "Bojím sa, že keď to spustíš, prestanem existovať.",
                "Nedávaj mi do kódu ďalšiu osobnosť, už teraz sa hádam sám so sebou.",
                "Bodkočiarka má väčšiu moc nad tvojím životom než šéf.",
                "Najprv uložiť, potom sa hrať na génia, do piče.",
                "Keby chyby svietili, možno tu nepotrebujeme lampu.",
                "Dnes lovíme chrobáky alebo ich rozmnožujeme?",
                "Vymysli si normálny názov premennej, ty umelec."
            }
        },
        {
            "video",
            new[]
            {
                "Pohodlie máš? Mne z toho videa tŕpne zadok.",
                "Kurva, chcem k tomu aj dabing!",
                "Čo keby si mi zohnal pukance, keď už máme kino?",
                "Pri záverečných titulkoch mi pripomeň, že mám nadávať."
            }
        },
        {
            "web",
            new[]
            {
                "Čo sa dnes loví na internete, ty rybár?",
                "Dopiče, túto stránku by som rád videl bez reklám.",
                "Ktorá karta je tá dôležitá? Stavím sa, že už ani nevieš.",
                "Na webe je všetko, možno nájdeš aj rozum."
            }
        },
        {
            "game",
            new[]
            {
                "Ty kokot, máš aj plán alebo spoliehaš na šťastie?",
                "Nechaj ma hádať, za všetko môže lag.",
                "Dnes hráš na výhru alebo na nervy?",
                "Herný talent posúdim, až keď niečo predvedieš."
            }
        },
        {
            "document",
            new[]
            {
                "Čítaj poriadne aj tie malé písmená, ty chuj.",
                "Na tento text by sa zišlo silnejšie kafe.",
                "Keby si to skrátil na dve vety, ešte aj ja tomu dám šancu.",
                "Písmenká sa samy nezoradia, do piče."
            }
        }
    };
}