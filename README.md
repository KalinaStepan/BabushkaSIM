# Babushka SIM

![Babushka SIM – titulní obrazovka](Preview/Main.png)

**Babuška vyrazila pro chleba. Pak začal výprodej.** Probojuj se supermarketem, ve kterém každé dveře vedou do jiného oddělení. Najdi lepší zbraň, ulož nákup u pokladny SAFE a rozhodni se, jestli ještě riskovat další chodbu, nebo zamířit k východu.

**Beta 0.3 · Windows x64 · 1 hráč · anglické rozhraní · [český návod](HRAT.txt)**

## Jak si zahrát

1. V sekci **Releases** otevři **Babushka SIM 0.3 Beta** a stáhni `BabushkaSIM-0.3-Windows.zip`.
2. Rozbal celý archiv a spusť `BabushkaSIM.exe`. Složky s daty ponech vedle aplikace. Unity pro hraní nepotřebuješ.
3. Zvol **Play**. V bytě stiskni **Enter** a potvrď **Enter Market**. U první zbraně stiskni **E** a potom **Q**.

Hra obsahuje stylizované násilí. V **Settings** můžeš vypnout krev, omezit částice a snížit otřesy kamery.

![Průchod do dalšího oddělení a souboj](Preview/Gameplay.gif)

| Ovládání | Akce |
| --- | --- |
| WASD a myš | Pohyb a míření |
| Levé a pravé tlačítko myši | Lehký a těžký útok |
| Mezerník | Úskok |
| E | Sebrání předmětu, prohledání regálu, SAFE nebo EXIT |
| Q, F, R | Vybavení zbraně, léčení, oprava |
| M podržet | Pozastavit hru a prohlédnout sousední místnosti |
| Tab | Batoh během výpravy nebo skříň doma |
| Esc | Pauza nebo návrat |

## Novinky ve verzi 0.3

Dveře mezi odděleními navazují na fyzické chodby. Kamera sleduje skutečně ušlou vzdálenost a při couvání se vrátí. Směr ovládáš klávesami WASD. E slouží k interakcím s předměty, zajištění batohu a odchodu domů. Uzávěr se aktivuje po překročení konce chodby.

Babuška se pohybuje rychlostí 268 px/s a Gopnik 308 px/s. Základní výdrž se obnovuje o 47 bodů za sekundu a úskok má rychlost 690 px/s. Kratší nápřahy a rozestupy mezi ranami doplňuje rychlejší pronásledování. Vizuální styl využívá ručně navrženou titulní ilustraci, stínování, opotřebené povrchy, nové siluety postav a upravené animace.

## Otevření projektu v Unity

1. V Unity Hub přidej složku BabushkaSIM, ve které přímo leží Assets, Packages a ProjectSettings. Projekt vznikl v Unity 6000.6.4f1.
2. V projektu otevři Assets/_Game/Scenes/Boot.unity a stiskni Play. Černé okno Game mimo Play je v pořádku. Scéna se vykresluje za běhu.
3. V nabídce Babushka zvol Run gameplay checks pro testy nebo Build Windows x64 pro sestavení včetně testů. Výsledek vznikne v Build/Windows. Distribuuj celý obsah této složky kromě případných ladicích dat se značkou DoNotShip.
4. V editoru i ve Windows se ukládá do Application.persistentDataPath. Pokud nelze zapisovat do AppData, hra pro Windows zkusí složku Saves vedle programu. Obě verze mohou používat stejný profil. Nehraj na stejném profilu současně v obou. Když nelze zapisovat nikam, samostatná hra přejde do jasně označeného režimu GUEST a po zavření se postup ztratí.

## Další ukázky

![Plynulý přechod](Preview/Passage.png)

![Zásah pánví a páté kombo](Preview/Gore.png)

![Sousední místnosti při držení M](Preview/Map.png)

## Kde co upravit

| Soubor v Assets/_Game/Scripts | Obsah |
| --- | --- |
| Babushka.cs | Unity, vstup, čas, přenos vykresleného obrazu, zvuk |
| Catalog.cs | Hodnoty zbraní, dovedností, postav a cen, profil a bezpečný zápis JSON |
| Game.cs | Stavy hry, výprava, batoh, zabezpečení, odměny a ztráty |
| Market.cs | Průchodnost, navigace, kolize, viditelnost a populace |
| Dungeon.cs | Větvení mapy, generování půdorysů a odměny za volbu cesty |
| Doors.cs | Mapa pod klávesou M, překážky a dveře |
| Passage.cs | Spojené souřadnice, chodby, kamera a současné zobrazení dvou místností |
| Cover.cs | Titulní ilustrace, nápis a hlavní nabídka |
| Foundry.cs | Světlo, materiály, struktura podlahy a příprava sousedních místností |
| Juice.cs | Částice, krvavé stopy, kombo, odměny, úskok a oblouky úderů |
| Combat.cs | Zásahy, úskok, stamina, chování NPC a fáze bosse |
| Pixels.cs | Kreslicí funkce, barvy a vlastní rastrové písmo |
| Characters.cs | Postavy, animace, zbraně a předměty |
| Apartment.cs | Byt, vybavení a interakce |
| MarketArt.cs | Oddělení, regály, předměty, ukazatele stavu a bojové efekty |
| Interface.cs | Obrazovky, obchod, vybavení, dovednosti a nastavení |
| Soundtrack.cs | Syntéza hudby ve čtyřech režimech a zvukové efekty |

Vše běží v jedné ortografické scéně. Rozhraní, bitmapová grafika i efekty se vytvářejí kódem v rozlišení 640 × 360 s bodovým filtrováním. Herní objekty žijí v datovém modelu, takže v Hierarchy uvidíš především kameru s komponentou Babushka. Při změnách grafiky upravuj příslušné třídy. Fyzika a navigace využívají vlastní mřížku a krokování do 1/60 s. Použitá verze Unity může zobrazovat upozornění na starší Input Manager a vestavěný způsob vykreslování. Změna projektu na výhradně nový Input System by vyžadovala přepsat vstup v Babushka.cs.

## Pravidla této bety

- Vybavená zbraň stojí mimo batoh. Zajištění přesune pouze obsah batohu do zásilky. Při zavření nebo pádu se poslední uložená zásilka připíše jednou. Bezpečné místo je minimálně v každé druhé místnosti. Východ se objevuje nejpozději ve třetí místnosti.
- Rozmístění generuje zvláštní proud náhodných čísel pro mapu, předměty a NPC. Při každé výpravě se mění výchozí seed. Hra uchovává aktuální místnost a dvě až tři možné následující místnosti. Po průchodu se vstup uzavře, pokračování se dopočítá podle zvolené brány a ostatní větve se uvolní. Mapa roste průběžně bez pevného posledního patra. Klávesa M zobrazuje vygenerované sousedy a během náhledu pozastavuje simulaci. V každém bloku sedmi místností čekají Security a Moderator. Porážka Moderatora otevírá bránu vpřed v dané výpravě.
- Level je omezen na 500. Beta používá 20 uzlů, maximálně 42 utracených bodů a žádný reset. Všech 20 uzlů proto nelze koupit současně. Číselné hodnoty jsou první nastavení pro hraní a ladění.
- Dialogy NPC nahrazují syntetizované krátké zvuky. Chybí nahraný dabing. Obsah po betě včetně více než 200 dovedností zatím není součástí hry.

## Testy

Editorový příkaz kontroluje skutečný serializátor Unity, obnovu uloženého profilu, jednorázovou pokladnu, ztráty po smrti, odchod a průchodnost 500 map. Používá izolovanou dočasnou složku.

Ve složce Tests jsou i oddělené testy čistého C# modelu pro Windows, které nepoužívají editor. Spouští se přes Tests/Run.ps1 s dostupným .NET SDK a .NET Framework 4.8. Zahrnují 2 000 map, dalších 1 000 průchodů mezi místnostmi, kontrolu návaznosti všech čtyř směrů a osmi půdorysů, souvislého pohybu kamery, zastavení a návratu z chodby, úskoku a pronásledování u dveří, bonusy za kombo, testy boje, progrese, zvuku, všech pěti slotů a vykreslení herních obrazovek. Výsledky vzniknou v Temp/ModelTests. Tyto testy používají pro JSON záložní implementaci, proto jsou součástí projektu také testy přímo v Unity.

Hotovou hru lze ověřit příkazem `BabushkaSIM.exe -batchmode -nographics -babushka-check -logFile kontrola.log`. Test používá dočasnou podsložku, oddělenou od hráčských profilů. Výsledek BABLO PASS obsahuje typ ukládání (disk nebo guest), obnovu zásilky a průchod 128 místnostmi. V režimu guest testuje návrat k profilu pouze v paměti.

Dlouhodobé vyvážení obtížnosti, průměrná délka výpravy a výkon napříč různými počítači ještě vyžadují hraní a měření.
