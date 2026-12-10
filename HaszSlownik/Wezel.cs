namespace HaszSlownik
{
    /// <summary>
    /// Element listy jednokierunkowej (łańcucha) w jednym kubełku tablicy haszującej.
    /// Przechowuje parę klucz-wartość i wskaźnik na następny element łańcucha.
    /// </summary>
    internal class Wezel
    {
        public string Klucz { get; }
        public string Wartosc { get; set; }

        // Następny element w tym samym kubełku (null = koniec łańcucha)
        public Wezel? Nastepny { get; set; }

        public Wezel(string klucz, string wartosc)
        {
            Klucz = klucz;
            Wartosc = wartosc;
            Nastepny = null;
        }
    }
}
