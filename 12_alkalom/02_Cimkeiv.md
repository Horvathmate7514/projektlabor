# Címkeív-generálás – a kiegészítő funkció B része

**Felelős:** Kiss Barnabás · **Állapot:** a szerveroldal, a tesztek és a kliens *Címkenyomtatás* oldala elkészült

A kiegészítő funkció B részéből (`03_alkalom/01_Kiegeszito_funkcio_javaslat.md`) a leltárjegyzőkönyvet Horváth Máté
készítette el (D-050), a címkeív az én részem. Cél: a hiányzó vagy olvashatatlan címke a helyszínen pótolható legyen,
és a helyiségnek is legyen beolvasható címkéje. Döntés: D-055 (javasolt).

## 1. Végpontok

Jogosultság: admin, leltárfelelős. A válasz PDF; a kérés POST, mert a nyomtatás naplózódik, és új kódot is létrehozhat.

| Metódus és útvonal | Törzs |
|---|---|
| `POST /api/cimkek/eszkozok` | `{ "eszkozIdk": [1, 2], "formatum": "Vonalkod", "elrendezes": { … } }` vagy `{ "helyisegId": 12 }` – egy helyiség összes élő eszköze |
| `POST /api/cimkek/helyisegek` | `{ "helyisegIdk": [12, 13], "formatum": "QrKod" }` |

**Elrendezés** (minden mm-ben, A4-es lapon; alapérték a gyakori 3 × 8-as, 70 × 37 mm-es ív):

| Mező | Alapérték | Megengedett |
|---|---|---|
| `oszlopok`, `sorok` | 3, 8 | 1–6, 1–16 |
| `margoFelul`, `margoOldalt` | 0, 0 | 0–50 |
| `koz` (hézag a címkék között) | 0 | 0–20 |
| `kihagyottHelyek` | 0 | egy részben már felhasznált ív első üres helyei |

Ha a címke 25 × 15 mm-nél kisebb lenne, a kérés 400-at kap, és a hibaüzenet megadja a kiszámolt méretet.

## 2. Mi kerül a címkére?

**Eszközcímke:** megnevezés, a leltári szám (ha nem az a nyomtatott kód), vonalkód vagy QR-kód, alatta a kód
szövege, legalul az aktuális helyiség. A nyomtatott kód választási sorrendje: leltári szám 1 → SAP szám → belső
vonalkód → leltári szám 2 → gyártási szám, mindig az első aktív, vonalkódként használható, és az adott formátumban
kódolható kód. A Code 128 csak ASCII karaktert kódol; ékezetes kódhoz QR-kód kell.

**Ha nincs nyomtatható kód**, az eszköz új, egyedi **belső vonalkódot** kap (`BV-00000900`), és ez kerül a címkére;
a kód ettől kezdve beolvasható. Ha az érték foglalt, sorszám kerül a végére.

**Helyiségcímke:** épület és szobaszám, megnevezés, emelet és a helyiség vonalkódja. Ha a helyiségnek nincs
vonalkódja, `H-000012` alakú kódot kap (eszközkóddal nem ütközhet, D-043).

A vonalkód két oldalán 10 modulnyi üres sáv van, ezt a kézi olvasók igénylik. Kis címkén a szöveg és a kód együtt
kicsinyedik, hogy ne lógjon ki.

## 3. Naplózás

Minden kinyomtatott címke egy sort kap az audit naplóban: entitás `Eszkoz` vagy `Helyiseg`, művelet `CIMKENYOMTATAS`,
új érték `{"Kod":"L-1001","Cimkeiv":"CK-20261208…"}`. Így az eszköz történetében látszik, mikor, ki és milyen kóddal
nyomtatott rá címkét. A létrehozott belső kód és helyiség-vonalkód az automatikus naplózással kerül be (D-046).

## 4. Megvalósítás

| Rész | Hol |
|---|---|
| Közös típusok | `src/Kozos/Cimkek/CimkeAdatok.cs`, `ApiUtvonalak.EszkozCimkek`, `HelyisegCimkek` |
| Szolgáltatás | `src/Szerver/Szolgaltatasok/CimkeSzolgaltatas.cs` (QuestPDF, ZXing.Net `BarcodeWriterSvg`) |
| Végpontok | `src/Szerver/Controllers/CimkekController.cs` |
| Új csomag | `ZXing.Net` 0.16.9 (a D-009-ben választott könyvtár) |

## 5. Tesztek

`tests/Szerver.Tesztek/CimkeTesztek.cs` – 5 teszt: eszközcímke a leltári számmal és naplósorral; belső kód
létrehozása, ha a meglévő kód nem nyomtatható (QR-kódhoz nem kell); helyiség összes eszköze és a helyiségcímke
vonalkódja (ismételt nyomtatásnál ugyanaz); többlapos ív részben használt ívvel; hibás kérések (üres, nem létező
eszköz, üres helyiség, túl sok oszlop, túl nagy margó, túl sok kihagyott hely) és a leltározó 403-a. A generált
PDF-et képként is ellenőriztük.

## 6. Nyitott pontok

- **Kliens:** a *Címkenyomtatás* oldal (`src/Kliens/Views/Kezeles/CimkeOldal.cs`, Admin és Leltárfelelős) a bemutatóhoz
  elkészült: kijelölt eszközök, egy helyiség összes eszköze vagy kijelölt helyiségek, vonalkód vagy QR-kód, az elrendezés
  mezői, mentés és megnyitás. Bárkányi Máté kliensének stílusát és vezérlőit használja; ha átdolgozza, a szerver
  oldalán nem kell változtatni.
- **Valódi etikettív:** az alapértéket egy próbanyomtatással kell egyeztetni a beszerzett ívvel.
- **„Hiányzó címke” jelölés:** nincs az adatmodellben; ha kell, a leltározó képernyőn rögzíthető jelzés és egy szűrő
  kellene hozzá.
- **A kamerás beolvasás** (A rész, Bárkányi Máté) még nincs meg; a QR-kódos címke ehhez is jó lesz.
