namespace HaszSlownik
{
    /// <summary>
    /// Słownik (tablica haszująca) z rozwiązywaniem kolizji metodą łańcuchową.
    ///
    /// - kubelki: tablica o rozmiarze m; każdy kubełek to początek listy jednokierunkowej (łańcucha),
    /// - funkcja haszująca: DJB2, indeks kubełka = hash(klucz) mod m,
    /// - klucze, które trafią do tego samego kubełka (kolizja), są dopisywane na koniec łańcucha,
    /// - gdy współczynnik zapełnienia α = n / m przekroczy 0,75, tablica się powiększa (rehashing).
    /// </summary>
    internal class TablicaHaszujaca
    {
        public const int PoczatkowyRozmiar = 11;           // liczba pierwsza
        public const double MaksymalnyWspolczynnik = 0.75; // próg powiększania tablicy

        private Wezel?[] kubelki;
        private readonly bool automatycznePowiekszanie;

        // Liczba elementów n
        public int LiczbaElementow { get; private set; }

        // Liczba kubełków m
        public int Rozmiar => kubelki.Length;

        // Współczynnik zapełnienia α = n / m (średnia długość łańcucha)
        public double WspolczynnikZapelnienia => (double)LiczbaElementow / Rozmiar;

        // Liczba porównań kluczy w ostatniej operacji (Dodaj, Szukaj, Usun)
        public long LiczbaPorownan { get; private set; }

        // Informacja dla okna: czy ostatnie dodanie spowodowało powiększenie tablicy
        public bool OstatnioPowiekszono { get; private set; }
        public int RozmiarPrzedPowiekszeniem { get; private set; }

        /// <param name="automatycznePowiekszanie">
        /// W programie zawsze true. Wartość false jest używana tylko w oknie pomiaru,
        /// żeby pokazać, co się dzieje bez powiększania (stały rozmiar m).
        /// </param>
        public TablicaHaszujaca(int rozmiar = PoczatkowyRozmiar, bool automatycznePowiekszanie = true)
        {
            kubelki = new Wezel?[rozmiar];
            this.automatycznePowiekszanie = automatycznePowiekszanie;
        }

        // ---------------- Funkcja haszująca ----------------

        /// <summary>
        /// DJB2 (Dan Bernstein): zaczynamy od 5381, a dla każdego znaku
        /// mnożymy wynik przez 33 i dodajemy kod znaku.
        /// Przepełnienie liczby jest zamierzone (wynik "zawija się" w zakresie uint).
        /// </summary>
        public static uint Haszuj(string klucz)
        {
            uint hash = 5381;
            foreach (char znak in klucz)
            {
                hash = unchecked(hash * 33 + znak);
            }
            return hash;
        }

        /// <summary>
        /// Metoda dzielenia: indeks = hash(klucz) mod m.
        /// </summary>
        public int IndeksKubelka(string klucz)
        {
            return (int)(Haszuj(klucz) % (uint)Rozmiar);
        }

        // ---------------- Operacje słownikowe ----------------

        /// <summary>
        /// Dodaje parę klucz-wartość. Jeśli klucz już istnieje, zmienia jego wartość.
        /// Zwraca true, gdy dodano nowy element, false, gdy zaktualizowano istniejący.
        /// </summary>
        public bool Dodaj(string klucz, string wartosc)
        {
            LiczbaPorownan = 0;
            OstatnioPowiekszono = false;

            int indeks = IndeksKubelka(klucz);

            // Przechodzimy łańcuch: szukamy klucza i zapamiętujemy ostatni element
            Wezel? aktualny = kubelki[indeks];
            Wezel? ostatni = null;
            while (aktualny != null)
            {
                LiczbaPorownan++;
                if (aktualny.Klucz == klucz)
                {
                    aktualny.Wartosc = wartosc; // klucz istnieje: aktualizacja wartości
                    return false;
                }
                ostatni = aktualny;
                aktualny = aktualny.Nastepny;
            }

            // Klucza nie ma: dopisujemy nowy węzeł na koniec łańcucha
            Wezel nowy = new Wezel(klucz, wartosc);
            if (ostatni == null)
                kubelki[indeks] = nowy;      // kubełek był pusty
            else
                ostatni.Nastepny = nowy;     // kolizja: dopisanie do łańcucha

            LiczbaElementow++;

            // Za duże zapełnienie: powiększamy tablicę
            if (automatycznePowiekszanie && WspolczynnikZapelnienia > MaksymalnyWspolczynnik)
            {
                Powieksz();
            }

            return true;
        }

        /// <summary>
        /// Zwraca wartość dla klucza albo null, jeśli klucza nie ma w słowniku.
        /// </summary>
        public string? Szukaj(string klucz)
        {
            LiczbaPorownan = 0;

            Wezel? aktualny = kubelki[IndeksKubelka(klucz)];
            while (aktualny != null)
            {
                LiczbaPorownan++;
                if (aktualny.Klucz == klucz)
                    return aktualny.Wartosc;
                aktualny = aktualny.Nastepny;
            }
            return null;
        }

        /// <summary>
        /// Usuwa element o podanym kluczu. Zwraca false, jeśli klucza nie było.
        /// </summary>
        public bool Usun(string klucz)
        {
            LiczbaPorownan = 0;
            int indeks = IndeksKubelka(klucz);

            Wezel? aktualny = kubelki[indeks];
            Wezel? poprzedni = null;
            while (aktualny != null)
            {
                LiczbaPorownan++;
                if (aktualny.Klucz == klucz)
                {
                    // "Wypinamy" węzeł z łańcucha
                    if (poprzedni == null)
                        kubelki[indeks] = aktualny.Nastepny;   // usuwamy pierwszy element
                    else
                        poprzedni.Nastepny = aktualny.Nastepny; // usuwamy element ze środka lub końca

                    LiczbaElementow--;
                    return true;
                }
                poprzedni = aktualny;
                aktualny = aktualny.Nastepny;
            }
            return false;
        }

        /// <summary>
        /// Usuwa wszystkie elementy i przywraca początkowy rozmiar tablicy.
        /// </summary>
        public void Wyczysc()
        {
            kubelki = new Wezel?[PoczatkowyRozmiar];
            LiczbaElementow = 0;
            LiczbaPorownan = 0;
            OstatnioPowiekszono = false;
        }

        // ---------------- Powiększanie tablicy (rehashing) ----------------

        /// <summary>
        /// Tworzy około 2 razy większą tablicę (rozmiar = liczba pierwsza)
        /// i przenosi do niej wszystkie węzły. Indeksy trzeba policzyć od nowa,
        /// bo zależą od m (hash mod m).
        /// </summary>
        private void Powieksz()
        {
            Wezel?[] stareKubelki = kubelki;
            RozmiarPrzedPowiekszeniem = stareKubelki.Length;
            kubelki = new Wezel?[NastepnaLiczbaPierwsza(2 * stareKubelki.Length)];

            foreach (Wezel? pierwszy in stareKubelki)
            {
                Wezel? aktualny = pierwszy;
                while (aktualny != null)
                {
                    Wezel? nastepny = aktualny.Nastepny; // zapamiętujemy, zanim odłączymy węzeł
                    aktualny.Nastepny = null;
                    DopiszNaKoniec(IndeksKubelka(aktualny.Klucz), aktualny);
                    aktualny = nastepny;
                }
            }

            OstatnioPowiekszono = true;
        }

        private void DopiszNaKoniec(int indeks, Wezel wezel)
        {
            if (kubelki[indeks] == null)
            {
                kubelki[indeks] = wezel;
                return;
            }

            Wezel ostatni = kubelki[indeks]!;
            while (ostatni.Nastepny != null)
                ostatni = ostatni.Nastepny;
            ostatni.Nastepny = wezel;
        }

        public static int NastepnaLiczbaPierwsza(int od)
        {
            int liczba = od;
            while (!CzyPierwsza(liczba))
                liczba++;
            return liczba;
        }

        public static bool CzyPierwsza(int liczba)
        {
            if (liczba < 2) return false;
            for (int dzielnik = 2; dzielnik * dzielnik <= liczba; dzielnik++)
            {
                if (liczba % dzielnik == 0)
                    return false;
            }
            return true;
        }

        // ---------------- Dane do wizualizacji i statystyk ----------------

        // Pierwszy węzeł łańcucha w kubełku (null = kubełek pusty)
        public Wezel? PierwszyWKubelku(int indeks)
        {
            return kubelki[indeks];
        }

        public int DlugoscLancucha(int indeks)
        {
            int dlugosc = 0;
            for (Wezel? w = kubelki[indeks]; w != null; w = w.Nastepny)
                dlugosc++;
            return dlugosc;
        }

        public int NajdluzszyLancuch()
        {
            int najdluzszy = 0;
            for (int i = 0; i < Rozmiar; i++)
                najdluzszy = Math.Max(najdluzszy, DlugoscLancucha(i));
            return najdluzszy;
        }

        public int LiczbaPustychKubelkow()
        {
            int puste = 0;
            foreach (Wezel? pierwszy in kubelki)
            {
                if (pierwszy == null)
                    puste++;
            }
            return puste;
        }

        /// <summary>
        /// Liczba kolizji = liczba elementów, które nie są pierwsze w swoim kubełku
        /// (trafiły do kubełka, w którym już coś było).
        /// </summary>
        public int LiczbaKolizji()
        {
            int zajete = Rozmiar - LiczbaPustychKubelkow();
            return LiczbaElementow - zajete;
        }
    }
}
