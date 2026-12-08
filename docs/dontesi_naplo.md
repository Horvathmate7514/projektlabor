# Döntési és feltételezési napló

A kiírás előírja, hogy a dokumentációban megjelenjen: **milyen feltételezéseket tettünk, milyen alternatívák merültek
fel, milyen szempontok alapján döntöttünk, és milyen következményei vannak a döntéseknek.** Minden ilyen döntést itt,
a meghozatal pillanatában rögzítünk, hogy a dokumentáció írásakor ne kelljen utólag rekonstruálni.

Állapot: *javasolt* · *elfogadott* · *felülírva (→ D-XXX)*

---

## D-001 – Fizikai törlés helyett állapotalapú logikai törlés

- **Állapot:** elfogadott (a kiírás előírja) · **Terület:** adatmodell

**Kontextus.** Az eszközök megszűnhetnek (selejtezés, elvesztés, lopás), de a korábbi leltárak eredményének és az
eszköz történetének visszakereshetőnek kell maradnia.

**Alternatívák.** 1) Egyetlen állapotmező az eszköz táblában, felülírással. 2) Állapotmező + külön állapotváltozás-napló.
3) Teljes temporális tábla, minden mező verziózásával.

**Döntés.** **2.** – az aktuális állapot gyorsan lekérdezhető, a teljes történet mégis megmarad.

**Következmények.** Minden lekérdezésnél figyelni kell az állapot szerinti szűrésre (pl. a hiányzó eszközök listájában
ne szerepeljen a leltár előtt selejtezett tétel).

---

## D-002 – A leolvasás eseményként tárolódik

- **Állapot:** elfogadott · **Terület:** leltárlogika, adatmodell

**Kontextus.** Kezelni kell a mennyiségeket, a túlbeolvasást, a véletlen ismételt beolvasást és ezek javítását.

**Alternatívák.** 1) Eszközönként egy „megtalálva” jelző és egy darabszámláló. 2) Minden beolvasás külön esemény,
a darabszám ezekből számítva, javítás sztornóval. 3) Az 1. és 2. kombinációja gyorsítótárazott számlálóval.

**Döntés.** **2.**, szükség esetén később 3.-ra bővítve, ha a teljesítmény indokolja.

**Következmények.** Visszakereshető, ki mikor hol olvasta be az eszközt; a sztornó nem töröl. Az összesítő
lekérdezéseket indexekkel kell támogatni (lásd D-012).

---

## D-003 – Elvárt állomány pillanatképe a leltáridőszak nyitásakor

- **Állapot:** elfogadott · **Terület:** adatmodell, leltárlogika

**Kontextus.** A korábbi leltárak eredményét meg kell őrizni, de a forrásadatok időközben változnak. Egy több éve
lezárt leltár összevetése a *mai* forrásadatokkal hamis eredményt adna.

**Alternatívák.** 1) Mindig a mai forrásadatokkal hasonlítunk. 2) A forrásadatok történetéből rekonstruáljuk az akkori
állapotot. 3) Pillanatkép (`ElvartTetel`) a leltáridőszak megnyitásakor.

**Döntés.** **3.** – egyszerű, gyors, egyértelműen reprodukálható; a tárhelyigény elhanyagolható.

**Következmények.** A leltáridőszak alatt felvett új eszközöket külön kell kezelni: a pillanatkép kézzel bővíthető,
a bővítés naplózódik.

---

## D-004 – Kliens- és szervertechnológia: WPF + ASP.NET Core

- **Állapot:** elfogadott – az oktató jóváhagyta · **Terület:** architektúra

**Kontextus.** A kiírás asztali (nem webes) klienst és valódi kliens–szerver architektúrát ír elő.

**Alternatívák.** WPF + ASP.NET Core · Avalonia UI + ASP.NET Core · JavaFX + Spring Boot · Qt (C++) · PySide6 + FastAPI.

**Szempontok.** Csapat tapasztalata, GUI-képességek (adatrács, MVVM), kliens–szerver ökoszisztéma, Excel-kezelés,
bemutathatóság.

**Döntés.** **WPF + ASP.NET Core** – közös C#/.NET nyelv kliensen és szerveren, érett asztali keretrendszer és
szerveroldali ökoszisztéma.

**Következmények.** A kliens csak Windowson fut (F-32 feltételezés). Nem vállalunk többplatformos működést.

---

## D-005 – Adatbázis: Microsoft SQL Server

- **Állapot:** elfogadott · **Terület:** adatbázis

**Kontextus.** Relációs adatbázis kell, amely az elvárt állományt, a leltáreredményeket és a történeti adatokat is
tárolja, és jól illeszkedik a .NET-es szerverhez.

**Alternatívák.** MS SQL Server · PostgreSQL · MySQL/MariaDB · SQLite.

**Szempontok.** .NET- és EF Core-integráció, szűrt (feltételes) indexek támogatása, fejlesztői gépen való
telepíthetőség, a csapat korábbi tapasztalata.

**Döntés.** **MS SQL Server** (Developer vagy Express kiadás). Szűrt egyedi indexeket használunk az aktív kódokra és
a lezáratlan történeti sorokra, amit ez az adatbázis natívan támogat.

**Következmények.** A fejlesztéshez mindenkinek telepítenie kell egy SQL Server példányt (vagy konténerben futtatnia).
Az SQLite legfeljebb automatizált tesztekhez jöhet szóba. A bemutatóhoz elő kell készíteni egy feltöltött adatbázist.

---

## D-006 – Adatelérés: Entity Framework Core

- **Állapot:** elfogadott · **Terület:** szerver, adatelérés

**Alternatívák.** EF Core · Dapper · a kettő vegyesen.

**Szempontok.** Migrációk kezelése, fejlesztési sebesség, tanulási görbe, a bonyolult összesítő lekérdezések
teljesítménye.

**Döntés.** **EF Core**, kód alapú migrációkkal. Ha egy összesítő lekérdezés (például a leltár-összehasonlítás)
lassúnak bizonyul, azt egyedi SQL-lel vagy nézettel váltjuk ki – ezt a döntést akkor külön rögzítjük.

**Következmények.** Az adatbázis-séma a C# osztályokból és a Fluent API konfigurációból áll elő, a séma változásait
migrációk követik, így a repóból bárki fel tudja építeni ugyanazt az adatbázist.

---

## D-007 – Kommunikáció: REST (HTTP + JSON)

- **Állapot:** elfogadott · **Terület:** kommunikáció

**Alternatívák.** REST · REST + SignalR · gRPC.

**Szempontok.** Egyszerűség, tesztelhetőség (Swagger, Postman), a csapat tapasztalata, a valós idejű értesítés igénye.

**Döntés.** **REST**, HTTPS felett, JSON adatokkal. Valós idejű értesítést egyelőre nem valósítunk meg; a leltározás
előrehaladása kérésre frissül.

**Következmények.** Ha később mégis kell élő frissítés (például párhuzamosan dolgozó leltározóknál), az SignalR-rel
külön kiegészítésként építhető be, a REST-végpontok érintése nélkül.

---

## D-008 – Excel-kezelés: ClosedXML

- **Állapot:** elfogadott · **Terület:** import, export

**Alternatívák.** ClosedXML · EPPlus · NPOI.

**Szempontok.** Licenc, API egyszerűsége, formázott riportok készítése.

**Döntés.** **ClosedXML** (MIT licenc, korlátozás nélkül használható), a forrásadatok importálásához és a riportok
exportálásához egyaránt.

**Következmények.** Csak `.xlsx` formátumot kezelünk. Ha a forrásfájl régi `.xls`, azt előbb át kell alakítani –
ezt az importáláskor egyértelmű hibaüzenettel jelezzük.

---

## D-009 – Kiegészítő funkció és könyvtárai

- **Állapot:** elfogadott – az oktató jóváhagyta · **Terület:** kiegészítő funkció

**Döntés.** Webkamerás vonalkód-beolvasás (**OpenCvSharp4** + **ZXing.Net**), valamint címke- és
leltárjegyzőkönyv-generálás (**QuestPDF** + ZXing.Net rajzolás). Részletek:
[`03_alkalom/01_Kiegeszito_funkcio_javaslat.md`](../03_alkalom/01_Kiegeszito_funkcio_javaslat.md).

**Következmények.** A QuestPDF Community licencét a kódban be kell állítani, a feltételeit a bevezetés előtt
ellenőrizni kell.

---

## D-010 – Elsődleges kulcsok: `bigint` azonosító

- **Állapot:** elfogadott · **Terület:** adatmodell

**Alternatívák.** 1) Növekményes `bigint` azonosító. 2) `uniqueidentifier` (GUID). 3) Természetes kulcs (például SAP szám).

**Szempontok.** Index- és tárhelyigény, olvashatóság hibakereséskor, a természetes azonosítók változékonysága.

**Döntés.** **1.** – minden táblának saját, növekményes `bigint` azonosítója van. Az üzleti azonosítókra (SAP szám,
leltári szám) egyediségi megszorítás kerül, de nem ezek a kulcsok.

**Következmények.** Az SAP szám utólag javítható anélkül, hogy a kapcsolódó sorokat módosítani kellene.

---

## D-011 – Történetiség: saját történeti táblák

- **Állapot:** elfogadott · **Terület:** adatmodell

**Kontextus.** Az eszközök helyének, felelősének és állapotának változását követni kell.

**Alternatívák.** 1) Saját történeti táblák érvényességi időszakkal (`ErvenyesTol` / `ErvenyesIg`).
2) Az SQL Server rendszerverziózott (temporális) táblái. 3) Csak alkalmazásszintű naplózás.

**Szempontok.** Az adatbázis-független megoldás értéke, a lekérdezések egyszerűsége, az EF Core-támogatás,
az, hogy a hely és a felelős **üzleti** adat (nem csak technikai módosítási napló).

**Döntés.** **1.** – a hely, a felelős és az állapot változása önálló, üzleti jelentésű táblákban tárolódik.
Emellett minden adatmódosításról technikai `AuditNaplo` bejegyzés készül.

**Következmények.** Az „aktuális” sort szűrt egyedi index védi (`ErvenyesIg IS NULL`), így egy eszköznek egyszerre
csak egy érvényes helye és felelőse lehet.

---

## D-012 – Kódok normalizálása és egyedisége

- **Állapot:** elfogadott · **Terület:** adatmodell, leltárlogika

**Kontextus.** Ugyanaz a kód eltérő írásmóddal kerülhet be (szóközök, kis- és nagybetűk), a beolvasásnak mégis
biztosan találnia kell.

**Döntés.** Az `EszkozKod` táblában a nyers érték mellett tárolunk egy **normalizált** értéket (levágott szóközök,
nagybetűs alak), amelyet az adatbázis automatikusan számol. A keresés ezen történik, és erre kerül a **szűrt egyedi
index**: az aktív kódok normalizált értéke egyedi. A vezető nullákat jelentősnek tekintjük, tehát nem vágjuk le.

**Következmények.** Importáláskor az ütköző kódok hibaként jelennek meg az importnaplóban, és kézi rendezést igényelnek.

---

## D-013 – Megnevezések nyelve az adatbázisban és a kódban

- **Állapot:** javasolt · **Terület:** adatmodell, forráskód

**Kontextus.** A tervezési anyagok magyar fogalomneveket használnak (Eszköz, Leltárkörzet, Leolvasás).

**Alternatívák.** 1) Magyar, ékezet nélküli tábla- és mezőnevek. 2) Angol nevek. 3) Vegyes (angol kód, magyar adatbázis).

**Döntés.** **1.** – a tervezési dokumentumokkal és a feladatkiírás fogalmaival egyező, magyar, ékezet nélküli nevek.
A csoport a 3. alkalmon megerősíti; áttérés angolra csak most, a fejlesztés megkezdése előtt olcsó.

**Következmények.** A kód és a dokumentáció fogalmai egyeznek, ami a bemutatón és a védésen is előny.

---

## D-014 – MVVM a kliensen: CommunityToolkit.Mvvm

- **Állapot:** elfogadott · **Terület:** kliens

**Alternatívák.** CommunityToolkit.Mvvm · Prism · saját `ViewModelBase` és `RelayCommand`.

**Szempontok.** Ismétlődő kód mennyisége, tanulási görbe, függőség mérete, magyarázhatóság a bemutatón.

**Döntés.** **CommunityToolkit.Mvvm** – a Microsoft könnyű MVVM-csomagja; kódgenerálással (`[ObservableProperty]`,
`[RelayCommand]`) jelentősen kevesebb kézzel írt kód kell, és nem kényszerít ránk keretrendszert.

**Következmények.** A navigációt és a függőséginjektálást a kliensen magunknak kell megoldani (pl. a .NET beépített
DI-tárolójával). A generált kód működését mindenkinek értenie kell, hogy a bemutatón meg tudja magyarázni.

---

## D-015 – Hitelesítés: saját felhasználókezelés + JWT

- **Állapot:** elfogadott · **Terület:** szerver, biztonság

**Alternatívák.** Saját felhasználótábla + JWT · ASP.NET Core Identity + JWT · Windows-hitelesítés.

**Szempontok.** Illeszkedés az adatmodellhez (a `Felhasznalo` tábla több adatot tárol, mint név és jelszó),
bemutathatóság tartomány nélkül, átláthatóság a dokumentációban.

**Döntés.** **Saját felhasználókezelés.** A jelszó csak biztonságos, sózott hash-ként tárolódik (erre a .NET beépített
jelszó-hash eszközét használjuk, nem saját algoritmust). Belépéskor a szerver korlátozott érvényességű JWT tokent ad,
amely a felhasználó azonosítóját és szerepköreit tartalmazza; minden végpont ez alapján ellenőrzi a jogosultságot.

**Következmények.** A token aláíró kulcsa titok: nem kerülhet a repóba. A token lejárata és a kijelentkezés kezelése
a mi feladatunk. Ha később egyetemi címtárhoz kellene kapcsolódni, a hitelesítési réteg cserélhető.

---

## D-016 – WPF megjelenés és stíluskönyvtár

- **Állapot:** elfogadott (6. alkalom) · **Terület:** kliens, GUI

**Alternatívák.** Saját stílusok · WPF-UI (Fluent) · MaterialDesignInXamlToolkit · MahApps.Metro.

**Szempontok.** Vizuális igényesség, egységesség, a leltározó képernyő visszajelzési színeinek kezelése, függőség mérete.

**Döntés.** **Saját stílusok**, külső stíluskönyvtár nélkül, a 4. alkalmi látványterv színeire építve. A paletta a
`Stilusok/Szinek.xaml`, a vezérlők stílusa a `Stilusok/Vezerlok.xaml` fájlban van. A beolvasás visszajelzési színei
(zöld, narancs, sárga, lila, piros) egy helyen, a `JelzesSzinKonverter`-ben vannak megadva.

**Indoklás.** A látványterv már elkészült ezekkel a színekkel. A leltározó képernyő színes visszajelzései egy kész
témakönyvtár színrendszerével nehezebben kezelhetők, mint saját erőforrásokkal. Nincs további függőség, és minden
stílus megmagyarázható a bemutatón.

**Következmények.** Az összetettebb vezérlők (pl. a legördülő lista) a Windows alapmegjelenését tartják meg. Ha később
egységesebb, modernebb kinézet kell, a WPF-UI a stílusfájlok cseréjével bevezethető, a nézetek változtatása nélkül.
Részletek: `06_alkalom/04_Kliens.md`, 4. pont.

---

## D-017 – Konfiguráció és titkok kezelése a szerveren

- **Állapot:** elfogadott (4. alkalom) · **Terület:** szerver, biztonság

**Kontextus.** A szervernek adatbázis-kapcsolati adat és JWT aláíró kulcs kell. Ezek gépenként eltérnek, a kulcs
pedig titok (D-015).

**Alternatívák.** 1) Minden beállítás az `appsettings.json`-ban. 2) .NET felhasználói titkok (`dotnet user-secrets`).
3) Git által figyelmen kívül hagyott `appsettings.Local.json` + mintafájl a repóban, környezeti változókkal felülírható.

**Szempontok.** Ne kerüljön titok a repóba, egyszerű legyen beállítani, ugyanúgy működjön Visual Studióban, Riderben
és parancssorból, bemutatón gyorsan átírható legyen.

**Döntés.** **3.** Az `appsettings.json` csak a nem titkos alapértékeket tartalmazza (kibocsátó, célközönség, token
érvényessége). A gépfüggő és titkos értékek az `appsettings.Local.json`-ba kerülnek, amelyet a `.gitignore` kizár; a
repóban az `appsettings.Local.example.json` mutatja a szerkezetét. Környezeti változóval (pl. `Jwt__Kulcs`) minden
érték felülírható.

**Következmények.** A szerver induláskor ellenőrzi a JWT beállításokat (a kulcs legalább 32 karakter), és hiányzó
kapcsolati adatnál egyértelmű hibaüzenettel áll le, nem egy későbbi kérésnél hibázik.

---

## D-018 – Egységes hibaformátum: Problem Details

- **Állapot:** elfogadott (4. alkalom) · **Terület:** kommunikáció

**Alternatívák.** 1) Csak HTTP státuszkód, üres törzzsel. 2) Saját hibaobjektum. 3) Szabványos Problem Details
(RFC 9457, `application/problem+json`).

**Döntés.** **3.** Minden hibás válasz (400, 401, 403, 404, 500) Problem Details objektum, amelynek `detail` mezője
a felhasználónak megjeleníthető, magyar nyelvű üzenet. Az ASP.NET Core ezt beépítetten támogatja.

**Következmények.** A kliens egyetlen, közös hibakezelővel dolgozhatja fel a szerver összes hibáját. Váratlan
kivételnél a válasz nem tartalmaz belső részleteket (veremtartalom), azok csak a szerver naplójába kerülnek.

---

## D-019 – Alapértelmezetten minden végpont hitelesítést kér

- **Állapot:** elfogadott (4. alkalom) · **Terület:** szerver, biztonság

**Alternatívák.** 1) Minden végpontra egyenként `[Authorize]`. 2) Globális alapszabály (fallback policy), amely
alól a nyilvános végpontok kifejezetten kivételt kapnak.

**Döntés.** **2.** Csak a bejelentkezés (`POST /api/auth/login`) és az állapotlekérdezés (`GET /api/allapot`) érhető
el token nélkül. A szerepkör szerinti korlátozás a jogosultsági mátrix alapján a végpontokra kerül.

**Következmények.** Egy új végpont nem lehet véletlenül nyilvános – egy elfelejtett jelölés legfeljebb túl szigorú
lesz, nem túl engedékeny.

---

## D-020 – Célkeretrendszer: .NET 8 (LTS)

- **Állapot:** elfogadott (4. alkalom) · **Terület:** fejlesztőkörnyezet

**Alternatívák.** .NET 8 (hosszú távú támogatás) · .NET 9 (rövid távú támogatás) · .NET 10 (LTS).

**Szempontok.** Mindhárom tag gépén fordítható legyen, a használt könyvtárak stabil verziója elérhető legyen.

**Döntés.** Minden projekt `net8.0` (a kliens `net8.0-windows`) célra fordul. A `global.json` legalább 8.0-s SDK-t
kér, de újabb fő verziót is elfogad, így .NET 9 vagy 10 SDK-val is fordítható.

**Következmények.** A .NET 8 támogatása 2026 novemberében lejár; a félév második felében érdemes .NET 10-re
váltani. Ez a projektfájlok célkeretrendszerének és a csomagverzióknak a cseréjét jelenti, kódmódosítást várhatóan nem.

---

## D-021 – Controller-alapú API és rétegzett szerver

- **Állapot:** elfogadott (4. alkalom) · **Terület:** szerver, architektúra

**Alternatívák.** 1) Minimal API (végpontok közvetlenül a `Program.cs`-ben). 2) Controllerek + szolgáltatásosztályok.

**Döntés.** **2.** A controllerek csak a HTTP-réteget kezelik (bemenet, státuszkód); az üzleti logika
szolgáltatásosztályokban (`Szolgaltatasok/`) van, amelyeket függőséginjektálás ad át. Az adatátviteli típusok a
`Kozos` projektben vannak, amelyet a kliens is használ.

**Következmények.** Erőforrásonként egy controller, így a félév során bővülő API átlátható marad. A szolgáltatások a
HTTP-rétegtől függetlenül is tesztelhetők.

---

## D-022 – Kezdeti adatok a migrációban, demóadatok külön szkriptben

- **Állapot:** elfogadott (4. alkalom) · **Terület:** adatbázis

**Kontextus.** A kódtípusok, eszközállapotok és szerepkörök nélkül a rendszer nem működik; a bemutatóhoz és a kézi
teszteléshez ezen felül valósághű adatmennyiség kell.

**Alternatívák.** 1) Minden adat a migrációban (`HasData`). 2) Minden adat egy külső szkriptben. 3) A nélkülözhetetlen
alapadatok a migrációban, a demóadatok külön szkriptben.

**Döntés.** **3.** A kezdeti adatok (`Adat/KezdetiAdatok.cs`) rögzített azonosítókkal a migráció részei, így minden
telepítésben azonosak. A demóadatok a `db/demoadatok.sql` szkriptben vannak, amely csak kézzel, fejlesztői vagy
demó adatbázisba tölthető.

**Következmények.** Az éles adatbázisba nem kerülhet véletlenül demóadat. A kezdeti adatok azonosítói nem
módosíthatók, mert a demószkript és a későbbi migrációk is hivatkoznak rájuk.

---

## D-023 – Tesztadat-feltöltő: determinisztikus SQL-szkript

- **Állapot:** elfogadott (4. alkalom) · **Terület:** adatbázis, tesztelés

**Alternatívák.** 1) A szerver parancssori kapcsolója. 2) Külön konzolos projekt. 3) SQL-szkript.
Adatforrásként: saját, determinisztikus generátor vagy hamisadat-könyvtár (Bogus).

**Szempontok.** Egyszerű futtatás, átláthatóság, megismételhetőség, új függőség elkerülése.

**Döntés.** **SQL-szkript saját, determinisztikus generálással.** Nem használ véletlenszámot: minden érték az eszköz
sorszámából számolódik, így minden futtatás ugyanazt az adatot adja. Üres, migrált adatbázist vár, és egyetlen
tranzakcióban fut.

**Következmények.** A jelszóhash-t az SQL nem tudja előállítani, ezért a demó felhasználók hash-e egyszer, a szerverrel
azonos .NET jelszókezelővel készült, és rögzítve szerepel a szkriptben. Ha az adatmodell változik, a szkriptet kézzel
kell igazítani – ezt a CI nem ellenőrzi, a `db/ellenorzes.sql` futtatása viszont kimutatja.

---

## D-024 – Technikai felsorolások tárolása: nagybetűs szöveg + CHECK

- **Állapot:** elfogadott (4. alkalom) · **Terület:** adatmodell

**Alternatívák.** 1) Egész számként (az enum sorszáma). 2) Szövegként a C# névvel (`MasKorzet`). 3) Nagybetűs,
aláhúzással tagolt szövegként (`MAS_KORZET`), CHECK megszorítással. 4) Külön kódtábla.

**Döntés.** **3.** A minősítés, a beviteli mód, az időszak típusa és állapota és a többi technikai felsorolás
nagybetűs szövegként tárolódik (az adatmodell v1 írásmódjával egyezően), a megengedett értékeket CHECK megszorítás
védi. Az átalakítást egy közös EF Core értékkonverter végzi (`Konfiguraciok/Felsorolas.cs`), a CHECK feltétel is
ugyanebből készül. A bővíthető listák (kódtípus, eszköztípus, eszközállapot) továbbra is valódi táblák.

**Következmények.** Az adatbázis közvetlen lekérdezéskor is olvasható, a riportok SQL-ből is készíthetők. Új
felsorolásérték felvétele migrációt igényel (a CHECK miatt), ami szándékos: így nem kerülhet be ismeretlen érték.

---

## D-025 – Az ismételt beolvasás nem számít bele a darabszámba

- **Állapot:** elfogadott (4. alkalom) · **Terület:** leltárlogika

**Kontextus.** Az F-12 feltételezés szerint egyedi eszköz ismételt beolvasása nem növeli a darabszámot, az adatmodell v1
összehasonlító lekérdezése azonban minden nem sztornózott sort összeadott.

**Döntés.** A beolvasott darabszám a nem sztornózott és nem `ISMETELT` minősítésű leolvasások mennyiségének összege.
A `TOBBLET` sor beleszámít (valóban több darab került elő), a `MAS_KORZET` is (az eszköz megvan, csak máshol).

**Következmények.** Az összehasonlító lekérdezés és a szerver leltárlogikája ugyanezt a szabályt követi; az index
ezért a `Minosites` oszlopot is tartalmazza.

---

## D-026 – Folyamatos integráció Windows futtatón

- **Állapot:** elfogadott (4. alkalom) · **Terület:** projektkezelés

**Döntés.** A GitHub Actions minden pushnál és pull requestnél lefordítja a teljes megoldást és lefuttatja a teszteket.
A futtató Windows, mert a WPF kliens csak ott fordul. A migrációk naprakészségét egy automatikus teszt ellenőrzi,
így ehhez nem kell külön eszközt telepíteni a CI-ban.

**Következmények.** Egy hibás vagy migráció nélküli modellváltozás a pull requestben azonnal látszik. Az SQL
Server-specifikus működést (megszorítások) a CI nem futtatja, azt a `db/ellenorzes.sql` kézi futtatása igazolja.

---

## D-027 – A beolvasás minősítésének elsőbbségi sorrendje

- **Állapot:** elfogadott (6. alkalom) · **Terület:** leltárlogika

**Kontextus.** Egy beolvasásra egyszerre több minősítés is igaz lehet (pl. egy selejtezett eszköz más körzetben,
másodszor kerül elő). A leolvasás azonban egyetlen minősítést kap, és ettől függ, beleszámít-e a darabszámba.

**Alternatívák.** 1) Több jelző a leolvasáson (minősítések halmaza). 2) Egy minősítés, rögzített elsőbbségi sorrenddel.

**Döntés.** **2.** A sorrend: `ISMETELT` → `NEM_AKTIV` → `MAS_KORZET` → `TOBBLET` → `OK` (az `ISMERETLEN_KOD`
eszköz híján külön ág). Az ismétlés áll elöl, hogy egy már megszámolt egyedi eszköz semmilyen más ok miatt se
számítson kétszer; a más körzet megelőzi a többletet, mert az eltérő hely a fontosabb információ.

**Következmények.** Az adatmodell változatlan (egy `Minosites` oszlop). A szabály egyetlen, mellékhatás nélküli
függvényben van (`BeolvasasSzolgaltatas.Minosit`), és egységteszt rögzíti. Részletek: `06_alkalom/01_Leltarozas_szerver.md`, 4. pont.

---

## D-028 – Felsorolások a JSON-ban névvel

- **Állapot:** elfogadott (6. alkalom) · **Terület:** kommunikáció

**Alternatívák.** 1) Sorszámként (a .NET alapértelmezése). 2) Névként, a szerveren globális beállítással.
3) Névként, a `Kozos` projekt felsorolásain `[JsonConverter]` jelöléssel.

**Döntés.** **3.** A `Minosites`, `BeviteliMod` és a többi közös felsorolás a JSON-ban névvel utazik (`"MasKorzet"`).
A jelölés a típuson van, így a kliens és a szerver külön beállítás nélkül ugyanúgy szerializál.

**Következmények.** A válaszok Swaggerben és naplóban olvashatók, és egy új érték felvétele nem tolja el a meglévők
jelentését. Ismeretlen név küldése 400-as hibát ad.

---

## D-029 – Üzleti hibák: kivétel + MVC kivételszűrő

- **Állapot:** elfogadott (6. alkalom) · **Terület:** szerver

**Kontextus.** A leltárlogika sokféle, a felhasználónak szóló hibát ad (lezárt időszak, nincs jogosultság a
körzethez, hiányzó indoklás). Ezeket a D-018 szerint Problem Details formában kell visszaadni.

**Alternatívák.** 1) A szolgáltatás eredményobjektumot ad vissza, a controller alakítja státuszkóddá. 2) A
szolgáltatás `UzletiHiba` kivételt dob, egy központi kezelő alakítja át: a) köztes rétegként (`IExceptionHandler`),
b) MVC kivételszűrőként.

**Döntés.** **2b.** A szolgáltatás `UzletiHiba`-t dob (400/403/404/409 és magyar üzenet), az `UzletiHibaSzuro`
Problem Details választ készít `traceId`-vel. Az egyidejű módosítás (`DbUpdateConcurrencyException`) 409-et ad.
A köztes rétegű változatot (2a) elvetettük, mert a .NET 8 minden ott kezelt kivételt szerverhibaként naplóz.

**Következmények.** A controllerek vékonyak maradnak (D-021). A váratlan kivételek továbbra is a köztes rétegig jutnak,
500-as választ adnak belső részletek nélkül.

---

## D-030 – A pillanatkép tartalma a leltáridőszak nyitásakor

- **Állapot:** elfogadott (6. alkalom) · **Terület:** leltárlogika

**Döntés.** Nyitáskor minden **nem megszűnt** állapotú eszköz bekerül az elvárt tételek közé, a nyitás pillanatában
érvényes körzetével és elvárt mennyiségével (`FelvitelOka = PILLANATKEP`). A megszűnt (selejtezett, elveszett,
ellopott, átadott) eszköz nem elvárt; ha mégis előkerül, `NEM_AKTIV` minősítéssel rögzül.

**Következmények.** A hiányzó eszközök listájában nem jelenik meg a leltár előtt selejtezett tétel (D-001). A nyitás
után felvett eszköz a jelenlegi törzsadat alapján minősül; az elvárt tételek utólagos bővítése (`UTOLAGOS`) a 7. alkalom
feladata.

---

## D-031 – Kétlépéses, állapot nélküli import

- **Állapot:** elfogadott (6. alkalom, az 5. alkalom pótlása) · **Terület:** import

**Kontextus.** Az importot jóváhagyás előtt próbafuttatással kell ellenőrizni (03_alkalom/04_Excel_lekepezes.md, 2. pont).

**Alternatívák.** 1) A szerver eltárolja a feltöltött fájlt és az elemzést, a jóváhagyás erre hivatkozik.
2) Állapot nélkül: a próbafuttatás csak eredményt ad, a jóváhagyáskor a kliens újra elküldi a fájlt, a szerver
újra elemez, majd ír.

**Döntés.** **2.** Nincs szerveroldali ideiglenes tárolás, lejárat és takarítás; a végrehajtás mindig a friss
adatbázis-állapoton ellenőriz, így két felhasználó egyidejű munkája sem okoz elavult döntést.

**Következmények.** A fájl kétszer utazik a hálózaton (néhány száz kB, elhanyagolható). Ha a két lépés között
megváltozik az adatbázis, a végrehajtás eredménye eltérhet a próbafuttatástól – ezt a válasz tartalmazza.

---

## D-032 – Ismeretlen leltárkörzet: a sor elutasítása

- **Állapot:** elfogadott (6. alkalom) · **Terület:** import

**Alternatívák.** 1) A sor elutasítása. 2) A körzet automatikus létrehozása. 3) A felhasználó dönt a próbafuttatás után.

**Döntés.** **1.** Az ismeretlen vagy inaktív körzetű sor hibás; a körzetet előbb a törzsadatok között kell felvenni.
A körzet kóddal és névvel is megadható.

**Következmények.** Elgépelt körzetnévből nem keletkezik felesleges körzet. Az első betöltés előtt a körzeteket fel
kell venni (a demóadatokban megvannak).

---

## D-033 – Ismételt import: mezőnkénti különbség, az üres cella nem töröl

- **Állapot:** elfogadott (6. alkalom) · **Terület:** import, történetiség

**Alternatívák.** 1) A már létező SAP számú sor kihagyása. 2) Frissítés mezőnkénti különbséggel, jóváhagyás után.

**Döntés.** **2.** A párosítás az SAP szám alapján történik (F-02). A próbafuttatás mezőnként mutatja a változást, a
végrehajtás alkalmazza. Az Excel üres cellája nem töröl meglévő adatot. Kódcserénél a régi kód inaktív lesz, nem
törlődik; felelősváltásnál a régi hozzárendelés lezárul (D-011). A frissítés kikapcsolható, ekkor csak új eszköz kerül be.

**Következmények.** A forrásrendszer változásai követhetők anélkül, hogy adat veszne el; adat törléséhez a felületen
kell módosítani. Az Excelből eltűnt eszközök csak listázódnak (F-03).

---

## D-034 – Ismeretlen eszköztípus és felelős az importban

- **Állapot:** elfogadott (6. alkalom) · **Terület:** import

**Döntés.** A leképezési terv szerint: az ismeretlen eszköztípust az import **nem hozza létre** (figyelmeztetés, a
típus üresen marad, a törzsadatok között vehető fel); az ismeretlen felelős személyt **létrehozza** (figyelmeztetéssel,
egy névhez egyszer).

**Indoklás.** A típus a szűrés és a riportok kategóriarendszere, ezért tudatos karbantartást igényel; a felelős
személy viszont a forrásrendszer adata, amelynek hiánya az importot nem akaszthatja meg.

---

## D-035 – Az import naplózása és atomicitása

- **Állapot:** elfogadott (6. alkalom) · **Terület:** import

**Döntés.** A végrehajtás minden változást egyetlen `SaveChanges` hívással ment, így az SQL Server egy tranzakcióban
írja őket; ütközésnél semmi sem kerül be. A futás az `ImportFutas` táblába, a **hibák** az `ImportHiba` táblába
kerülnek (sor, Excel-oszlop, üzenet, érték). A figyelmeztetéseket csak az eredmény tartalmazza.

**Következmények.** Nincs szükség sémaváltozásra. Ha a figyelmeztetéseket is meg kell őrizni, az `ImportHiba` táblába
súlyosság oszlop kerülhet (migráció).

---

## D-036 – A darabszám mindig a leolvasásokból számolódik

- **Állapot:** elfogadott (7. alkalom) · **Terület:** leltárlogika

**Kontextus.** A 6. alkalom után két nyitott kérdés maradt: a sztornózott első leolvasás után az `ISMETELT` sor nem
lép a helyébe, és két egyidejű beolvasás egy egyedi eszközt kétszer is `OK`-nak minősíthet.

**Alternatívák.** 1) Tárolt darabszám a tételen, sztornónál és beolvasásnál frissítve, zárolással. 2) Számított
darabszám a nem sztornózott leolvasásokból; egyedi eszköznél a mennyiségek maximuma, mennyiségesnél a nem ismételt
leolvasások összege.

**Döntés.** **2.** Nincs tárolt, elcsúszható összeg; a sztornó azonnal érvényesül, és az egyedi eszköz darabszáma
nem nőhet egy fölé párhuzamos beolvasástól.

**Következmények.** Nincs sémaváltozás és nincs zárolás. A számítás egy mellékhatás nélküli függvény
(`OsszesitesSzolgaltatas.Szamol`), egységteszt rögzíti. Nagy adatmennyiségnél SQL-oldali csoportosításra válthat.
A számítást a D-041 pontosítja.

---

## D-037 – A tétel állapota és a más körzet jelzése

- **Állapot:** elfogadott (7. alkalom) · **Terület:** leltárlogika

**Döntés.** A tétel állapota: `NemElvart` → `Hianyzik` → `MasKorzetben` (ha a saját körzetben semmi nem került elő)
→ `Reszleges` / `Rendben` / `Tobblet`. A más körzetben talált eszköz mindkét körzet összesítőjében megjelenik:
az elvárt körzetben `MasKorzetben`, a megtaláló körzetben „más körzetből ide került” darabként; a tétel felsorolja
a talált körzeteket. Egy tétel annak is látható, akinek a talált körzete látható.

**Indoklás.** A D-027-tel összhangban az eltérő hely fontosabb, mint a darabszám; a leltározónak látnia kell a
nála előkerült idegen eszközt is, különben nem tudná jelezni.

**Következmények.** A 9. alkalom összehasonlító nézetei (megtalált, hiányzó, többlet, más körzet) a tétellista
állapotszűrőjére épülnek. Részletek: `07_alkalom/01_Mennyisegek_es_elteresek_szerver.md`.

---

## D-038 – A demóadatok követik a szerver szabályait, a nyitott leltárban minden eltéréssel

- **Állapot:** javasolt (Kiss Barnabás, 7. alkalom) · **Terület:** adatbázis, tesztelés

**Kontextus.** A nyitott 2026-os demóleltárban nem volt mennyiségi eltérés, így a 7. alkalom témája nem volt bemutatható.
A minősítés visszajátszása azt is megmutatta, hogy a 2025-ös demóadatok 7 sora nem azt a minősítést viseli, amelyet a
szerver adna.

**Alternatívák.** 1) Külön, 7. alkalmi kiegészítő szkript. 2) A meglévő `db/demoadatok.sql` bővítése és javítása.

**Döntés.** **2.** Egy szkript marad (D-023), a nyitott leltárban minden tételállapotra és minősítésre van példa, a
`db/ellenorzes.sql` pedig visszajátssza a tárolt minősítéseket.

**Következmények.** A demóadatok továbbra is csak üres adatbázisba tölthetők, ezért a meglévő próbaadatbázist újra kell
tölteni. Ha a minősítés szabályai változnak, az ellenőrző szkript jelzi, hogy a demóadatokat is igazítani kell.
Részletek: `07_alkalom/02_Adat_es_minoseg.md`.

---

## D-039 – SQL Serveres tesztek környezeti változóval

- **Állapot:** javasolt (Kiss Barnabás, 7. alkalom) · **Terület:** tesztelés

**Kontextus.** A memóriabeli adatbázis nem ellenőrzi az SQL-re fordítást, a számított oszlopot és a megszorításokat, a
kézi szkriptfuttatás pedig könnyen elmarad.

**Alternatívák.** 1) Csak kézi szkript. 2) Automatikus tesztek, amelyek a `LELTAR_TESZT_SQLSERVER` környezeti változó
megadásakor futnak, egyébként kimaradnak. 3) SQL Server a CI-ban (szolgáltatás vagy konténer).

**Döntés.** **2.** Egy paranccsal megismételhető, saját ideiglenes adatbázison dolgozik, és nem kér új függőséget.

**Következmények.** A CI továbbra sem futtatja ezeket, fejlesztői gépen, jelentősebb módosítás után kell futtatni. A 3.
lehetőség később is bevezethető, a tesztek változtatása nélkül.

---

## D-040 – Szövegként írt mennyiség az importban

- **Állapot:** javasolt (Kiss Barnabás, 7. alkalom) · **Terület:** import

**Kontextus.** A valódi forrásfájlt még nem ismerjük, a mennyiség szövegként is érkezhet. A mennyiségek összevetése miatt
egy tévesen 1-re állított készlet hamis többletet okozna.

**Döntés.** Elfogadott alakok: *30*, *1 200*, *30,0*, *30 db*, *12 szett*; a cellába írt egység is bekerül, de az *Egység*
oszlop erősebb. Az *1.000* és az *1,000* nem egyértelmű, ezért figyelmeztetés; a törtszám szintén. Rossz érték esetén új
eszköznél az alapérték (1) él, meglévőnél a régi darabszám marad (D-033).

**Következmények.** A valódi fájl ismeretében a lista bővíthető. Részletek: `07_alkalom/02_Adat_es_minoseg.md`, 4. pont.

---

## D-041 – Az ismételt leolvasás és a nem elvárt egyedi eszköz a darabszámban

- **Állapot:** javasolt (Kiss Barnabás, 7. alkalom) · **Terület:** leltárlogika

**Kontextus.** A D-036 egyedi eszköznél a mennyiségek maximumát veszi, és ebbe az `ISMETELT` sor beírt mennyisége is
beleszámított: az 5-ös mennyiséggel ismételt beolvasás 5 darabot és 4 többletet adott, miközben a képernyő azt írta, hogy a
darabszám nem nőtt. A nem elvárt tétel `elvart = 0` értékkel a mennyiséges ágra került, ezért az első leolvasás sztornója
után a beolvasott mennyiség 0 lett, pedig az eszköz előkerült.

**Alternatívák.** 1) A szerver már mentéskor 1-re írja az `ISMETELT` leolvasás mennyiségét. 2) A leolvasás a beírt értékkel
marad meg, és a számítás veszi legfeljebb 1 darabnak.

**Döntés.** **2.** A leolvasás azt őrzi meg, amit a leltározó beírt, és a szabály egy helyen van. Nem elvárt tételnél a
törzsadat darabszáma dönti el, hogy az eszköz egyedi vagy mennyiséges, ahogy a beolvasásnál is; a tételen megjelenő elvárt
mennyiség továbbra is 0.

**Következmények.** Nincs sémaváltozás, a demóadatok számai nem változnak. A többletként minősített leolvasás megtartja a
mennyiségét. Részletek: `07_alkalom/02_Adat_es_minoseg.md`, 5. pont.

---

## D-042 – A beolvasás helyisége az eszköz helytörténetébe kerül

- **Állapot:** javasolt (Kiss Barnabás, 8. alkalom) · **Terület:** leltárlogika, történetiség

**Kontextus.** A beolvasás eddig is eltárolta a kiválasztott helyiséget, de az eszköz aktuális helye (F-23) nem frissült belőle.

**Alternatívák.** 1) A hely csak kézi áthelyezéssel változik. 2) Minden megtalálásnak számító, helyiséggel rögzített beolvasás
frissíti a helyet. 3) Csak egyedi eszköznél frissít, mennyiségesnél nem.

**Döntés.** **2.** Az ismeretlen kód és a megszűnt eszköz beolvasása nem ír helyet. Mennyiséges eszköznél az aktuális hely az
utolsó beolvasás helyisége, a helyiségenkénti megoszlás a leolvasásokból látszik. Ha az eszköz már ott van, nem
keletkezik új sor. A sztornó visszaállítja az előző helyet, ha az eszköz még a sztornózott leolvasás helyén áll.

**Következmények.** A hely a leolvasással egy mentésben íródik. A `BeolvasasSzolgaltatas`-ba két hívás került. Részletek:
`08_alkalom/01_Hely_felelos_tipus_kiegeszitok.md`, 3.2. pont.

---

## D-043 – Törzsadat inaktiválása csak használaton kívül

- **Állapot:** javasolt (Kiss Barnabás, 8. alkalom) · **Terület:** törzsadatok

**Kontextus.** A helyiség, az eszköztípus és a felelős személy nem törölhető (D-001), de kivezethetőnek kell lennie.

**Alternatívák.** 1) Bármikor inaktiválható, az eszközök az inaktív elemnél maradnak. 2) Csak akkor inaktiválható, ha már semmi nem
használja. 3) Inaktiváláskor a rendszer automatikusan leválasztja az eszközöket.

**Döntés.** **2.** A hibaüzenet megmondja, hány eszköz érintett; a leltárfelelős előbb áthelyezi vagy átsorolja őket. A típus
neve ékezettől és írásmódtól függetlenül egyedi, mert az import név alapján keres (D-034).

**Következmények.** Nem marad eszköz inaktív helyiségben, típusban vagy felelősnél, és adat sem vész el csendben.

---

## D-044 – Kiegészítők ellenőrzése: sor a fő eszköz leolvasásához

- **Állapot:** javasolt (Kiss Barnabás, 8. alkalom) · **Terület:** leltárlogika

**Kontextus.** Az F-20 szerint meg kell tudni állapítani, hogy a kiegészítőt közvetlenül ellenőrizték-e, vagy csak a fő eszköz
alapján feltételezték megtaláltnak.

**Alternatívák.** 1) Lekérdezéskor számolt állapot, tárolt sor nélkül. 2) A fő eszköz minden megtalálásnak számító leolvasásához
kiegészítőnként egy tárolt sor.

**Döntés.** **2.** A saját kódú kiegészítő attól lesz közvetlen, hogy a kódját beolvassák (előbb vagy később); a sztornója
visszaállítja. A kód nélküli tartozékot a leltározó a saját leolvasásánál kézzel erősítheti meg. Egy eszköz egyszerre
egy fő eszköz kiegészítője lehet; a kapcsolat nem törlődik, csak lezárul (F-21).

**Következmények.** A kód nélküli tartozék kézi megerősítése is rögzíthető. A lezárt leltárban az ellenőrzés nem módosítható.

---

## D-045 – Megszűnt állapotba lépéskor a hely és a felelős lezárul

- **Állapot:** javasolt (Kiss Barnabás, 10. alkalom) · **Terület:** állapotok, történetiség

**Kontextus.** Selejtezett, elveszett, ellopott vagy átadott eszköznél kérdés, mi legyen az aktuális helyével és felelősével.

**Alternatívák.** 1) Megmarad. 2) Lezárul, a történet megőrzésével.

**Döntés.** **2.** A demóadatok is így épülnek fel. A megszűnt eszköz indoklással visszaállítható; a hely és a felelős ilyenkor
nem áll vissza magától. Megszűnt eszköznek nem adható hely és felelős.

**Következmények.** Az ellenőrző szkript külön pontban vizsgálja. A nyitott leltár pillanatképe nem változik (D-003).

---

## D-046 – Automatikus audit napló az adatrétegben

- **Állapot:** javasolt (Kiss Barnabás, 10. alkalom) · **Terület:** történetiség, adatréteg

**Kontextus.** Az S01 minden adatmódosítás naplózását várja. Ha minden szolgáltatás maga naplóz, egy új funkció könnyen kimarad.

**Alternatívák.** 1) Minden szolgáltatás maga ír naplósort. 2) Az adatréteg mentéskor, a változáskövetőből állítja elő a sorokat.
3) Adatbázis-triggerek.

**Döntés.** **2.** A törzs- és alapadatokra, valamint a kézi áthelyezésre és a felelősváltásra. A leolvasás, az
állapotváltozás és az importnapló maga is eseménynapló, ezekről nem készül külön sor. A jelszó-hash és az utolsó
belépés nem kerül a naplóba.

**Következmények.** A módosítás naplósora az adattal egy mentésben íródik; új elemnél második mentés kell, amelyet SQL Serveren
tranzakció fog össze. A felhasználót a `Program.cs` egy köztes rétege adja át. A demóadat-szkript nem naplóz.

---

## D-047 – Korábbi időpont visszakeresése a történeti táblákból

- **Állapot:** javasolt (Kiss Barnabás, 10. alkalom) · **Terület:** történetiség

**Kontextus.** A kiírás szerint egy korábbi állapot lehetőleg legyen rekonstruálható.

**Alternatívák.** 1) Rendszerverziózott (temporal) táblák. 2) A meglévő történeti táblák lekérdezése (D-011).

**Döntés.** **2.** Az eszköz állapota, helye és felelőse bármely időpontra visszakereshető. A többi mező korábbi értéke az
audit naplóból olvasható ki.

**Következmények.** Nincs sémaváltozás. Az audit napló bevezetése előtti mezőmódosítások nem kereshetők vissza.

---

## D-048 – Időszakok összevetése eszközönként, számítva

- **Állapot:** elfogadott (9. alkalom) · **Terület:** leltárlogika

**Kontextus.** A korábbi időszakokat meg kell őrizni és össze kell tudni vetni az aktuálissal.

**Alternatívák.** 1) Lezáráskor eltárolt eredménytábla. 2) Mindkét időszak tétellistájának számítása (D-036) és
eszközönkénti párosítása lekérdezéskor.

**Döntés.** **2.** A leolvasások és a pillanatkép a lezárás után nem változnak, így a számított eredmény is
ugyanaz marad; nincs sémaváltozás. A változás hét kategóriája: `UjTetel`, `KikerultTetel`, `TartosHiany`,
`Megkerult`, `UjHiany`, `AllapotValtozott`, `Valtozatlan`.

**Következmények.** Ha nagy adatmennyiségnél lassú, az 1. változat később bevezethető ugyanazzal a válaszformátummal.
Részletek: `09_alkalom/01_Osszehasonlitas_szerver.md`.

---

## D-049 – A leltár alatt megszűnt eszköz elvárt marad, de jelölve

- **Állapot:** elfogadott (9. alkalom) · **Terület:** leltárlogika

**Kontextus.** A 10. alkalom nyitott pontja: a nyitott leltárban a megszűnt eszköz a pillanatkép miatt továbbra is
elvárt tétel.

**Döntés.** A pillanatkép nem változik (D-030), a tétel viszont `Megszunt` jelzést kap az összesítésben és az
exportban. A tétel állapota ettől nem változik.

**Indoklás.** A leltár eredménye így visszakövethető marad, a felhasználó mégis látja, miért hiányzik az eszköz.

---

## D-050 – Leltárjegyzőkönyv a szerveren, PDF-ben (QuestPDF)

- **Állapot:** javasolt (12. alkalom) · **Terület:** kiegészítő funkció, export

**Kontextus.** A kiegészítő funkció B része hivatalos jegyzőkönyvet kér egy lezárt leltárról.

**Alternatívák.** 1) Excel munkafüzet a meglévő ClosedXML-lel. 2) PDF a QuestPDF-fel, ahogy a javaslat tervezte.

**Döntés.** **2.** A jegyzőkönyvet aláírják és archiválják, erre a nem szerkeszthető PDF való. Csak lezárt időszakról
készül, egyedi azonosítót kap, és a generálást az audit napló rögzíti. Az adatok az összesítés számításából jönnek
(D-036), így nem térnek el a képernyőtől.

**Következmények.** Új függőség (QuestPDF, Community licenc). Ha a licencfeltételek változnak, a PdfSharp/MigraDoc
a tartalék. Részletek: `12_alkalom/01_Jegyzokonyv_hibakezeles_szerver.md`.

---

## D-051 – Eszköz felvitele és módosítása: a kód inaktiválódik, nem törlődik

- **Állapot:** javasolt (11. alkalom) · **Terület:** adatkezelés

**Kontextus.** Az admin eszközt vesz fel és módosít. Egy kódra régi leolvasások hivatkozhatnak.

**Döntés.** A kódlistát a kliens egészben küldi; a kimaradt kód `Aktiv = false` lesz, az újra felvett kód
újraaktiválódik. Új eszközhöz legalább egy kód kötelező, és egy aktív kód csak egy eszközé lehet (409). Az állapot, a
hely és a felelős nem itt változik, hanem a történetet vezető végpontokon (D-011, D-045).

**Következmények.** Fizikai törlés nincs (D-001), a változásokat az audit napló rögzíti (D-046). Részletek:
`11_alkalom/01_Eszkozkezeles_szures_szerver.md`.

---

## D-052 – Optimista zárolás az eszközmódosításnál

- **Állapot:** javasolt (13. alkalom) · **Terület:** adatkezelés, megbízhatóság

**Kontextus.** Két leltárfelelős egyszerre szerkesztheti ugyanazt az eszközt; az utolsó mentés észrevétlenül felülírná
a másikat.

**Alternatívák.** 1) Pesszimista zár (szerkesztés közben foglalt rekord). 2) Optimista zárolás a meglévő
`RowVersion` oszloppal.

**Döntés.** **2.** Az eszköz részletei `Verzio` mezőt adnak (a `RowVersion` base64-ben), a `PUT /api/eszkozok/{id}`
visszaküldi. Ha közben más mentett, a válasz 409 és „frissítsd a nézetet” üzenet. A mező elhagyható, így a régi
kliens is működik.

**Következmények.** Nincs zárolt rekord és lejárati idő; ütközéskor a felhasználó újratölt. Valódi SQL Serveren
teszt ellenőrzi (`SqlServerEszkozTesztek`).

---

## D-053 – A valódi SAP-eszközlista importja

- **Állapot:** javasolt (Kiss Barnabás, 13. alkalom) · **Terület:** import

**Kontextus.** Az oktatótól kapott két lista (`db/minta/261 lista…`, `262 lista…`) SAP-eszközlista export: a fejlécek
eltérnek a mintafájlokétól, minden eszköz után részösszeg-sor, a végén végösszeg áll, egy eszközszámhoz több alszám
tartozhat, a „Gyártási szám” oszlopban sokszor helyiségkódnak látszó érték, az „Eredeti eszköz” pedig több tételnél
ugyanaz. A régi import egyetlen sort sem tudott betölteni.

**Döntés (a csoport választása szerint).**
- Fejlécek: *Eszköz* = SAP szám, *Alszám*, *Leltárszám* = leltári szám 1, *Eredeti eszköz* = leltári szám 2,
  *Besz.ért.* = érték, *Telephely* = leltárkörzet. Kézi oszlop-hozzárendelés nem kell.
- A részösszeg- és végösszegsor (nincs megnevezése, körzete, alszáma és más kódja) kimarad, a számát az eredmény mutatja.
- A Telephely a leltárkörzet kódja; a körzetet előbb fel kell venni (D-032, D-056).
- A 0-tól eltérő alszám külön eszköz `3027093-0001` alakú SAP számmal, és a 0-s alszámú főeszköz kiegészítője lesz.
- A gyártási szám gyártási szám marad. A gyártási szám és a leltári szám 2 ütközése (fájlon belül és az adatbázissal)
  figyelmeztetés: a kód kimarad, a sor bekerül. A SAP számmal azonos leltárszám nem kerül be kétszer. A csak írásjelből
  álló érték („-”, „?”) nem kód.

**Következmények.** A 261-es lista 1089 tétele hiba nélkül bekerül, a 262-esből 2531 tételből 5 marad ki: a két listában
ugyanaz a leltárszám más SAP-eszközön szerepel, ez valódi adathiba. A listák a repóba kerültek (az oktató adta), a
tesztek ezekre is futnak. Részletek: `13_alkalom/02_Valodi_listak_es_teszteles.md`.

---

## D-054 – Eszközriport Excelben, a lista szűrőivel

- **Állapot:** javasolt (Kiss Barnabás, 11. alkalom) · **Terület:** export

**Kontextus.** A kiírás helyiségenkénti, felelősönkénti, típus és állapot szerinti riportot kér, „üzemszerűen
használható”, nem nyers adatbázis-dump formában. A leltár eltéréseit a tétellista exportja már adja (9. alkalom).

**Alternatívák.** 1) Riportonként külön végpont. 2) Egy végpont csoportosítási paraméterrel, az eszközlista szűrőivel.

**Döntés.** **2.** `GET /api/eszkozok/riport.xlsx?csoport=Helyiseg|Felelos|Tipus|Allapot|Korzet` és az eszközlista összes
szűrője. Két munkalap: csoportonkénti összesítő (tétel, darab, érték, összesen sor) és csoportosított eszközlista
(rögzített fejléc, autoszűrő, fekvő nyomtatás).

**Következmények.** A szűrés és a láthatóság egy helyen van (`EszkozSzolgaltatas`), a riport ugyanazt mutatja, mint a
lista. Legfeljebb 50 000 eszköz egy riportban.

---

## D-055 – Címkeív a szerveren: QuestPDF + ZXing.Net, belső kód pótlással

- **Állapot:** javasolt (Kiss Barnabás, 12. alkalom) · **Terület:** kiegészítő funkció

**Kontextus.** A kiegészítő funkció B része (`03_alkalom/01_Kiegeszito_funkcio_javaslat.md`): hiányzó vagy sérült
címke pótlása, helyiségcímke, etikettívre igazítható elrendezés, naplózás.

**Döntés.** `POST /api/cimkek/eszkozok` (kijelölt eszközök vagy egy helyiség élő eszközei) és `POST /api/cimkek/helyisegek`.
A PDF-et a jegyzőkönyvvel azonos QuestPDF, a kódot a D-009-ben választott ZXing.Net rajzolja (Code 128 vagy QR).
A nyomtatott kód sorrendje: leltári szám 1, SAP szám, belső vonalkód, leltári szám 2, gyártási szám. Ha egyik sem
nyomtatható, új belső vonalkód (`BV-…`) készül, a helyiség hiányzó vonalkódja `H-…` lesz. Minden nyomtatott címke
az eszköz vagy a helyiség audit naplójába kerül.

**Következmények.** Új függőség: ZXing.Net. A „hiányzó címke” jelölés nincs az adatmodellben, ezért a címkék
eszközönként vagy helyiségenként választhatók.

---

## D-056 – Leltárkörzetek kezelése

- **Állapot:** javasolt (Kiss Barnabás, 13. alkalom) · **Terület:** törzsadatok

**Kontextus.** A valódi lista telephelyéhez körzetet kell felvenni, de körzetet eddig csak SQL-lel lehetett.

**Döntés.** `POST`, `PUT /api/leltarkorzetek`, `GET /api/leltarkorzetek/kezeles` (admin, leltárfelelős). A kód és a név
írásmódtól függetlenül egyedi, mert az import mindkettő alapján keres. Inaktiválni csak akkor lehet, ha nincs élő
eszköz a körzetben (D-043).

**Következmények.** A körzetkezelő képernyő a kliens feladata (Bárkányi Máté).
