using System.Diagnostics;

namespace HaszSlownik
{
    /// <summary>
    /// Okno pomiaru: dla rosnącej liczby elementów n mierzy średni czas i średnią liczbę porównań
    /// przy wyszukiwaniu klucza. Porównuje dwie tablice:
    ///  - z powiększaniem (α ≤ 0,75): łańcuchy są krótkie, czas prawie stały - O(1),
    ///  - o stałym rozmiarze m: α = n/m rośnie, łańcuchy się wydłużają, czas rośnie liniowo - O(n).
    /// </summary>
    public partial class FormPomiar : Form
    {
        // Liczby elementów, dla których wykonujemy pomiar: 2000, 4000, ..., 20000
        private static readonly int[] LiczbyElementow = { 2000, 4000, 6000, 8000, 10000, 12000, 14000, 16000, 18000, 20000 };

        public FormPomiar()
        {
            InitializeComponent();
        }

        private void buttonMeasure_Click(object? sender, EventArgs e)
        {
            int stalyRozmiar = (int)numericUpDownFixedSize.Value;
            int powtorzenia = (int)numericUpDownRepetitions.Value;

            int ilePomiarow = LiczbyElementow.Length;
            double[] n = new double[ilePomiarow];
            double[] czasZPowiekszaniem = new double[ilePomiarow];
            double[] porownaniaZPowiekszaniem = new double[ilePomiarow];
            double[] czasStaleM = new double[ilePomiarow];
            double[] porownaniaStaleM = new double[ilePomiarow];

            dataGridViewResults.Rows.Clear();
            buttonMeasure.Enabled = false;
            Cursor = Cursors.WaitCursor;
            labelInfo.Text = "Trwa pomiar...";
            labelInfo.Refresh();

            for (int k = 0; k < ilePomiarow; k++)
            {
                List<string> klucze = LosoweKlucze(LiczbyElementow[k]);

                // Tablica z automatycznym powiększaniem (tak jak w oknie głównym)
                TablicaHaszujaca zPowiekszaniem = new TablicaHaszujaca();
                // Tablica o stałym rozmiarze, bez powiększania - dla porównania
                TablicaHaszujaca staleM = new TablicaHaszujaca(stalyRozmiar, automatycznePowiekszanie: false);

                foreach (string klucz in klucze)
                {
                    zPowiekszaniem.Dodaj(klucz, "x");
                    staleM.Dodaj(klucz, "x");
                }

                n[k] = klucze.Count;
                ZmierzWyszukiwanie(zPowiekszaniem, klucze, powtorzenia, out czasZPowiekszaniem[k], out porownaniaZPowiekszaniem[k]);
                ZmierzWyszukiwanie(staleM, klucze, powtorzenia, out czasStaleM[k], out porownaniaStaleM[k]);

                dataGridViewResults.Rows.Add(
                    klucze.Count.ToString("N0"),
                    zPowiekszaniem.Rozmiar.ToString("N0"),
                    zPowiekszaniem.WspolczynnikZapelnienia.ToString("0.00"),
                    czasZPowiekszaniem[k].ToString("0.000"),
                    porownaniaZPowiekszaniem[k].ToString("0.00"),
                    staleM.WspolczynnikZapelnienia.ToString("0.00"),
                    czasStaleM[k].ToString("0.000"),
                    porownaniaStaleM[k].ToString("0.00"));
            }

            chartTime.WyczyscSerie();
            chartTime.DodajSerie("z powiększaniem (α ≤ 0,75)", Color.SteelBlue, n, czasZPowiekszaniem);
            chartTime.DodajSerie("stałe m = " + stalyRozmiar, Color.DarkOrange, n, czasStaleM);

            chartComparisons.WyczyscSerie();
            chartComparisons.DodajSerie("z powiększaniem (α ≤ 0,75)", Color.SteelBlue, n, porownaniaZPowiekszaniem);
            chartComparisons.DodajSerie("stałe m = " + stalyRozmiar, Color.DarkOrange, n, porownaniaStaleM);

            Cursor = Cursors.Default;
            buttonMeasure.Enabled = true;
            labelInfo.Text = "Gotowe. Każdy klucz wyszukano " + powtorzenia + " razy.";
        }

        /// <summary>
        /// Wyszukuje każdy klucz z listy (kilka powtórzeń) i liczy:
        ///  - średni czas jednego wyszukiwania w mikrosekundach,
        ///  - średnią liczbę porównań kluczy na jedno wyszukiwanie.
        /// </summary>
        private static void ZmierzWyszukiwanie(TablicaHaszujaca tablica, List<string> klucze, int powtorzenia,
                                               out double sredniCzasUs, out double sredniePorownania)
        {
            // Liczba porównań nie zależy od komputera - wystarczy jedno przejście
            long sumaPorownan = 0;
            foreach (string klucz in klucze)
            {
                tablica.Szukaj(klucz);
                sumaPorownan += tablica.LiczbaPorownan;
            }
            sredniePorownania = (double)sumaPorownan / klucze.Count;

            // Czas: kilka powtórzeń, żeby pomiar był dokładniejszy
            Stopwatch stoper = Stopwatch.StartNew();
            for (int r = 0; r < powtorzenia; r++)
            {
                foreach (string klucz in klucze)
                    tablica.Szukaj(klucz);
            }
            stoper.Stop();

            sredniCzasUs = stoper.Elapsed.TotalMilliseconds * 1000 / ((double)klucze.Count * powtorzenia);
        }

        /// <summary>
        /// Losowe, różne klucze z 8 małych liter. Stałe ziarno losowania,
        /// więc każdy pomiar używa tych samych danych.
        /// </summary>
        private static List<string> LosoweKlucze(int ile)
        {
            Random losowanie = new Random(2026);
            HashSet<string> unikalne = new HashSet<string>();
            List<string> klucze = new List<string>();

            while (klucze.Count < ile)
            {
                char[] litery = new char[8];
                for (int i = 0; i < litery.Length; i++)
                    litery[i] = (char)('a' + losowanie.Next(26));

                string klucz = new string(litery);
                if (unikalne.Add(klucz))
                    klucze.Add(klucz);
            }
            return klucze;
        }
    }
}
