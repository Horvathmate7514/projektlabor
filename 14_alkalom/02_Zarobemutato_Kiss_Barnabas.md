# Záróbemutató – Kiss Barnabás előadói szövege

Kb. 3 perc, 5 dia (`Prezentacio/Kiss_Barnabas_zaro_diak.pptx`), Horváth Máté diáival azonos stílusban, a csoport közös
diasorába illeszthető az ő részei után. A szöveg a diák jegyzeteiben is benne van.

## 1. Adatmodell: elvárt, tényleges, történet

Az adatmodellben az elvárt állomány és a leltár eredménye külön van: nyitáskor pillanatkép készül, a leolvasás
esemény, a darabszám ezekből számolódik. A történeti adat üzleti adat: a hely, a felelős és az állapot nem íródik
felül, hanem új sor keletkezik érvényességi idővel, ezért bármely korábbi időpont visszakereshető. A szabályokat az
adatbázis is őrzi, nem csak a szerver.

## 2. Excelből adatbázisba: a valódi SAP-lista

Az oktatótól két valódi SAP-eszközlistát kaptunk. Az import kézi beállítás nélkül felismeri a fejlécet, kihagyja a
lista részösszeg-sorait, az alszámos tételt külön eszközként veszi fel, és a főeszköz kiegészítőjeként kapcsolja.
A 261-es lista mind az 1089 tétele bekerül, a 262-esből 2531 tételből 5 marad ki: ezek a két listában más-más eszközön
szereplő leltárszámok, valódi adathibák. Ugyanaz a fájl másodszor importálva semmit nem változtat.

## 3. Riport, címke, törzsadat

Az eszközlista bármely szűrésével Excel riport készül helyiség, felelős, típus, állapot vagy körzet szerint:
összesítő lap és csoportosított eszközlista. A kiegészítő funkció címke része PDF etikettívet készít beállítható
elrendezéssel; ha egy eszköznek nincs nyomtatható kódja, belső kódot kap, és minden nyomtatás bekerül az audit
naplóba. A helyiségcímkével a leltározó a beolvasás elején választja ki a helyiséget.

## 4. Minőség: amit a tesztek bizonyítanak

A minőséget nem csak a kód saját tesztjei mutatják: egy tisztán SQL-ben írt, független számítás körzetenként egyezik
az összesítéssel, és 18 következetességi pont ellenőrzi az adatokat. 293 automatikus teszt van, ebből 12 valódi SQL
Serveren fut. Szándékosan elrontott szabálynál 7 teszt bukik el, tehát a tesztek érzékenyek. Nagy adaton is mértünk:
az összesítés egy másodperc alatt van.

## 5. Problémák, megoldások, hozzájárulás

A legnehezebb a valódi lista volt: részösszeg-sorok, alszámok, több tételnél ismétlődő régi kódok. Mindegyikre
szabályt írtunk, és a valódi adathibát nem javítjuk csendben, hanem kimarad és naplózódik. Az én részem az adat, az
import és export, a történetiség és a tesztelés volt. Továbbfejlesztésként a mentett importsablonokat, az ütemezett
importot és a közvetlen címkenyomtatást javasolnám.

## Várható kérdések

- **Miért nem törlünk adatot?** Mert a régi leltárnak és egy korábbi állapotnak rekonstruálhatónak kell maradnia;
  törlés helyett állapotváltás és érvényességi idő van (D-001, D-045).
- **Mi lesz az 5 hibás sorral?** Az adatgazdának kell eldöntenie, melyik eszközé a leltárszám; javítás után a fájl
  újra importálható, a többi sor változatlan marad.
- **Miért marad ki a részösszeg-sor?** Mert nem tétel: nincs megnevezése, körzete és kódja, csak összeg.
- **Honnan tudjuk, hogy a darabszám jó?** Egy tőle független SQL-számítás körzetenként ugyanazt adja; ezt teszt ellenőrzi.
- **Mi történik, ha egy eszköznek nincs olvasható kódja?** Címkenyomtatáskor belső vonalkódot kap, amely onnantól
  beolvasható.
