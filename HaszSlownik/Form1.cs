using System.Text;

namespace HaszSlownik
{
    public partial class Form1 : Form
    {
        private readonly TablicaHaszujaca tablica = new TablicaHaszujaca();

        public Form1()
        {
            InitializeComponent();
            OdswiezWidok(null);
        }

        // ---------------- Przyciski ----------------

        private void buttonAdd_Click(object? sender, EventArgs e)
        {
            string klucz = textBoxKey.Text.Trim();
            string wartosc = textBoxValue.Text.Trim();
            if (klucz.Length == 0)
            {
                labelOperation.Text = "Wpisz klucz.";
                return;
            }

            // Stan przed dodaniem - do opisu operacji
            int rozmiarPrzed = tablica.Rozmiar;
            int indeks = tablica.IndeksKubelka(klucz);
            int dlugoscPrzed = tablica.DlugoscLancucha(indeks);

            bool nowy = tablica.Dodaj(klucz, wartosc);

            string opis;
            if (!nowy)
                opis = "Klucz „" + klucz + "” już istniał - zmieniono jego wartość na „" + wartosc + "”.";
            else if (dlugoscPrzed == 0)
                opis = "Dodano „" + klucz + "” = „" + wartosc + "” do pustego kubełka.";
            else
                opis = "Dodano „" + klucz + "” = „" + wartosc + "”. KOLIZJA: w kubełku były już "
                     + dlugoscPrzed + " element(y), nowy dopisano na koniec łańcucha.";

            // Indeks liczony dla rozmiaru sprzed ewentualnego powiększenia
            opis += Environment.NewLine + OpisHaszowania(klucz, indeks, rozmiarPrzed);

            if (tablica.OstatnioPowiekszono)
            {
                indeks = tablica.IndeksKubelka(klucz); // po powiększeniu indeks jest inny
                opis += Environment.NewLine + "α przekroczyło " + TablicaHaszujaca.MaksymalnyWspolczynnik
                      + ": tablica powiększona z " + tablica.RozmiarPrzedPowiekszeniem + " do " + tablica.Rozmiar
                      + " kubełków, wszystkie elementy przeniesione. Nowy indeks „" + klucz + "”: " + indeks + ".";
            }

            labelOperation.Text = opis;
            OdswiezWidok(indeks);
        }

        private void buttonSearch_Click(object? sender, EventArgs e)
        {
            string klucz = textBoxKey.Text.Trim();
            if (klucz.Length == 0)
            {
                labelOperation.Text = "Wpisz klucz.";
                return;
            }

            int indeks = tablica.IndeksKubelka(klucz);
            string? wartosc = tablica.Szukaj(klucz);

            string opis;
            if (wartosc != null)
            {
                opis = "Znaleziono: „" + klucz + "” = „" + wartosc + "”.";
                textBoxValue.Text = wartosc;
            }
            else
            {
                opis = "Nie znaleziono klucza „" + klucz + "”.";
            }

            labelOperation.Text = opis + Environment.NewLine + OpisHaszowania(klucz, indeks, tablica.Rozmiar);
            OdswiezWidok(indeks);
        }

        private void buttonRemove_Click(object? sender, EventArgs e)
        {
            string klucz = textBoxKey.Text.Trim();
            if (klucz.Length == 0)
            {
                labelOperation.Text = "Wpisz klucz.";
                return;
            }

            int indeks = tablica.IndeksKubelka(klucz);
            bool usunieto = tablica.Usun(klucz);

            string opis = usunieto
                ? "Usunięto „" + klucz + "” (węzeł wypięty z łańcucha)."
                : "Nie można usunąć: brak klucza „" + klucz + "”.";

            labelOperation.Text = opis + Environment.NewLine + OpisHaszowania(klucz, indeks, tablica.Rozmiar);
            OdswiezWidok(indeks);
        }

        private void buttonLoadFile_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog okno = new OpenFileDialog();
            okno.Filter = "Pliki tekstowe (*.txt)|*.txt";
            okno.Title = "Wybierz plik z parami klucz;wartość";

            // Okno wyboru pliku otwiera się w folderze z przykładami
            string folderPrzykladow = Path.Combine(AppContext.BaseDirectory, "Przyklady");
            if (Directory.Exists(folderPrzykladow))
                okno.InitialDirectory = folderPrzykladow;

            if (okno.ShowDialog() != DialogResult.OK)
                return;

            // Każdy wiersz pliku: klucz;wartość
            int dodane = 0;
            int pominiete = 0;
            int rozmiarPrzed = tablica.Rozmiar;

            foreach (string wiersz in File.ReadAllLines(okno.FileName, Encoding.UTF8))
            {
                string[] czesci = wiersz.Split(';');
                if (czesci.Length != 2 || czesci[0].Trim().Length == 0)
                {
                    pominiete++;
                    continue;
                }
                tablica.Dodaj(czesci[0].Trim(), czesci[1].Trim());
                dodane++;
            }

            string opis = "Wczytano plik " + Path.GetFileName(okno.FileName) + ": " + dodane + " par klucz-wartość";
            if (pominiete > 0)
                opis += " (pominięto wierszy: " + pominiete + ")";
            opis += ".";
            if (tablica.Rozmiar != rozmiarPrzed)
                opis += Environment.NewLine + "Podczas wczytywania tablica była powiększana: z "
                      + rozmiarPrzed + " do " + tablica.Rozmiar + " kubełków.";

            labelOperation.Text = opis;
            OdswiezWidok(null);
        }

        private void buttonClear_Click(object? sender, EventArgs e)
        {
            tablica.Wyczysc();
            labelOperation.Text = "Wyczyszczono słownik. Rozmiar tablicy: " + tablica.Rozmiar + " kubełków.";
            OdswiezWidok(null);
        }

        private void buttonChart_Click(object? sender, EventArgs e)
        {
            FormPomiar oknoPomiaru = new FormPomiar();
            oknoPomiaru.Show();
        }

        // ---------------- Opis i widok ----------------

        /// <summary>
        /// Tekst pokazujący, jak obliczono indeks kubełka, np.
        /// h(„kot”) = 193497299, indeks = 193497299 mod 11 = 6, porównań kluczy: 1
        /// </summary>
        private string OpisHaszowania(string klucz, int indeks, int rozmiar)
        {
            uint hash = TablicaHaszujaca.Haszuj(klucz);
            return "h(„" + klucz + "”) = " + hash + ",   indeks = " + hash + " mod " + rozmiar + " = " + indeks
                 + ",   porównań kluczy: " + tablica.LiczbaPorownan;
        }

        /// <summary>
        /// Odświeża listę kubełków i statystyki. Kubełek ostatniej operacji jest zaznaczony.
        /// </summary>
        private void OdswiezWidok(int? zaznaczonyKubelek)
        {
            int m = tablica.Rozmiar;
            int szerokosc = (m - 1).ToString().Length; // do wyrównania numerów kubełków

            listBoxBuckets.BeginUpdate();
            listBoxBuckets.Items.Clear();
            for (int i = 0; i < m; i++)
            {
                StringBuilder wiersz = new StringBuilder();
                wiersz.Append("[" + i.ToString().PadLeft(szerokosc) + "]  ");

                // Przechodzimy łańcuch kubełka od pierwszego węzła
                for (Wezel? w = tablica.PierwszyWKubelku(i); w != null; w = w.Nastepny)
                {
                    wiersz.Append(w.Klucz + " = " + w.Wartosc + "  →  ");
                }
                wiersz.Append("∅");

                listBoxBuckets.Items.Add(wiersz.ToString());
            }
            listBoxBuckets.EndUpdate();

            if (zaznaczonyKubelek != null)
            {
                listBoxBuckets.SelectedIndex = zaznaczonyKubelek.Value;
                listBoxBuckets.TopIndex = Math.Max(0, zaznaczonyKubelek.Value - 3);
            }

            labelStats.Text = "Elementów n = " + tablica.LiczbaElementow
                + "   |   kubełków m = " + m
                + "   |   α = n/m = " + tablica.WspolczynnikZapelnienia.ToString("0.00")
                + "   |   najdłuższy łańcuch: " + tablica.NajdluzszyLancuch()
                + "   |   puste kubełki: " + tablica.LiczbaPustychKubelkow()
                + "   |   kolizje: " + tablica.LiczbaKolizji();
        }
    }
}
