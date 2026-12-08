# Záróbemutató – a csoport közös diasora és előadói szövege

16 dia, kb. 8,5 perc (`Prezentacio/Zaro_prezentacio.pptx`). Az 1–2. és a 16. dia a 10. alkalom prezentációjából, a 3–5.
a kliens képernyőivel (demóadatokon készült képek), a 6–10. Horváth Máté, a 11–15. Kiss Barnabás záró diái. A szöveg a
diák jegyzeteiben is benne van; az előadók és az időzítés a jegyzetek elején áll.

**Élő bemutatóhoz:** a demóadatokban a leltárkörzetek között ott van a két SAP-telephely (`2610000000`, `2620000000`)
is, ezek kódja a lista elejére kerül. A *Leltározás* képernyőn ezért előbb egy demókörzetet (pl. MIK-A) kell
kiválasztani, különben a „Demó” gombok nem találnak beolvasható eszközt.

## 1. Címdia

~15 mp - Bárkányi Máté. Bemutatkozás: Bárkányi Máté, Horváth Máté és Kiss Barnabás. A félévben egy vonalkódos leltározó és eszköznyilvántartó rendszert készítettünk egyetemi környezetre. Először a kliensben mutatjuk meg a leltár menetét, utána a szerver és az adatkezelés megoldásait.

## 2. Mit ad hozzá a rendszerünk?

~25 mp - Horváth Máté. Öt meglévő rendszert vizsgáltunk meg; egyik sem kezeli egyszerre a helyszíni, körzetalapú vonalkódos leltárt és a hosszú távú, történeti nyilvántartást. A mi rendszerünk ezt az öt dolgot adja: egységes folyamat, reprodukálható leltár, valósághű azonosítás, kiegészítők ellenőrzése és teljes történet.

## 3. Leltározás a kliensben

~40 mp - Bárkányi Máté. A leltározó kiválasztja a nyitott leltáridőszakot, a körzetet és ha akarja, a helyiséget. A vonalkódolvasó billentyűzetként működik: a kód a mezőbe kerül, az Enter rögzíti, a kurzor mindig ott marad. Minden beolvasás után azonnal, színnel látszik az eredmény: zöld a rendben, piros az ismeretlen kód. Lent a saját beolvasások listája, ahol egy hibás beolvasás sztornózható. A bemutatón a demó gombokkal olvasó nélkül is beolvasunk.

## 4. Eredmények és riportok

~40 mp - Bárkányi Máté. Az áttekintő oldalon fent a leltáridőszak körzetenkénti összesítése látszik: elvárt, rendben, hiány, többlet és a más körzetben előkerült eszközök. Lent a tételek, körzetre és állapotra szűrve; dupla kattintással megnyílik az eszköz adatlapja. Innen tölthető le a szűrt lista Excelben és a lezárt leltár jegyzőkönyve PDF-ben, egy külön oldalon pedig két leltár vethető össze eszközönként.

## 5. Eszközök: adatlap és történet

~40 mp - Bárkányi Máté. Az eszközlista bármely mezőre szűrhető, rendezhető és lapozható. Egy eszköz adatlapján látszik minden kódja; innen szerkeszthetők az alapadatok és a kódok, és itt állítható át a hely, a felelős, a típus és az állapot. A Történet fülön minden változás időrendben látszik, a Korábbi időpont fülön az eszköz bármely múltbeli állapota lekérdezhető, a Kiegészítők fülön pedig a tartozékok kezelhetők.

## 6. Vékony kliens, okos szerver

~35 mp - Horváth Máté. Az architektúra két rétegű: WPF kliens és ASP.NET Core REST szerver, alatta SQL Server. A kliens csak megjelenít és hív; minden üzleti szabály – beolvasás minősítése, darabszám, jogosultság – a szerveren van, így két kliens nem dönthet eltérően. JSON-t használunk HTTPS-en, JWT tokennel; a szerepkört és a körzeteket a szerver minden kérésnél ellenőrzi. A hibák egységes Problem Details formában, magyar üzenettel jönnek.

## 7. Egy beolvasás útja

~35 mp - Horváth Máté. Amikor a leltározó beolvas egy kódot, a szerver normalizálja, megkeresi az aktív kódok között – egy eszköznek több kódja is lehet –, majd minősíti. Hat kimenet van: rendben, más körzet, ismételt, többlet, ismeretlen kód és nem aktív eszköz. A más körzet eszközét nem dobjuk el, rögzítjük, és mindkét körzet összesítésében látszik. A darabszámot nem tároljuk, hanem a leolvasásokból számoljuk, így egy hibás beolvasás sztornóval azonnal javítható.

## 8. Az eredménytől a jegyzőkönyvig

~35 mp - Horváth Máté. A leltár nyitásakor pillanatkép készül az elvárt állományról, így a forrásadat és az eredmény külön marad, és a korábbi leltárak nem változnak. Az összesítés tételenként és körzetenként mutatja a hiányt, a többletet és a más körzetből előkerült eszközt, két időszak pedig eszközönként összevethető. Az admin eszközt vehet fel és módosíthat; a kód sosem törlődik, csak inaktív lesz. A kiegészítő funkció szerveroldali része a leltárjegyzőkönyv: lezárt leltárról PDF, egyedi azonosítóval, aláírási helyekkel, és a generálás naplózódik.

## 9. Megbízható adatkezelés

~35 mp - Horváth Máté. Az előzetes ellenőrzés adja az érthető üzenetet, az adatbázis megszorítása a végső védelmet. Ha két leltárfelelős egyszerre szerkeszti ugyanazt az eszközt, optimista zárolás véd: a második 409-et kap, nem írja felül csendben a másikat. A szerveroldalon 293 automatikus teszt fut a valódi HTTP-csővezetéken, ebből 12 valódi SQL Serveren, ideiglenes adatbázissal, mert a memóriabeli adatbázis nem ellenőrzi az indexeket és a megszorításokat. A CI minden pushnál lefuttatja őket.

## 10. Problémák, megoldások, hozzájárulás

~35 mp - Horváth Máté. Három nehéz pontot emelnék ki: egy eszköznek több kódja is lehet, ezért a kódok külön táblában, normalizálva, egyedi indexszel vannak. A mennyiséges tételeknél a túlolvasást és a véletlen ismétlést a leolvasásokból számolt darabszám és a sztornó kezeli. A korábbi leltárak megőrzését a pillanatkép oldja meg. Az én részem a szerver és az üzleti logika volt a PoC-tól a jegyzőkönyvig; minden döntést a döntési naplóban indokoltunk. Továbbfejlesztés: valós idejű értesítés és egyetemi egyszeri bejelentkezés.

## 11. Adatmodell: elvárt, tényleges, történet

~35 mp - Kiss Barnabás. Az adatmodellben az elvárt állomány és a leltár eredménye külön van: nyitáskor pillanatkép készül, a leolvasás esemény, a darabszám ezekből számolódik. A történeti adat üzleti adat: a hely, a felelős és az állapot nem íródik felül, hanem új sor keletkezik érvényességi idővel, ezért bármely korábbi időpont visszakereshető. A szabályokat az adatbázis is őrzi, nem csak a szerver.

## 12. Excelből adatbázisba: a valódi SAP-lista

~35 mp - Kiss Barnabás. Az oktatótól két valódi SAP-eszközlistát kaptunk. Az import kézi beállítás nélkül felismeri a fejlécet, kihagyja a lista részösszeg-sorait, az alszámos tételt külön eszközként veszi fel, és a főeszköz kiegészítőjeként kapcsolja. A 261-es lista mind az 1089 tétele bekerül, a 262-esből 2531 tételből 5 marad ki: ezek a két listában más-más eszközön szereplő leltárszámok, valódi adathibák. Ugyanaz a fájl másodszor importálva semmit nem változtat.

## 13. Riport, címke, törzsadat

~35 mp - Kiss Barnabás. Az eszközlista bármely szűrésével Excel riport készül helyiség, felelős, típus, állapot vagy körzet szerint: összesítő lap és csoportosított eszközlista. A kiegészítő funkció címke része PDF etikettívet készít beállítható elrendezéssel; ha egy eszköznek nincs nyomtatható kódja, belső kódot kap, és minden nyomtatás bekerül az audit naplóba. A helyiségcímkével a leltározó a beolvasás elején választja ki a helyiséget.

## 14. Minőség: amit a tesztek bizonyítanak

~35 mp - Kiss Barnabás. A minőséget nem csak a kód saját tesztjei mutatják: egy tisztán SQL-ben írt, független számítás körzetenként egyezik az összesítéssel, és 18 következetességi pont ellenőrzi az adatokat. 293 automatikus teszt van, ebből 12 valódi SQL Serveren fut. Szándékosan elrontott szabálynál 7 teszt bukik el, tehát a tesztek érzékenyek. Nagy adaton is mértünk: az összesítés egy másodperc alatt van.

## 15. Problémák, megoldások, hozzájárulás

~35 mp - Kiss Barnabás. A legnehezebb a valódi lista volt: részösszeg-sorok, alszámok, több tételnél ismétlődő régi kódok. Mindegyikre szabályt írtunk, és a valódi adathibát nem javítjuk csendben, hanem kimarad és naplózódik. Az én részem az adat, az import és export, a történetiség és a tesztelés volt. Továbbfejlesztésként a mentett importsablonokat, az ütemezett importot és a közvetlen címkenyomtatást javasolnám.

## 16. Összegzés és továbbfejlesztés

~30 mp - mindhárman egy-egy mondatban. Bárkányi Máté: a kliens a teljes leltárfolyamatot végigviszi a beolvasástól a riportig. Horváth Máté: minden üzleti szabály a szerveren van, tesztekkel és optimista zárolással védve. Kiss Barnabás: a valódi SAP-listák kézi beállítás nélkül betölthetők, és az eredményt egy független SQL-ellenőrzés is igazolja. Köszönjük a figyelmet, várjuk a kérdéseket.

