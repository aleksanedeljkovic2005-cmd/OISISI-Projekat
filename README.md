# OISISI-Projekat – Sajam knjiga

Aplikacija u C# (.NET 10) za vođenje evidencije sajma knjiga: posetioci, autori, knjige, kupovine i izdavači.
Sastoji se od konzolne aplikacije (domaći 1) i WPF aplikacije sa grafičkim interfejsom (domaći 2 / KT2).

## Tim
- Aleksa Nedeljković (Student 2)
- Bogdan Injac (Student 1)

## Arhitektura (MVC + Observer + DTO)
- **Model** – `Core/Models` (entiteti) i `Core/DAO` (rad sa fajlovima)
- **Controller** – `Core/Controllers`: prozori nikad ne pozivaju DAO direktno, već preko kontrolera
- **View** – `WpfApp` (XAML prozori i dijalozi)
- **Observer** – `Core/Observer` (`IObserver`, `Subject`): svaki DAO ima `Subject` i posle dodavanja,
  izmene i brisanja obaveštava posmatrače; glavni prozor je posmatrač i sam osvežava tabele
- **DTO** – `WpfApp/DTO`: klase za prikaz i unos u GUI-ju (`INotifyPropertyChanged` + validacija
  preko `IDataErrorInfo`; dugme „Potvrdi“ je aktivno samo kad su sva polja ispravna)
- `Core/DAO/Skladiste` – po jedna zajednička instanca svakog DAO-a, da svi kontroleri rade nad istim podacima

## Struktura projekta
- `Core/Models` – modeli (entiteti)
- `Core/DAO` – klase za rad sa podacima + `Skladiste`
- `Core/Controllers` – kontroleri
- `Core/Observer` – Observer šablon
- `Core/Utils` – zajednička serijalizacija u fajlove
- `ConsoleApp/Meniji` – konzolni meniji i validacija unosa
- `ConsoleApp/Data` – podaci (zajednički za konzolnu i WPF aplikaciju)
- `WpfApp` – glavni prozor, `Views` (dijalozi), `DTO`

## Čuvanje podataka
Podaci se čuvaju u tekstualnim fajlovima u folderu `ConsoleApp/Data`, koje koriste i konzolna i WPF aplikacija.
Jedna linija = jedan objekat, polja su odvojena znakom `|`, a liste ID-jeva zarezom.
Veze između entiteta čuvaju se preko ID-jeva. Pri brisanju se vodi računa o referencijalnim zavisnostima.

## Ko je šta radio

### Aleksa
**Domaći 1**
- Modeli: `Adresa`, `Autor`, `Knjiga`
- `ISerializable` i `Serializer<T>` (zajednička serijalizacija)
- `BaseDAO<T>`, `AdresaDAO`, `AutorDAO`, `KnjigaDAO`
- Konzola: `AutorMeni` i `KnjigaMeni` (prikaz, dodavanje, izmena, brisanje)
- Test podaci (`adrese.txt`, `autori.txt`, `knjige.txt`)

**Domaći 2**
- WPF projekat i glavni prozor (8.5)
- Toolbar (8.7)
- `AutorDTO`, `AutorController`, `KnjigaDTO`, `KnjigaController`
- Prikaz autora i knjiga (8.9)
- Dodavanje i izmena autora (8.10, 8.11) – `AutorWindow`
- Brisanje autora i knjige (8.12)
- Zajednički folder sa podacima za konzolu i WPF

### Bogdan
**Domaći 1**
- Solution i glavni meni
- Modeli: `Posetilac`, `StatusPosetioca`, `Kupovina`, `Izdavac`
- Serijalizacija (ToLine/FromLine) za Posetilac, Kupovina i Izdavac
- `PosetilacDAO`, `KupovinaDAO`, `IzdavacDAO`
- Konzola: `PosetilacMeni`, `KupovinaMeni`, `IzdavacMeni`
- `Unos` (validacija unosa sa tastature)

**Domaći 2**
- Observer šablon (`IObserver`, `Subject`) i obaveštavanje iz `BaseDAO`
- `Skladiste` (zajedničke instance DAO-a)
- `PosetilacController`, `PosetilacDTO`, `IzdavacController`, `IzdavacDTO`
- Menu Bar (8.6), prozor za izdavače, About dijalog
- Status Bar (8.8)
- Prikaz, dodavanje, izmena i brisanje posetioca (8.9–8.12) – `PosetilacWindow`
- Dodavanje i izmena knjige (8.10, 8.11) – `KnjigaWindow`, promena izdavača u `KnjigaController.Izmeni`
- Test podaci (`posetioci.txt`, `kupovine.txt`, `izdavaci.txt`)

Napomena: commit „dodavanje i izmena knjige“ (1b21848) greškom nosi to ime – sadrži brisanje posetioca u GUI-ju.
Dodavanje i izmena knjige su u commitovima „Dodavanje knjige u gui“ i „Izmena knjige u gui“.

## Pokretanje
1. Klonirati repozitorijum.
2. Otvoriti `SajamKnjiga/SajamKnjiga.slnx` u Visual Studiju 2026.
3. Za grafički interfejs: desni klik na `WpfApp` → **Set as Startup Project** → F5.
4. Za konzolu: desni klik na `ConsoleApp` → **Set as Startup Project** → F5.
