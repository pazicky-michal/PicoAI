# Overenie vydania 4.2

Spusť PicoAI 4.1.exe s argumentom --test pre izolované testovacie nastavenia. Výsledky a snímky sú v novom priečinku PiCo-test-* v pracovnom adresári. Parametre --test --timed samostatne overia ukončenie cez krížik. Súbor test-log.txt obsahuje záznam z overenia vydania.

Overené boli prechody stavov a simulované časové kroky, fyzika, nastavenia, výber viet, slovenský hlas SAPI do pamäte a snímanie vlastného testovacieho okna. Pri kontrole obrázkov sa vypína úvodná zmena mierky. Čas vypnutia zahŕňa štart programu.

Neoverené zostali živý mikrofón, rozhovor s externým modelom, hlasitosť na reproduktoroch, dlhodobá záťaž a manuálne ovládanie na viacerých monitoroch.

Testy zahŕňajú 130 kliknutí s obnovením nastavení, 30 rýchlych reakcií, tri kolá výberu textov pre predmety a komentáre a simulovaný klik cez udalosti WPF vrátane bubliny a syntézy hlasu do pamäte.

4.2 kontroluje 102 reakcií na klikanie, nadávky v jednotlivých vetách, vlastný text, Chill aj náladu pri prvom kliknutí.
