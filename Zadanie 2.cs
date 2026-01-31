using System;

public static class Program
{
    public static void Main()
    {
        var drzewo = new DrzewoBST();

        int[] dane = { 10, 5, 15, 12, 5, 7, 3, 20, 10 };

        for (int i = 0; i < dane.Length; i++)
        {
            int klucz = dane[i];
            bool dodano = drzewo.Dodaj(klucz);
            Console.WriteLine($"{klucz} -> {(dodano ? "dodano" : "duplikat")}");
        }
    }
}

public sealed class DrzewoBST
{
    private Wezel korzen;

    public bool Dodaj(int klucz)
    {
        if (korzen == null)
        {
            korzen = new Wezel(klucz, null);
            return true;
        }

        Wezel biezacy = korzen;
        Wezel rodzic = null;

        while (biezacy != null)
        {
            rodzic = biezacy;

            if (klucz == biezacy.Klucz)
                return false;

            biezacy = (klucz < biezacy.Klucz) ? biezacy.Lewy : biezacy.Prawy;
        }

        Wezel nowy = new Wezel(klucz, rodzic);

        if (klucz < rodzic.Klucz)
            rodzic.Lewy = nowy;
        else
            rodzic.Prawy = nowy;

        return true;
    }

    private sealed class Wezel
    {
        public int Klucz;
        public Wezel Rodzic;
        public Wezel Lewy;
        public Wezel Prawy;

        public Wezel(int klucz, Wezel rodzic)
        {
            Klucz = klucz;
            Rodzic = rodzic;
        }
    }
}