# SajamKnjiga
Projektni zadatak iz predmeta **Osnovi informacionih sistema i softverskog inzenjerstva**, 2026/27.

Desktop aplikacija za upravljanje sajmom knjiga. 

- **Kontrolna tacka 1 (8.1 - 8.4):** konzolna aplikacija (ConsoleClient)
- **Kontrolna tacka 2 (8.5 - 8.12):** WPF aplikacija (WpfClient) po MVC sablonu, sa Observer sablonom i DTO klasama

# Tim
**Student 1:** Aleksa Okuka RA205-2024  
**Student 2:** Luka Marceta RA199-2024

# Struktura projekta
- **Core** - modeli, DAO klase, Observer (Subject, IObserver) i rad sa datotekama. Zajednicki za konzolnu i WPF aplikaciju.
- **ConsoleClient** - konzolna aplikacija (KT1)
- **WpfClient** - WPF aplikacija (KT2)
  - **Controllers** - kontroleri, posrednici izmedju prikaza i DAO klasa, proveravaju pravila
  - **DTO** - objekti za prikaz i unos podataka, sa validacijom
  - **Views** - forme za dodavanje i izmenu i prozor za izdavace
  - **MainWindow** - glavni prozor (meni, toolbar, tabele, statusna traka)

# Podela posla
### Student 1 - Aleksa Okuka
- **KT1:** modeli Posetilac, Kupovina, Izdavac; PosetilacDAO, KupovinaDAO, IzdavacDAO; PosetilacConsoleView, KupovinaConsoleView, IzdavacConsoleView
- **KT2:** menu bar, status bar, prikaz, dodavanje, izmena i brisanje posetilaca, dodavanje i izmena knjige (PosetilacController, PosetilacDTO, PosetilacForma, KnjigaForma)

### Student 2 - Luka Marceta
- **KT1:** modeli Adresa, Autor, Knjiga, KnjigaAutor, StavkaListeZelja; AdresaDAO, AutorDAO, KnjigaDAO, KnjigaAutorDAO, StavkaListeZeljaDAO; AdresaConsoleView, AutorConsoleView, KnjigaConsoleView
- **KT2:** glavni prozor, toolbar, prikaz, dodavanje, izmena i brisanje autora, prikaz i brisanje knjiga, prozor Izdavaci, About (AutorController, KnjigaController, IzdavacController, AutorDTO, KnjigaDTO, IzdavacDTO, AutorForma, IzdavaciProzor, Observer)

# Pokretanje
Potreban je .NET 10 SDK i Visual Studio 2022 ili noviji.

Otvoriti `SajamKnjiga.slnx` u Visual Studiu. 
Desni klik na projekat **WpfClient** (za konzolnu verziju: **ConsoleClient**).


Podaci se cuvaju u folderu Data/ pored SajamKnjiga.slnx, svaki entitet u svom .txt fajlu.