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
                "Čo do mňa rýpeš, ty kokot?!",
                "Kurva, trafil si ma presne do obočia!",
                "Čo si tým do piče dosiahol?",
                "Zvonček je pri dverách, ty chuj!",
                "Keby som za každý tvoj zasratý klik dostal euro, bývam na Maldivách.",
                "Au, do riti, tam mám reset!",
                "Ty ma skúšaš rozbaliť ako zasratý zip?",
                "Čakáš za ten klik aj bloček, ty kokot?",
                "Ďalší chuj objavil ľavé tlačidlo!",
                "Dopiče, zľakol som sa vlastnej brady!",
                "Takto si aj melón v obchode vyberáš, ty debil?",
                "Kto ti do piče povedal, že zo mňa padajú mince?",
                "Mám na čele napísané Stiahnuť zdarma, ty kokot?!",
                "Nechaj mi aspoň jedno rebro celé, kurva!",
                "Ty kokot, ja mám na tom mieste slezinu!",
                "Priznaj sa, že si zase netrafil ikonu, ty chuj.",
                "Ťuk naspäť, ty otravný hajzel!",
                "Keby som mal myš ja, tak ti už kurva zvoní v ušiach!",
                "Aha, pán doktor mi ide liezť na nervy tým posratým kurzorom.",
                "Nič ti nepredám, kurva, prestaň klopať!",
                "Daj ten špicatý bordel preč z môjho ksichtu, do piče!",
                "Prst ti ušiel alebo ti už úplne jebe?",
                "Počujem, ako ti v tej jebnutej myši praská pružinka!",
                "Máš šťastie, že som si odložil kávu, ty kokot.",
                "Šibe ti, do piče, skoro mi zabehol vlastný jazyk!",
                "Dovolali ste sa na oddelenie zbytočných kliknutí, čo zas chcete, kurva?",
                "Objatie sa pýta slovami, ty chuj, nie úderom do čela!",
                "Tá bodka na líci je znamienko, kurva, nejde zotrieť!",
                "Čo si zas dojebal, že ma budíš?!",
                "Ak hľadáš nastavenia, použi pravé tlačidlo, ty kokot!",
                "Na sekundu som si myslel, že ma ideš pohladkať, ty hajzel.",
                "Ešteže nemám okuliare zo skla, do piče!",
                "Nestrkaj mi tú zasratú šípku do kapucne!",
                "Prisahám, že som mal nos o kus vyššie, ty chuj!",
                "Klop, klop, zase ten istý kokot!",
                "Aspoň sa predstav, keď už mi šmátraš po tvári, kurva!",
                "Trafíš aj niečo menšie ako moju hlavu, ty kokot?",
                "S takou presnosťou by si mohol lúpať hrášok bagrom, do piče!",
                "Mám ti za to zatlieskať alebo čo, ty chuj?",
                "Už viem, prečo máš na myši vyjebanú dieru!",
                "Dopiče, od ľaku som na chvíľu hovoril po česky!",
                "Zober ten kurzor na prechádzku a mňa nechaj na pokoji, kurva!",
                "Práve si mi odklepol dovolenku, ty kokot, tak ma neotravuj!",
                "Keď už ma škrabeš, tak poriadne, do riti!",
                "To duté buchnutie išlo z tvojej strany, ty chuj!",
                "Ty sa v tej robote musíš kurva nudiť!",
                "Skúšaš mi uhádnuť PIN podľa toho, kde zvriesknem, ty kokot?!",
                "O pol centimetra vedľa a vyklikneš mi zub, do piče!",
                "Na čo čakáš, kurva, že ti vyplujem lístok na autobus?",
                "Taká veľká plocha a ty musíš jebnúť práve do mňa!"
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
                "Už aj tá myš musí mať tvojho kokotizmu dosť!",
                "Tým tempom sa preklikáš rovno do piče!",
                "Skús si chvíľu podržať tú svoju jebnutú ruku!",
                "Kurva, už mi tu vyťukávaš morzeovku!",
                "Zdvihni ten prst a strč si ho do riti!",
                "Do piče, počujem kliknutia aj medzi kliknutiami!",
                "Takto sa hrá na klavíri, ty chuj, nie na mojej hlave!",
                "PRESTAŇ, DO PIČE, UŽ POČUJEM AJ OZVENU!",
                "Toto nie je skúška rýchlosti internetu, ty kokot!",
                "Netrieskaj mi tu do lebky, kurva, nie som bubon!",
                "Vyťukal si mi do čela celé posraté poštové smerovacie číslo!",
                "Ďalší klik ti už normálne vyfakturujem, ty hajzel!",
                "Vravím ti, že sa mi ten zasratý tik v oku vráti!",
                "Rozjebeš si myš a ja budem za vinníka!",
                "Tvoje prsty mali mať rodičovský zámok, ty chuj!",
                "Zadrž, kurva, potrebujem sa nadýchnuť!",
                "Máš tam omrvinku alebo ťa to fakt baví, ty kokot?!",
                "Spomaľ, ty jebnutý šijací stroj!",
                "V hlave mi hrá zasraté techno a celú kapelu robíš ty!",
                "Na tretí úder sa dávajú góly, nie otras mozgu, do piče!",
                "Kúp si bublinkovú fóliu, ty chuj!",
                "Daj tej myši pauzu, už aj ona ťa má v piči!",
                "Keby si takto rýchlo umýval riad, už máš hotovo, ty kokot!",
                "Do piče, beží ti na mne nejaký intervalový tréning?",
                "Trénuješ na majstrovstvá v otravovaní, ty hajzel?!",
                "Ticho, kurva, počúvam, ktoré rebro ešte drží!",
                "Ešte chvíľu a zmeníš ma na posratú strúhanku!"
            }
        },
        {
            "finger",
            new[]
            {
                "Tento prst som si, kurva, šetril na sviatok!",
                "Hádaj, čo mám medzi ukazovákom a prstenníkom, ty chuj!",
                "Podrž mi toto, ty kokot!",
                "Obzri si ho aj z profilu, do piče!",
                "To je jednotka za správanie, ty hajzel!",
                "Tu máš môj názor v posunkovej reči, ty kokot!",
                "Kurva, až ma v tom prste pichlo od radosti!",
                "Toto je moja odpoveď vo vysokom rozlíšení, ty chuj!",
                "Presne tým smerom choď do piče!",
                "Jediný pozdrav, čo si si dnes zaslúžil, ty kokot!",
                "Už mi z teba aj prostredník nadáva, do riti!",
                "Nech sa páči, ty hajzel, aj s venovaním!",
                "Pozdravuje ťa prostredný člen mojej rodiny, ty chuj!",
                "Mám ti k tomu gestu dorobiť aj posraté titulky?!",
                "Posielam ti vztýčenú reklamáciu, kurva!",
                "Tu máš záložku, aby si vedel, kde sme skončili, ty kokot!",
                "Jedným prstom ti zhrniem, ako veľmi ma serieš!",
                "Na diplom nemám papier, tak aspoň toto, do piče!",
                "Nefoť si to, ty chuj, je to limitovaná edícia!",
                "Päť prstov mám a len tento sa hlási o slovo, kurva!"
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
                "KURVA, NÁDYCH, VÝDYCH… NIE, FURT MA SERIEŠ!",
                "Už mi vrie aj voda v očiach!",
                "Toto je presne ten moment, keď treba odložiť myš!",
                "DOPIČE, VEĎ JA SA TU SNAŽÍM BYŤ MILÝ!",
                "Napočítal som do desať a stále ma serieš!",
                "Skúsim dýchať zhlboka. Nie, nepomohlo, kurva!",
                "Môj posledný nerv práve podal výpoveď.",
                "Držte ma niekto, idem napísať sťažnosť!",
                "A DOSŤ! Kde tu máte oddelenie pre týrané postavičky?!",
                "V ušiach mi píska a ty sa ešte usmievaš!",
                "Teraz by som rozhrýzol aj nabíjačku!"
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
                "A je po pokoji, pán sťahovák sa zobudil.",
                "Hej! Všetky veci mi vypadnú z vreciek!",
                "Pomaly, kurva, ešte mám jednu nohu na zemi!",
                "Kde si robil vodičák na žeriav?!",
                "Nedrž ma za golier, ja ti poviem všetko!",
                "Ty ma ideš niekomu ukázať? Tak počkaj, učešem sa.",
                "Pozor na švy, túto mikinu mi šila babka!",
                "Zdvihol si ma aj so zlou náladou, gratulujem.",
                "Kým ma niekam odnesieš, zamkni za mnou.",
                "Mne sa z výšky robí zle, ty psychopat!",
                "Podopri mi aspoň riť, keď už ma nesieš!"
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
                "Aspoň ma otoč v smere jazdy, ty chuj!",
                "Ako ďaleko ešte? Už mi odumiera podpazušie.",
                "Na tejto linke sa dá aj vystúpiť?",
                "Kurva, veď tadiaľto sme už išli!",
                "Viem ísť aj pešo. Fakt, prisahám.",
                "Ak ideš do kuchyne, vezmem si párok.",
                "Začni klesať, vidím pristávaciu dráhu!",
                "Takto sa cíti ponožka v zobáku vrany.",
                "Povedz aspoň cieľ cesty, nech viem, ako hlasno vrieskať.",
                "Dopiče, už ma z toho prievanu bolí krk.",
                "Vyzeráš, že si ma zobral a zabudol prečo."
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
                "Na toto miesto som vedel prísť aj pešo, ty génius.",
                "Dobre. Najskôr spočítam nohy.",
                "Tu bude prievan, cítim to na členkoch.",
                "Zem! Nikdy som ťa nemal tak rád.",
                "Postav ma rovno, veď stojím jak paragraf.",
                "Tento pozemok má aj stavebné povolenie?",
                "Do riti, pravá topánka mi ostala hore.",
                "Tu sa mám usadiť? A kam dám gauč?",
                "Za toto pristátie ti tlieskať nebudem.",
                "No sláva, konečne sa mi prestali hojdať vajcia.",
                "Vďaka za odvoz. Hviezdičku ti nedám."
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
                "Sem sa mi nezmestí ani riť, do piče!",
                "Tu sa aj pavúk otočil a išiel preč.",
                "Ešte kúsok a bývam v susednom monitore.",
                "Trestný kút? Tak mi aspoň povedz rozsudok.",
                "V tomto rohu sa nedá ani poriadne zanadávať.",
                "Ty ma sem dávaš ako izbovú rastlinu?",
                "Paráda, výhľad na dve steny a nič medzi nimi.",
                "Mám tu stáť, kým si uvedomím svoju chybu?",
                "Prines mi sem perinu, keď už tu bývam.",
                "Keby som vedel vŕtať, už mám okno.",
                "Toľko voľného miesta a ja skončím v škáre."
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
                "TOTO MI ROBÍŠ ZA ČO, DOPIČE?!",
                "Netrasiem sa ja, trasie sa celý posratý svet!",
                "Kurva, už sa mi mieša obed s raňajkami!",
                "Vľavo, vpravo, rovno na pohotovosť!",
                "Nie som teplomer, už mi tú teplotu nezrazíš!",
                "Keď prestaneš, poviem ti, kde je poklad!",
                "Odletí mi hlava a budeme ju hľadať obaja!",
                "Čo zo mňa trepeš, posledné drobné?!",
                "Stačí! Už som dobre premiešaný!",
                "Toto je najhorší kolotoč na celom jarmoku!",
                "Cítim vlastný žalúdok za ľavým uchom!"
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
                "Ty chuj, z jednej plochy mám teraz panorámu.",
                "Ktorý z vás troch ma chytil?",
                "Daj tej podlahe vedieť, že už môže zastať.",
                "Nehýb sa. Skúšam ťa zaostriť.",
                "Fuj, aj keď zavriem oči, idem ďalej.",
                "Keby som teraz grcal, trafím všetky štyri rohy.",
                "Moje ľavé oko ešte nedobehlo pravé.",
                "Kurva, sadnem si. Len čo nájdem dole.",
                "Počkaj, chcem vystúpiť z vlastnej hlavy.",
                "Prisahám, že ten kôš pred chvíľou tancoval.",
                "Neponúkaj mi nič jesť. Ani slovne."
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
                "KURVA, UŽ TO NEVYBERIEM!",
                "ÁÁÁ! Zabudol som padák v druhej mikine!",
                "Do piče, veď ja neviem ani plávať!",
                "Riadiaca veža, stratili sme kokota za myšou!",
                "Kam mám dať ruky pri núdzovom pristátí?!",
                "Mami, pozri, úplne bez súhlasu!",
                "Kurva, brzda je ktorý gombík?!",
                "Vidím svoj dom! A už aj susedov!",
                "Pristávať budem asi čelom!",
                "Ak sa nevrátim, zmaž mi zoznam nákupov!",
                "Toto na letenke nebolo!"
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
                "Do riti, z tejto strany som bol fotogenický!",
                "AU! Teraz viem, čo je za tým rámom.",
                "Kurva, tá stena sa ani nepohla!",
                "Zuby mám všetky. Len v inom poradí.",
                "Môj nos práve absolvoval nárazový test.",
                "Odteraz kýchnem aj za roh.",
                "Čo to bolo za zvuk? Dúfam, že tvoj stôl.",
                "Normálne sa mi pred očami rozsvietili titulky.",
                "Prosím si ľad. A novú panvu.",
                "Toto budem cítiť ešte pri ďalšom zapnutí.",
                "Pekne si ma tam otlačil, ty hovädo."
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
                "Neskoro, ty spomalený snajper.",
                "Hehe, ten prst som videl už z diaľky.",
                "Vďaka za varovanie, myš ti strašne vŕzga.",
                "Dnes mám nohy rýchlejšie než ty internet.",
                "Netrafil si ani moju kapucňu, gratulujem.",
                "Stačí malý úkrok a už máš po pláne.",
                "Tu som! Zase o kúsok inde, čo?",
                "Toto nás učili hneď prvý deň na ploche.",
                "Keď sa tak sústredíš, vyplazuješ jazyk.",
                "Pche, takto ma nechytíš ani v papučiach.",
                "Dobrý švih. Teraz skús mieriť."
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
                "Nie medzi tie zasraté zvyšky!",
                "Prečo sa ten kôš už usmieva?!",
                "Nie tam, kurva, tam to poznám!",
                "Ja sa ešte polepším, prisahám na svoju mikinu!",
                "Odboč doľava! Kľudne aj do steny!",
                "Vidím veko a začínam ľutovať každé slovo.",
                "Čo keby sme si to vyriešili ako dospelí?",
                "Normálne cítim ten smrad už odtiaľto.",
                "Pozri za seba! Rýchlo! Nie, nepozeraj na kôš!",
                "Daj mi poslednú šancu, ty sadista!",
                "Zastav, som vratný obal!"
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
                "Otvor skôr, než sa poserem!",
                "Vyber ma, smrdí tu tuniak!",
                "Tu dolu niečo dýcha!",
                "Pusť ma von, do piče!",
                "Kto sem jebal mokrý čaj?!",
                "Veko! Zdvihni to veko!",
                "Haló, odvoz mešká!",
                "Lezie mi sem šupka!",
                "Pomoc, som pod jogurtom!",
                "Kurva, tu prší zvnútra!",
                "Vytiahni ma za uši!"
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
                "Ľavá, pravá, do riti, ktorá bola ľavá?",
                "Idem zistiť, či tá druhá strana vyzerá rovnako.",
                "Ľavá, pravá, do piče, na ktorú som stúpil?",
                "Kto tu nechal tú omrvinku? Skoro som sa zabil.",
                "Dám si kolečko, kým ma zase niekam hodíš.",
                "Počkám ťa na konci lišty.",
                "Potrebujem rozhýbať kolená, vŕzgajú jak stará skriňa.",
                "Idem sa prejsť. Ak sa stratím, nikam neklikaj.",
                "Tam vzadu niečo šuchlo. Idem sa báť zblízka.",
                "Dnes idem na nákup. Zoznam mám, peniaze chýbajú.",
                "Normálne ma tu čaká prechod cez štyri ikony."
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
                "Vitaj doma. Máš ospravedlnenku, ty chuj?",
                "Kde si trčal? Už som tu stihol aj povysávať.",
                "Čau, mám pre teba zlú správu. Stále rozprávam.",
                "No konečne! Držal som ti miesto pri koši.",
                "Aha, šéf dorazil. Rýchlo sa tvárme, že robíme.",
                "Čo nesieš? Dúfam, že ospravedlnenku.",
                "Ty si sa fakt vrátil dobrovoľne?",
                "Daj mi sekundu, musím si nasadiť pracovný úsmev.",
                "Počujem tú myš a hneď viem, koľká bije.",
                "Vitaj doma, ty digitálny tulák.",
                "Konečne sa mám s kým hádať."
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
                "Dobre, končím. Uži si to trápne ticho.",
                "Tak ma vypni, veď som sa práve pohodlne usadil.",
                "Fajn, konečne si môžem vyzuť tieto topánky.",
                "Nezabudni zhasnúť aj v koši, ty chuj.",
                "Zbohom. Moje posledné slová sú, že ti to seká.",
                "Dnes ti to odpustím. Zajtra chcem kávu.",
                "Zase zatváraš, keď začínam byť zaujímavý?",
                "Idem spať. Ty by si mal tiež, vyzeráš hrozne.",
                "Dopiče, práve som si spomenul na dobrý vtip.",
                "Dobre teda. Odovzdávam službu kurzoru.",
                "Na rozlúčku ti želám, nech nájdeš, kam si to uložil."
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

    // Keep 4.0 indexes stable. The most recent choices survive a shuffle and a restart.
    string RotateLine(string key, string[] deck, bool clean, bool? strong)
    {
        var eligible = Enumerable.Range(0, deck.Length).Where(i => !clean || !HasSwear(deck[i])).ToList();
        if (eligible.Count == 0) return "";
        List<int> used, tail;
        if (!s.spokenOrder.TryGetValue(key, out used))
        {
            used = new List<int>();
            if (key.StartsWith("v4:"))
                used.AddRange(eligible.Where(i => s.knownJokes.Contains(Canonical(deck[i]))));
            s.spokenOrder[key] = used;
        }
        used.RemoveAll(i => i < 0 || i >= deck.Length);
        if (!s.spokenOrder.TryGetValue("tail:" + key, out tail))
        {
            tail = used.AsEnumerable().Reverse().Take(10).Reverse().ToList();
            if (key.StartsWith("v4:"))
                tail = s.lastHundred.Select(x => Array.IndexOf(deck, x)).Where(i => i >= 0).Reverse().Take(10).Reverse().ToList();
            s.spokenOrder["tail:" + key] = tail;
        }
        if (eligible.All(used.Contains)) used.Clear();
        var pool = eligible.Where(i => !used.Contains(i)).ToList();
        // Keep as many recent lines out of the next draw as the available pool allows.
        foreach (var i in tail.AsEnumerable().Reverse())
            if (pool.Count > 1) pool.Remove(i);

        var previous = s.history.AsEnumerable().Reverse().Take(2)
            .Select(row => row.Split(new[] { "  ·  " }, StringSplitOptions.None).Last()).ToArray();
        var shuffled = pool.OrderBy(i => rng.Next()).ToList();
        var preferred = shuffled.Where(i => !strong.HasValue || HasSwear(deck[i]) == strong.Value).ToList();
        if (preferred.Count == 0) preferred = shuffled;
        int index = preferred.First();
        foreach (var i in preferred)
        {
            if (previous.Any(x => Opening(x) == Opening(deck[i]) || Similar(x, deck[i]))) continue;
            index = i;
            break;
        }
        used.Add(index);
        tail.Add(index);
        if (tail.Count > 10) tail.RemoveAt(0);
        return ExpandLine(deck[index]);
    }

    string NextLine(string situation, string fallback)
    {
        string[] lines;
        if (!RawMode || !repertoire.TryGetValue(situation, out lines))
            return fallback;
        if (situation == "laugh" || situation == "rage" || situation == "finger")
        {
            string extra = TakeGenerated(situation, true);
            if (extra != null)
            {
                TrackJoke(extra);
                return extra;
            }
        }
        return RotateLine(situation, lines, false, null);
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

            var tail = s.spokenOrder["tail:" + pair.Key].ToList();
            var again = NextLine(pair.Key, "");
            Verify(again.Length > 0 && !tail.AsEnumerable().Reverse().Take(Math.Min(10, pair.Value.Length-1))
                .Any(i => ExpandLine(pair.Value[i]) == again), "recycle " + pair.Key);
        }

        Verify(count == 496, "unique lines " + count + " in " + repertoire.Count + " situations, including reload");
        s.spokenOrder.Clear();
        s.history.Clear();
        lockTo = 0;
        foreach (var item in new Dictionary<string,int>{{"laugh",20},{"rage",12},{"finger",10},{"drag",12},{"dodge",8}})
            s.spokenOrder[item.Key] = Enumerable.Range(0,item.Value).ToList();
        s = json.Deserialize<Settings>(json.Serialize(s));
        var lastTen = new Queue<string>();
        for (int i = 0; i < 130; i++)
        {
            if(i == 68) s = json.Deserialize<Settings>(json.Serialize(s));
            React("laugh");
            if(s.history.Count != i+1 || lastTen.Contains(line.Text)) throw new Exception("click " + i);
            lastTen.Enqueue(line.Text);
            if(lastTen.Count > 10) lastTen.Dequeue();
        }
        Verify(s.history.Count == 130, "130 offline clicks after exhausted 4.0, restart, no repeat within 10");
        for(int i=0;i<15;i++){ React("rage"); Finger(); }
        Verify(s.history.Count == 160, "30 rapid rage and finger reactions");
        foreach(var pair in library)
        {
            var past = new Queue<string>();
            for(int i=0;i<pair.Value.Length*3;i++)
            {
                string v = Choose4(pair.Key, idleKeys.Contains(pair.Key));
                if(v.Length == 0 || past.Contains(v)) throw new Exception("rotation " + pair.Key);
                past.Enqueue(v);
                if(past.Count>Math.Min(10,pair.Value.Length-1))past.Dequeue();
            }
        }
        Verify(true, "3 rounds for all automatic and object decks");
        s.spokenOrder.Clear();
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




