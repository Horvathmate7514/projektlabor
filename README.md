# ProjektLab – Leltározó és leltárkezelő alkalmazás.

Ez a repository a Projekt labor tárgy féléves munkájának anyagait és az alkalmazás forráskódját tartalmazza.
Az alkalmankénti anyagok a `0X_alkalom/` mappákban, a forráskód az `src/` és a `tests/` mappában található
(fordítás és futtatás: [Forráskód](#forráskód)).

## Mit vár az 1. alkalom?

A kiírás szerint az 1. alkalmon **még nincs program és nincs dokumentáció** – a cél, hogy a csoport:

1. megértse a feladatot és a féléves elvárásokat,
2. megalakuljon (3 fő),
3. kiossza az elsődleges szerepeket és a munkamegosztást,
4. tisztában legyen a Git-, dokumentációs, prezentációs és AI-használati szabályokkal,
5. az alkalom végén meg tudja mondani, **mit csinál a 2. alkalomig** (ott már 5 perces prezentáció és ~5 oldal dokumentáció kell!).

## A mappa tartalma

| Fájl | Mire való |
|---|---|
| [01_alkalom/01_Feladat_ertelmezese.md](01_alkalom/01_Feladat_ertelmezese.md) | A féléves kiírás értelmezése: mi a cél, mi számít az értékelésnél, hol lehet elbukni |
| [01_alkalom/02_Kovetelmeny_checklist.md](01_alkalom/02_Kovetelmeny_checklist.md) | A 19 pontos szakmai követelmény kipipálható listája, alapfogalmak, eldöntendő kérdések |
| [01_alkalom/03_Csoport_es_szerepek.md](01_alkalom/03_Csoport_es_szerepek.md) | Csoporttagok, szerepek, felelősségi mátrix, csapatmegállapodás |
| [01_alkalom/04_Felevi_utemterv.md](01_alkalom/04_Felevi_utemterv.md) | 14 alkalmas mérföldkőterv felelősökkel, oldalszám-célokkal |
| [01_alkalom/05_Teendok_a_2_alkalomig.md](01_alkalom/05_Teendok_a_2_alkalomig.md) | Konkrét, felelőshöz rendelt feladatlista a következő alkalomig |
| [01_alkalom/06_Kerdesek_az_oktatohoz.md](01_alkalom/06_Kerdesek_az_oktatohoz.md) | Nyitott kérdések, amiket érdemes már az 1. alkalmon feltenni |
| [repo_sablon/](repo_sablon/) | A GitHub repository kezdő szerkezete (README, .gitignore, döntési napló, AI-napló, közreműködési szabályok) |

### 2. alkalom – A probléma megismerése és ötletelés

| Fájl | Mire való |
|---|---|
| [02_alkalom/01_Hasonlo_rendszerek.md](02_alkalom/01_Hasonlo_rendszerek.md) | 5 hasonló rendszer vizsgálata, összehasonlítás, tanulságok |
| [02_alkalom/02_Funkciolista.md](02_alkalom/02_Funkciolista.md) | Priorizált funkciólista (MoSCoW), kiegészítő funkció jelöltek |
| [02_alkalom/03_Felhasznalok_es_hasznalati_esetek.md](02_alkalom/03_Felhasznalok_es_hasznalati_esetek.md) | Szerepkörök, use case-ek, részletes forgatókönyvek, beolvasási logika |
| [02_alkalom/04_Feltetelezesek.md](02_alkalom/04_Feltetelezesek.md) | 32 rögzített mérnöki feltételezés indoklással |
| [02_alkalom/05_Technologiai_osszevetes.md](02_alkalom/05_Technologiai_osszevetes.md) | WPF + ASP.NET Core választás indoklása, alternatívák, nyitott részdöntések |
| [02_alkalom/06_Architektura_vazlat.md](02_alkalom/06_Architektura_vazlat.md) | Kliens–szerver architektúra első vázlata, API-vázlat |
| [02_alkalom/07_Adatmodell_vazlat.md](02_alkalom/07_Adatmodell_vazlat.md) | ER-vázlat és kulcs tervezési szabályok |
| [02_alkalom/08_Munkamegosztas.md](02_alkalom/08_Munkamegosztas.md) | Pontosított munkamegosztás, modulgazdák |
| [02_alkalom/09_Teendok_a_3_alkalomig.md](02_alkalom/09_Teendok_a_3_alkalomig.md) | Feladatlista a 3. alkalomig |
| [02_alkalom/Dokumentacio/](02_alkalom/Dokumentacio/) | A dokumentáció első ~5 oldala (Bevezetés fejezet) |
| [02_alkalom/Prezentacio/](02_alkalom/Prezentacio/) | 5 perces prezentáció előadói jegyzetekkel |

### 3. alkalom – Tervezési alapok

| Fájl | Mire való |
|---|---|
| [03_alkalom/01_Kiegeszito_funkcio_javaslat.md](03_alkalom/01_Kiegeszito_funkcio_javaslat.md) | Kiegészítő funkció javaslat: webkamerás vonalkód-beolvasás + címke- és leltárjegyzőkönyv-generálás |
| [03_alkalom/02_Technologiai_dontesek.md](03_alkalom/02_Technologiai_dontesek.md) | A közös technológiai részdöntések összefoglalója |
| [03_alkalom/03_Adatmodell_v1.md](03_alkalom/03_Adatmodell_v1.md) | Adatmodell v1: ER-diagram, táblák, kulcsok, indexek, megszorítások, EF Core |
| [03_alkalom/04_Excel_lekepezes.md](03_alkalom/04_Excel_lekepezes.md) | Az Excel forrásadatok leképezése az adatmodellre, importfolyamat, tesztesetek |
| [03_alkalom/05_Fejlesztesi_utemterv.md](03_alkalom/05_Fejlesztesi_utemterv.md) | Fejlesztési ütemterv, GitHub mérföldkövek, a 4. alkalom feladatai |
| [03_alkalom/Dokumentacio/](03_alkalom/Dokumentacio/) | Dokumentáció v0.2: Bevezetés + Rendszerterv (technológiák, adatmodell) |
| [docs/dontesi_naplo.md](docs/dontesi_naplo.md) | Döntési napló: feltételezések, alternatívák, döntések, következmények |

### 4. alkalom – Prototípus / proof of concept

| Fájl | Mire való |
|---|---|
| [LeltarKezelo.sln](LeltarKezelo.sln) | A teljes megoldás (kliens, szerver, közös projekt, tesztek) |
| [04_alkalom/01_Szerver_PoC.md](04_alkalom/01_Szerver_PoC.md) | Szerver PoC: rétegek, végpontok, hitelesítés, konfiguráció, kliens–szerver kommunikáció |
| [04_alkalom/Dokumentacio/](04_alkalom/Dokumentacio/) | Dokumentáció: architektúra, kommunikáció, szerver PoC fejezetek; v0.4 összefésült dokumentáció |
| [04_alkalom/02_Adatbazis_es_tesztadatok.md](04_alkalom/02_Adatbazis_es_tesztadatok.md) | Adatbázis: első migráció, teljes séma, kezdeti adatok, demóadatok, ellenőrzések, CI |
| [04_alkalom/03_Teendok_az_5_alkalomig.md](04_alkalom/03_Teendok_az_5_alkalomig.md) | A 4. alkalom állapota és a feladatok az 5. alkalomig |
| [04_alkalom/Prezentacio/](04_alkalom/Prezentacio/) | 10 perces prezentáció előadói jegyzetekkel |
| [db/](db/) | Demóadat-szkript és az adatbázis-megszorítások ellenőrző szkriptje |
| [docs/AI_hasznalati_naplo.md](docs/AI_hasznalati_naplo.md) | A mesterséges intelligencia használatának naplója (kötelező) |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Közreműködési szabályok: ágak, commitok, pull requestek |

### 6. alkalom – A leltározás alapfunkciói

| Fájl | Mire való |
|---|---|
| [06_alkalom/01_Leltarozas_szerver.md](06_alkalom/01_Leltarozas_szerver.md) | Szerveroldal: leltáridőszak és leolvasás állapotai, a minősítés szabályai, hibás esetek, végpontok, jogosultság, tesztek |
| [06_alkalom/02_Torzsadatok_szures_jogosultsag.md](06_alkalom/02_Torzsadatok_szures_jogosultsag.md) | Törzsadat-végpontok, eszközlista-szűrés (típus, állapot, hely, felelős), láthatóság szerepkör szerint |
| [06_alkalom/03_Excel_import.md](06_alkalom/03_Excel_import.md) | Excel-import (az 5. alkalom pótlása): fejlécfelismerés, ellenőrzési szabályok, ismételt import, próbafuttatás, végpontok és importnapló, tesztek |
| [06_alkalom/04_Kliens.md](06_alkalom/04_Kliens.md) | WPF kliens: bejelentkezés, leltározó képernyő, eszközlista szűrőkkel, import képernyő, saját stílusok (D-016), képernyőképek |
| [db/minta/](db/minta/) | Excel-mintafájlok az importhoz: egy helyes és egy szándékosan hibás (a 7. alkalomtól egy mennyiségi is), valamint az oktatótól kapott két valódi SAP-eszközlista (`261 lista…`, `262 lista…`) |
| [06_alkalom/Dokumentacio/](06_alkalom/Dokumentacio/) | Dokumentáció v0.5 (56 oldal): új 2.6 (a leltározás folyamata), 3.1 (GUI), 3.5 (Excel-import), 3.6 (a leltározás szerveroldala), 3.7 (a kliens megvalósítása) |
| [06_alkalom/Prezentacio/](06_alkalom/Prezentacio/) | 10 perces prezentáció (15 dia) előadói jegyzetekkel, képernyőképekkel |
### 7. alkalom – Mennyiségek, eltérő körzet

| Fájl | Mire való |
|---|---|
| [07_alkalom/01_Mennyisegek_es_elteresek_szerver.md](07_alkalom/01_Mennyisegek_es_elteresek_szerver.md) | Szerveroldal: darabszám-számítás, tételállapotok (hiány, többlet, más körzet), körzetösszesítő, utólagos bővítés, tesztek |
| [07_alkalom/02_Adat_es_minoseg.md](07_alkalom/02_Adat_es_minoseg.md) | Adat és minőség: demóadatok az eltérésekkel, független SQL-ellenőrzés, mennyiség az importban, tesztek, kódátnézés, teljesítménymérés |
| [07_alkalom/Prezentacio/](07_alkalom/Prezentacio/) | 10 perces prezentáció (16 dia) előadói jegyzetekkel, képernyőképekkel |
| [07_alkalom/Dokumentacio/](07_alkalom/Dokumentacio/) | Dokumentáció v0.6: új *4. Tesztelés és validáció* fejezet, 3.4.6, a 3.5 frissítése (Horváth Máté 7. alkalmi fejezete még nincs benne) |
| [db/minta/forrasadatok_mennyisegek.xlsx](db/minta/forrasadatok_mennyisegek.xlsx) | Mintafájl a szöveges mennyiségekhez és az ismételt importhoz |
| [08_alkalom/01_Hely_felelos_tipus_kiegeszitok.md](08_alkalom/01_Hely_felelos_tipus_kiegeszitok.md) | 8. alkalom, szerveroldal: helyiségek, hely a beolvasásból, felelős, eszköztípusok, kiegészítők ellenőrzése |
| [10_alkalom/01_Allapotok_tortenetiseg_audit.md](10_alkalom/01_Allapotok_tortenetiseg_audit.md) | 10. alkalom, szerveroldal: állapotváltás, az eszköz története, korábbi időpont visszakeresése, audit napló |
| [10_alkalom/Prezentacio/](10_alkalom/Prezentacio/) | 10 perces prezentáció (16 dia) a 8–10. alkalomról, előadói jegyzetekkel, képernyőképekkel |
| [11_alkalom/01_Eszkozkezeles_szures_szerver.md](11_alkalom/01_Eszkozkezeles_szures_szerver.md) | 11. alkalom, szerveroldal: eszköz felvitele és módosítása, összetett szűrés és rendezés |
| [11_alkalom/02_Riport_es_korzetek.md](11_alkalom/02_Riport_es_korzetek.md) | 11. alkalom: eszközriport Excelben helyiség, felelős, típus, állapot, körzet szerint; leltárkörzetek kezelése |
| [12_alkalom/01_Jegyzokonyv_hibakezeles_szerver.md](12_alkalom/01_Jegyzokonyv_hibakezeles_szerver.md) | 12. alkalom, szerveroldal: leltárjegyzőkönyv PDF-ben (kiegészítő funkció B), hibakezelés |
| [12_alkalom/02_Cimkeiv.md](12_alkalom/02_Cimkeiv.md) | 12. alkalom: címkeív PDF-ben (kiegészítő funkció B), eszköz- és helyiségcímke, belső kód |
| [13_alkalom/01_Teszteles_veglegesites_szerver.md](13_alkalom/01_Teszteles_veglegesites_szerver.md) | 13. alkalom, szerveroldal: optimista zárolás, hibás esetek tesztjei, futtatás SQL Serverrel |
| [13_alkalom/02_Valodi_listak_es_teszteles.md](13_alkalom/02_Valodi_listak_es_teszteles.md) | 13. alkalom: a valódi forráslisták importja, a tesztkészlet és az ellenőrző szkript összefoglalása |
| [14_alkalom/](14_alkalom/) | Záróbemutató: a csoport közös diasora (`Prezentacio/Zaro_prezentacio.pptx`) és előadói szövege, Horváth Máté és Kiss Barnabás fejezetei (docx), saját diák |

## Forráskód

### Szerkezet

```
LeltarKezelo.sln
├── src/
│   ├── Kliens/     WPF asztali alkalmazás (net8.0-windows), MVVM
│   │   ├── Views/             képernyők (XAML)
│   │   ├── ViewModels/        nézetmodellek (CommunityToolkit.Mvvm)
│   │   ├── Szolgaltatasok/    REST-kliens, munkamenet, párbeszédablakok
│   │   └── Stilusok/          saját stílusok, színpaletta (D-016)
│   ├── Szerver/    ASP.NET Core Web API (net8.0)
│   │   ├── Controllers/       HTTP végpontok
│   │   ├── Szolgaltatasok/    üzleti logika, hitelesítés
│   │   └── Adat/              EF Core DbContext, entitások, konfigurációk, kezdeti adatok
│   │       └── Migraciok/     EF Core migrációk
│   └── Kozos/      A kliens és a szerver közös típusai (DTO-k, felsorolások), API-útvonalak
├── tests/
│   └── Szerver.Tesztek/   A szerver API integrációs tesztjei és az adatmodell tesztjei (xUnit)
├── db/             Demóadat-szkript, az adatbázis-megszorítások ellenőrzése, Excel-mintafájlok (minta/)
└── .github/workflows/     CI: fordítás és tesztek minden pushnál és pull requestnél
```

### Szükséges eszközök

| Eszköz | Verzió |
|---|---|
| .NET SDK | 8.0 vagy újabb (a `global.json` újabb fő verziót is elfogad) |
| Microsoft SQL Server | 2019 vagy újabb, Express vagy Developer kiadás |
| EF Core parancssori eszköz | `dotnet tool install --global dotnet-ef --version 8.*` |
| Fejlesztőkörnyezet | Visual Studio 2022 (.NET asztali és ASP.NET munkaterhelés) vagy JetBrains Rider |

### Első indítás

1. **Helyi beállítások.** Másold le a mintafájlt, és töltsd ki a saját adataiddal:

   ```bash
   cp src/Szerver/appsettings.Local.example.json src/Szerver/appsettings.Local.json
   ```

   - `ConnectionStrings:Leltar` – a saját SQL Server példányod (a mintában `localhost\SQLEXPRESS`, Windows-hitelesítés;
     alapértelmezett, név nélküli példánynál – pl. Developer kiadás – `Server=localhost`);
   - `Jwt:Kulcs` – legalább 32 karakteres véletlen szöveg, pl. PowerShellben:
     `$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)`;
   - `KezdoAdmin` – fejlesztői módban, üres felhasználótábla esetén ezzel a névvel és jelszóval jön létre az első
     adminisztrátor.

   Az `appsettings.Local.json` **nem kerül a repóba** (`.gitignore`). Minden érték környezeti változóval is megadható,
   pl. `ConnectionStrings__Leltar`, `Jwt__Kulcs`.

2. **Adatbázis létrehozása** a repóban lévő migrációkból (a `src/Szerver/Adat/Migraciok` mappa). A migráció a teljes
   sémát és a kezdeti adatokat (kódtípusok, eszközállapotok, szerepkörök) is létrehozza:

   ```bash
   dotnet ef database update --project src/Szerver
   ```

3. **Demóadatok betöltése (nem kötelező).** Üres, frissen migrált adatbázisba tölt 240 eszközt kódokkal, helyiségeket,
   felelősöket, egy lezárt és egy nyitott leltárt, valamint öt demó felhasználót szerepkörönként
   (a felhasználóneveket és a közös demójelszót a szkript fejléce tartalmazza). Az adatbázis nevét igazítsd a sajátodhoz:

   ```bash
   sqlcmd -S localhost -E -C -d LeltarKezelo -f 65001 -i db/demoadatok.sql
   ```

   Ha demóadatokat töltesz be, a `KezdoAdmin` nem jön létre (mert már van felhasználó), helyette a demó felhasználókkal
   lehet belépni. Az adatbázis-megszorítások ellenőrzése: `sqlcmd ... -i db/ellenorzes.sql` (semmit nem módosít).
   Részletek: [04_alkalom/02_Adatbazis_es_tesztadatok.md](04_alkalom/02_Adatbazis_es_tesztadatok.md).

4. **Szerver indítása:**

   ```bash
   dotnet run --project src/Szerver --launch-profile https
   ```

   A Swagger felület: <https://localhost:7080/swagger> (HTTP-n: <http://localhost:5000/swagger>). Első HTTPS-indítás
   előtt: `dotnet dev-certs https --trust`.

5. **Kliens indítása** (külön terminálban vagy Visual Studióban több indítási projekttel):

   ```bash
   dotnet run --project src/Kliens
   ```

   A kliens a `src/Kliens/appsettings.json` `Szerver:Cim` értékén keresi a szervert (alapból `http://localhost:5000/`;
   eltérő címhez `src/Kliens/appsettings.Local.json`, ez nem kerül a repóba). Belépés a `KezdoAdmin` vagy egy demó
   felhasználó adataival. A képernyők leírása: [06_alkalom/04_Kliens.md](06_alkalom/04_Kliens.md).

### Tesztek

```bash
dotnet test
```

A szerver tesztjei memóriabeli adatbázissal, a valódi HTTP-csővezetéken keresztül futnak, így SQL Server nélkül is
lefuttathatók. Az adatmodell tesztjei (`AdatmodellTesztek`) az SQL Server-specifikus szabályokat (szűrt indexek,
számított oszlop, CHECK megszorítások, törlési szabályok) és azt ellenőrzik, hogy a migrációk naprakészek-e.
A GitHub Actions ugyanezt futtatja minden pushnál és pull requestnél (`.github/workflows/ci.yml`).

A `SqlServerTesztek`, a `SqlServerDarabszamTesztek`, a `SqlServerTortenetTesztek` és a `SqlServerEszkozTesztek` csak valódi SQL Serverrel fut,
különben kimarad. Saját, ideiglenes adatbázist hoznak létre a migrációkkal és a demóadatokkal, majd a végén törlik (PowerShellben):

```powershell
$env:LELTAR_TESZT_SQLSERVER = "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True"; dotnet test
```

### Gyors próba Swaggerben

1. `POST /api/auth/login` a `KezdoAdmin` adataival (vagy egy demó felhasználóval) → a válaszban kapott `token`
   értékét másold ki.
2. Jobb felül **Authorize** → illeszd be a tokent.
3. `GET /api/eszkozok?kereses=...&eszkozTipusId=&eszkozAllapotId=&helyisegId=&felelosId=&oldal=1&oldalMeret=50` →
   lapozott, szűrt eszközlista (a szűrők értékei: `/api/eszkoztipusok`, `/api/eszkozallapotok`, `/api/helyisegek`, `/api/felelosok`).
4. `GET /api/leltaridoszakok?statusz=Nyitott` → nyitott leltáridőszakok; `GET /api/leltarkorzetek` → körzetek.
5. `POST /api/leltaridoszakok/{id}/leolvasasok` `{ "kod": "...", "aktivKorzetId": 1 }` → a beolvasás minősítése.
   Olvasó nélkül tesztkód: `GET /api/leltaridoszakok/{id}/demokod?leltarkorzetId=1`.
6. `POST /api/eszkozok` / `PUT /api/eszkozok/{id}` → eszköz felvitele, módosítása (admin, leltárfelelős).
   A listában további szűrők: `leltarIdoszakId`, `megszunt`, `kodTipusId`, `ertekTol/Ig`, `beszerzesTol/Ig`, `rendezes`, `csokkeno`.
7. `GET /api/leltaridoszakok/{id}/jegyzokonyv.pdf` → leltárjegyzőkönyv egy lezárt időszakról.

### Főbb könyvtárak

| Könyvtár | Verzió | Hol | Mire |
|---|---|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 | Szerver | ORM, SQL Server elérés |
| Microsoft.EntityFrameworkCore.Design | 8.0.11 | Szerver | Migrációk (`dotnet ef`) |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 | Szerver | JWT token ellenőrzése |
| Microsoft.Extensions.Identity.Core | 8.0.11 | Szerver | Jelszó-hash (`PasswordHasher`, PBKDF2) |
| Swashbuckle.AspNetCore | 6.6.2 | Szerver | OpenAPI leírás, Swagger UI |
| ClosedXML | 0.105.1 | Szerver | Excel-import (és később az Excel-riportok), MIT licenc |
| QuestPDF | 2024.12.3 | Szerver | Leltárjegyzőkönyv PDF-ben, Community licenc (D-050) |
| CommunityToolkit.Mvvm | 8.3.2 | Kliens | MVVM: `[ObservableProperty]`, `[RelayCommand]` (D-014) |
| Microsoft.Extensions.DependencyInjection, …Configuration.Json | 8.0.1 | Kliens | Függőséginjektálás, a szervercím beállítása (`appsettings.json`) |
| xUnit, Microsoft.AspNetCore.Mvc.Testing, EF Core InMemory | 2.5.3 / 8.0.11 | Tesztek | Integrációs tesztek |

> A `.md` fájlokban lévő diagramok Mermaid formátumúak – GitHubon és VS Code-ban (Mermaid bővítménnyel) ábraként jelennek meg.

## Az 1. alkalom teendői – gyors checklist

- [ ] 3 fős csoport megalakult, nevek, Neptun-kódok, elérhetőségek rögzítve (`03_Csoport_es_szerepek.md`)
- [ ] Elsődleges szerepek kiosztva
- [ ] Csapatmegállapodás elfogadva (kommunikációs csatorna, határidők, heti egyeztetés)
- [ ] GitHub repository létrehozva, mindhárom tag hozzáadva
- [ ] Oktató hozzáadva a repóhoz: **nagyrobertemail@gmail.com**
- [ ] A `repo_sablon` tartalma feltöltve első commitként
- [ ] Letöltve a kari dolgozatsablon (Word vagy LaTeX) – döntés, melyiket használjuk
- [ ] Nyitott kérdések feltéve az oktatónak (`06_Kerdesek_az_oktatohoz.md`)
- [ ] 2. alkalomig tartó feladatok kiosztva (`05_Teendok_a_2_alkalomig.md`)
