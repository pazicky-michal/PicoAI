# PicoAI 4.2 • Windows x64

[Stiahnuť PicoAI 4.2 pre Windows](https://github.com/pazicky-michal/PicoAI/releases/download/v4.2/PicoAI.4.2.exe) · [Podrobnosti vydania](https://github.com/pazicky-michal/PicoAI/releases/tag/v4.2)

Vo verzii 4.2 režim ABSOLÚTNY KOKOT reaguje nahnevane už na prvé kliknutie. Pri výbere režimu sa vulgarita, agresivita a intenzita nadávok nastavia na 100 %. Pri maximálnej intenzite sa pred zobrazením a čítaním kontroluje každá veta vrátane AI odpovedí. Vlastné hlášky zostávajú v pôvodnom znení. V drsnom režime má bežné kliknutie 50 viet a opakované klikanie 32. Pri kliknutí sa použije pripravená veta bez čakania na sieť. Tvoje uložené nastavenia z verzie 4.0 zostanú zachované.

Na zostavenie zo zdrojov potrebuješ Git LFS. Po klonovaní repozitára spusti v PowerShelli v jeho koreňovom priečinku nasledujúce príkazy.

```powershell
git lfs install --local
git lfs pull
.\src\build.ps1
```

## Ovládanie 4.2

Klikni na kôš a vyber predmet. Rovnakú voľbu nájdeš v paneli Interakcie. Predmet presunieš potiahnutím. Esc vyslobodí postavu.

- Práčka po vložení postavy ponúkne 5, 10 alebo 15 sekúnd prania. Posledný program dočasne zmenší avatara na polovicu.
- Mraznička po piatich sekundách vyhodí kocku. Hoď ju o okraj obrazovky. Ľad rozbiješ piatimi kliknutiami alebo sa roztopí po 26 sekundách.
- Kávovar pripraví espresso po kliknutí na šálku alebo zelené tlačidlo. Hotovú šálku pretiahni na avatara. Piata káva spustí 15 sekúnd lietania. Menu otvoríš kliknutím na okraj kávovaru.
- Portály presúvaj samostatne. Koliesko otáča smer výstupu, Ctrl + koliesko mení veľkosť. Modrý daj dole, oranžový priamo nad neho so šípkou nadol. Prelet ukončíš chytením postavy.

V Interakciách nastavíš AMOK, automatické komentovanie, kontext, vulgaritu aj interval 5 až 120 sekúnd. Predvolený interval je 10 sekúnd aktivity. Po piatich sekundách bez vstupu sa počítanie pozastaví. Pri rozprávaní alebo inej dôležitej reakcii sa komentár preskočí. Písanie sa iba odhaduje zo vstupu pri nehybnom kurzore. Aplikácia nečíta písané znaky. Kontext aplikácií a obrazu vyžaduje samostatne povolené sledovanie.

Lokálne je pripravených 187 automatických komentárov, 137 hlášok k štyrom novým predmetom a 496 reakcií drsného režimu. Po vyčerpaní zásoby sa vety danej situácie znova premiešajú. Ak je v nej aspoň 11 dostupných viet, výber preskočí posledných 10. Kratšie zoznamy využijú všetky možnosti pred opakovaním. Podobnosť sa odhaduje podľa začiatkov, spoločných slov a vybraných synoným. Pamäť uchováva posledných 100 nových komentárov a reakcií, až 3 000 normalizovaných textov a poradie starších reakcií. Vymazanie pamäte ich odstráni.

Ak si zapol AI, aplikácia môže žiadať ďalšie vety od zvoleného modelu. Posiela aj ukážky a až osem nedávnych hlášok. Pri OpenAI môžu vzniknúť poplatky. Doplnenie hlášok sa spúšťa najviac raz za 45 sekúnd, samostatné požiadavky chatu, reakcií a obrazu majú vlastné intervaly.

Vlastné vety majú prednosť podľa zvoleného režimu. Pri jedinej vlastnej vete v režime Iba moje sa veta môže opakovať. Pripojená AI môže vytvárať aj podobné vtipy.

## Hlášky

Klikni pravým tlačidlom na postavu a otvor Hlášky podľa situácie alebo nájdi Hlášky v bočnom paneli. Vyber situáciu a napíš jednu vetu na riadok. Tlačidlo Vyskúšať vetu použije riadok s kurzorom. Zmeny sa ukladajú pri odchode z poľa a pri zatvorení.

- Automaticky ponecháva výber postave. Vlastné vety zostanú uložené.
- Občas aj moje použije vlastné vety približne v tretine prípadov. Tento režim sa zapne pri prvom zadaní vety.
- Iba moje strieda vlastné riadky. Pri prázdnom zozname postava vyberie sama.
- {meno}, {kos} a {hnev} sa zmenia na meno avatara, počet vhodení do koša a aktuálnu nasratosť.
- Pre kôš sú zvlášť priblíženie, vhodenie, pobyt a návrat. Opakované frflanie vnútri koša môžeš vypnúť samostatne. Pri dlhých vetách sa ich do pobytu zmestí menej. Pri umlčaní ostávajú bubliny.
- Vlastné vety sa ukladajú lokálne. Po použití sa stanú súčasťou histórie, ktorú môže dostávať zvolený model rozhovoru.

## Prvé spustenie

1. Ukonči staršiu verziu cez fialovú ikonu pri hodinách. Môže bežať len jedna kópia.
2. Spusti **PicoAI 4.2.exe**. Voliteľný **PicoAI 4.2-Setup.exe** vznikne pri zostavení zo zdrojov. Inštalátor rozpoznáva príponu názvu `-Setup.exe`, preto ho nepremenuj. Vytvorí odkazy na ploche a v ponuke Štart. Ak bol zapnutý automatický štart, aktualizuje jeho cieľ. Inštalátor aj aplikácia sú bez digitálneho podpisu.
3. Potrebuješ Windows 10 alebo 11, .NET Framework 4.8 a na lokálne modely kompatibilný procesor x64 a knižnice Visual C++ x64. Každé EXE má približne 523 MB vrátane oboch lokálnych modelov. Pri prvom použití sa modely rozbalia do používateľského profilu, spolu asi 523 MB navyše.
4. Existujúce meno, vzhľad, pamäť, voľbu modelu a kľúč aplikácia prečíta z pôvodného priečinka `%LOCALAPPDATA%\PiCoAI`. Na úplne lokálnu prevádzku vyber **Súkromie a AI → Vstavané reakcie**, v karte Hlas ponechaj lokálny Whisper a v Súkromie a AI zapni lokálnu analýzu obrazu.

## Snímanie a diagnostika

Sledovanie a mikrofón sú pri každom štarte vypnuté. V **Súkromie a AI** skontroluj výnimky, oddelené čiarkou. Zhodu hľadáme v názve procesu a titulku. Na výber sú tri režimy.

- **Sledovať iba aplikácie a čas** kontroluje popredie každú sekundu bez obrazu. Časy vrátane nečinnosti sa sčítavajú v Štatistikách.
- **Analyzovať obraz lokálne • SmolVLM** zapína vstavaný obrazový model. Po otvorení inej aplikácie sa analyzuje jej klientská oblasť. Model vracia krátky opis v angličtine. Slovenské komentáre sa vyberajú podľa rozpoznaného obsahu a aplikácie. Popis môže byť nepresný.
- **Povoliť odosielanie obrazu** vyžaduje samostatný súhlas. Používa gpt-4.1-mini alebo zvolený multimodálny model Ollama. Odosiela sa obrázok, názov aplikácie a kontext komentárov. Pri OpenAI môžu vznikať poplatky už každé 3 až 5 sekúnd.

Po zapnutí prepni na iné okno. **Diagnostika** zobrazuje stav, proces, čas snímky a úspešnej analýzy, výsledok, počet požiadaviek, preskočené zábery a chyby. Vlastné okná vrátane panela sú vylúčené. Pri návrate preto zostane viditeľný výsledok predchádzajúcej analýzy. Nové okno sa spracuje pri najbližšej kontrole. Súbežné obrazové požiadavky sa neradia do frontu. Interval je cieľový, pomalý model alebo neodpovedajúce okno ho môže predĺžiť. Pri minimálnych zmenách sa predvolene porovná iba mriežka farieb. Žiadne snímky obrazovky z bežnej prevádzky sa neukladajú na disk.

PrintWindow sníma aktívne okno, nie celý monitor. Niektoré hry, chránené videá a hardvérovo vykreslené aplikácie môžu vrátiť čierny alebo neaktuálny obraz. Výnimky nezaručujú rozpoznanie všetkých tajných údajov. Pred zadávaním hesiel, platbami alebo súkromnou prácou klikni na **červený indikátor**. Zastaví snímanie, mikrofón a rozpracované požiadavky. Už prenesené dáta sa nedajú vziať späť. Pozorovaný obsah sa nepoužíva na ovládanie počítača.

## Hlas a rozhovor

- **Hlas → Test vstupu** meria 6 sekúnd bez prenosu zvuku. Vyber správny vstup, skontroluj živú úroveň a povolenia Windows. Ak je ticho, vyskúšaj iný vstup. Pri citlivom mikrofóne zvýš prah reči. Hlasový výstup over cez Vyskúšať hlas. Pre slovenčinu použi nainštalovaný hlas Microsoft Filip.
- V Rozhovore podrž **Drž a hovor** alebo zapni nepretržité počúvanie. Reč ukončí pauza približne 0,8 sekundy alebo limit 25 sekúnd. Počas prepisu, odpovede a doznievania hlasu má automatický režim prestávku. Má tak predchádzať spätnej väzbe. Na prerušenie použi tlačidlo Prerušiť alebo klikni na avatara. **Ctrl + Alt + M** prepne hlas. Mikrofon tým nevypneš.
- Predvolený lokálny prepis používa viacjazyčný Whisper small. Po vypnutí lokálneho prepisu je potrebné OpenAI a zvuk sa odošle na prepis cez whisper-1. Lokálny prepis ponechá audio na počítači, ale text prepisu dostane zvolený model rozhovoru. Slang, nezreteľná reč a hluk môžu zhoršiť presnosť.
- Vstavané reakcie a jednoduché odpovede fungujú bez kreditu. Voľný generatívny rozhovor vyžaduje model Ollama na 127.0.0.1:11434 alebo platný kľúč a dostupnú kvótu OpenAI. V Súkromie a AI použi Nájsť modely Ollama alebo Uložiť a zapnúť. Tlačidlo Test modelu v Diagnostike posiela krátku textovú požiadavku. Úspech nepotvrdzuje podporu obrazu. Pri chybe 429 skontroluj diagnostiku a svoj účet. Pri vyčerpanej kvóte použi vstavané reakcie alebo Ollama.
- OpenAI sa po zvolení uloží aj pre ďalšie spustenia. Model môže dostávať správy, osobnosť, poznámky, posledné záznamy vrátane aktivít a generuje aj reakcie dopredu. Lokálny režim snímania sám nevypína cloudový rozhovor. Na prácu bez externých volaní treba zvoliť aj vstavaný rozhovor.
- Kľúč je chránený Windows DPAPI. Nastavenia, poznámky, posledných 160 záznamov, počítadlá a časy sú lokálne v settings.json a okrem kľúča sú čitateľné v rámci účtu. Pamäť možno upraviť a vymazať. Mikrofónové nahrávky spracúva aplikácia v pamäti.

## Postava

Ľavým tlačidlom ťahaj, rýchlym švihom a pustením hádž. Pomalé pustenie uloží pozíciu. Rýchlo striedaj smer na trasenie. Po viacerých silných nárazoch sa zahrá falošná smrť. Pri opakovanom chytaní môže avatar nakrátko utiecť. Počas úteku sa stále dá chytiť. **Ctrl + koliesko**, posuvník alebo pravé tlačidlo → Veľkosť menia mierku od 25 do 400 %. Pri 100 % má postava výšku 190 bodov WPF.

Fialový kôš môžeš presunúť. Pusť nad ním avatara a počkaj približne 9 až 10 sekúnd. Kôš nepracuje so súbormi ani systémovým košom. Pravým tlačidlom na koši sa dajú otvoriť Interakcie. Tu sú aj samostatné prepínače, počítadlá, ukážky a indikátor nasratosti. Žiarlivosť sleduje prechod medzi aktívnymi aplikáciami, takže reaguje aj pri prepnutí karty bez zatvorenia služby. Pri vypnutí sledovania sa služby nerozpoznávajú.

V Osobnosti zvoľ 🔥 ABSOLÚTNY KOKOT na najvulgárnejší režim. Príkaz „Buď ticho“ umlčí hlas. Vlastné PNG a GIF nemajú kostru ani samostatné oči a ústa. Plná mimika patrí piatim vstavaným postavám.

Tlačidlo **Skryť panel** ponechá postavu aktívnu. Esc v paneli navyše zastaví vstupy. Krížik a Ukončiť spustia rozlúčku. Klikni na postavu alebo zopakuj ukončenie cez systémovú lištu na preskočenie. Preklikávanie a návrat doľava nájdeš cez ikonu pri hodinách.

## Vývoj a vydania

Zdrojový kód, ikona a závislosti sú v src. Príkazy v PowerShelli spusti z priečinka nad src.

```powershell
powershell.exe -NoProfile -File .\src\build.ps1
Start-Process '.\PicoAI 4.2.exe'
```

Pre každú ďalšiu aktualizáciu použi nasledujúci príkaz raz na vydanie. Zvýši vedľajšie číslo z 4.2 na 4.3, potom 4.4 atď. Bežné opakované zostavenie rovnakého vydania číslo nemení. Zdrojom verzie je src/version.txt. Skript generuje Version.cs, údaje vo Windows, názvy EXE a názvy odkazov.

```powershell
powershell.exe -NoProfile -File .\src\build.ps1 -Update
```

Na odinštalovanie vypni automatický štart a ukonči aplikáciu. Odstráň odkazy zo Štartu a plochy, nainštalované EXE a prípadne priečinky eyes-30b a speech-30b. Celý priečinok %LOCALAPPDATA%\PiCoAI odstráň iba ak chceš zmazať aj spoločnú pamäť, nastavenia a kľúč všetkých verzií.

## Závislosti

NAudio 1.10.0, whisper.cpp v1.7.6 s Whisper small Q5_1 a llama.cpp b13435 so SmolVLM-256M-Instruct Q8_0. Knižnice a modely sú pribalené v src/eyes.zip a src/speech.zip s licenciami. Lokálny obrazový proces sa spúšťa na náhodnom porte 127.0.0.1 s dočasným tokenom a ukončí sa po vypnutí sledovania. Hlasový model sa spúšťa pre jednotlivé vety.







