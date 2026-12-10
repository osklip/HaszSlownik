# HaszSlownik – słownik oparty na tablicy haszującej z metodą łańcuchową

Aplikacja Windows Forms (C#, .NET 10) implementująca słownik (pary klucz-wartość) za pomocą tablicy haszującej. Kolizje są rozwiązywane metodą łańcuchową: każdy kubełek tablicy to początek listy jednokierunkowej.

## Uruchomienie
1. Otwórz `HaszSlownik.slnx` w Visual Studio.
2. Do pomiarów czasu ustaw konfigurację **Release**.
3. Uruchom (F5 lub Ctrl+F5).

## Pliki
| Plik | Zawartość |
|---|---|
| `Wezel.cs` | Element łańcucha: `Klucz`, `Wartosc`, `Nastepny` |
| `TablicaHaszujaca.cs` | Słownik: funkcja haszująca DJB2, `Dodaj`, `Szukaj`, `Usun`, powiększanie tablicy, statystyki |
| `Form1.cs` | Okno główne: operacje na słowniku, widok kubełków, statystyki |
| `FormPomiar.cs` | Okno pomiaru: czas i liczba porównań przy wyszukiwaniu |
| `Wykres.cs` | Wykres liniowy rysowany ręcznie (kilka serii, legenda) |
| `Przyklady/slownik_pl_en.txt` | 108 par słów polsko-angielskich w formacie `klucz;wartość` |

## Jak działa słownik
- **Funkcja haszująca DJB2:** zaczynamy od 5381, a dla każdego znaku klucza mnożymy wynik przez 33 i dodajemy kod znaku.
- **Indeks kubełka (metoda dzielenia):** `indeks = hash(klucz) mod m`, gdzie `m` to liczba kubełków (liczba pierwsza, na początku 11).
- **Kolizja:** gdy dwa klucze trafią do tego samego kubełka, nowy element jest dopisywany na koniec łańcucha.
- **Dodaj:** jeśli klucz już istnieje, zmienia się tylko jego wartość (klucze są unikalne).
- **Usuń:** węzeł jest „wypinany” z łańcucha (poprzedni węzeł wskazuje na następny).
- **Powiększanie (rehashing):** gdy współczynnik zapełnienia `α = n/m` przekroczy 0,75, tablica rośnie do pierwszej liczby pierwszej nie mniejszej niż `2m`, a wszystkie elementy są przenoszone, bo ich indeksy zależą od `m`.

## Okno główne
- **Dodaj / Szukaj / Usuń** – operacja na kluczu z pola „Klucz” (Enter = Dodaj). Pod przyciskami widać obliczony hash, indeks kubełka, liczbę porównań kluczy, a przy dodawaniu informację o kolizji i powiększeniu tablicy.
- **Wczytaj plik .txt** – dodaje pary `klucz;wartość` z pliku (okno otwiera się w folderze `Przyklady`).
- **Wyczyść** – usuwa wszystkie elementy i przywraca 11 kubełków.
- **Wykres czasu** – otwiera okno pomiaru.
- Lista kubełków pokazuje każdy łańcuch, np. `[ 8]  okno = window  →  drzwi = door  →  ∅`; kubełek ostatniej operacji jest zaznaczony.
- Statystyki: `n`, `m`, `α`, najdłuższy łańcuch, puste kubełki, kolizje.

## Okno pomiaru
Dla n = 2000, 4000, …, 20000 losowych kluczy program porównuje dwie tablice:
- **z powiększaniem** (jak w oknie głównym): `α ≤ 0,75`, średnio około 1,2–1,35 porównania na wyszukiwanie niezależnie od `n` → czas stały, **O(1)**,
- **o stałym rozmiarze m** (domyślnie 101, bez powiększania): `α = n/m` rośnie, łańcuchy się wydłużają, liczba porównań rośnie liniowo (od około 11 do 100) → **O(n)**, czyli przypadek pesymistyczny z prezentacji.

## Scenariusz pokazu (okno główne)
Wartości sprawdzone programem.

1. Dodaj kolejno: `kot`, `pies`, `dom`, `okno`, `drzwi`, `las`, `rzeka`, `morze` (dowolne tłumaczenia).
   - Przy `drzwi` pojawi się **kolizja**: `okno` i `drzwi` mają indeks 8 przy m = 11.
2. Dodaj `stół`.
   - Najpierw kolizja z `dom` (kubełek 10), a potem n = 9 i α = 9/11 ≈ 0,82 > 0,75, więc **tablica powiększa się z 11 do 23 kubełków** i wszystkie elementy zmieniają kubełki.
3. Wyszukaj `drzwi` (1 porównanie) i nieistniejący klucz, np. `xyz`.
4. Usuń jeden z elementów długiego łańcucha i pokaż, że reszta łańcucha została.
5. **Wyczyść** i **Wczytaj plik** `slownik_pl_en.txt`: 108 par, tablica rośnie do 197 kubełków, α ≈ 0,55, najdłuższy łańcuch ma 3 elementy, 27 kolizji.
6. **Wykres czasu → Wykonaj pomiar**: dwie linie pokazują O(1) przy powiększaniu i O(n) przy stałym m.
