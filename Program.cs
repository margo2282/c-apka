internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Podaj pesel: ");

        string pesel = Console.ReadLine();

        Console.WriteLine(sprawdzplec(pesel[9]));
        Console.WriteLine(sumakontrolna(pesel));
    }

    static string sprawdzplec(int liczba)
    {
        if (liczba % 2 == 0)
        {
            return "Pesel Kobiety";
        }
        else
        {
            return "Pesel Mezczyzny";
        }
    }

    static string sumakontrolna(string pesel)
    {
        int[] wagi = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int S = 0;

        for (int i = 0; i < 10; i++)
        {
            S += int.Parse(pesel[i].ToString()) * wagi[i];
        }

        int M = S % 10;
        int R;

        if (M != 0)
        {
            R = 10 - M;
        }
        else
        {
            R = 0;
        }

        if (R == int.Parse(pesel[10].ToString()))
        {
            return "Suma kontrolna poprawna";
        }
        else
        {
            return "Suma kontrolna niepoprawna";
        }
    }
}