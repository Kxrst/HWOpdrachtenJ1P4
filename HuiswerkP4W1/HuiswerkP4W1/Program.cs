class Program
{
    static void Main(string[] args)
    {
        // Opdracht A
        // Maak methoden, die de som van een reeks getallen berekent en start met a en eindgetal n.
        int a = 1;
        int n = 4;
        Console.WriteLine("Resultaten Opdracht A:");
        Console.WriteLine("For Loop:\t" + somFor(a, n));
        Console.WriteLine("While Loop:\t" + somWhile(a, n));
        Console.WriteLine("Foreach Loop:\t" + somForEach(a, n));
        Console.WriteLine();

        // Opdracht B 
        // Maak een methode die het aantal cijfers telt in een string. Dit hebben we ook
        // in de behandeld.Doe dit zowel met een for, foreach als while lus.
        string b = "aw87d8a2893ya";
        Console.WriteLine("Resultaten Opdracht B:");
        Console.WriteLine("For Loop:\t" + aantalcijfersFor(b));
        Console.WriteLine("Foreach Loop:\t" + aantalcijfersForeach(b));
        Console.WriteLine("While Loop:\t" + aantalcijfersWhile(b));
        Console.WriteLine();

        // Opdracht C 
        // Maak een methode die het aantal cijfers telt in een string, maar die stopt als er 
        // ander karakter voorkomt dan een getal. Je mag nu geen return of break gebruiken!
        string c = "123456a789";
        Console.WriteLine("Resultaten Opdracht C:");
        Console.WriteLine("Foreach Loop:\t" + begincijfersForeach(c));
        Console.WriteLine("For Loop:\t" + begincijfersFor(c));
        Console.WriteLine("While Loop:\t" + begincijfersWhile(c));
        Console.WriteLine();

        // Opdracht D 
        // Maak een methode die tellen hoe vaak de letter ‘a’ voorkomt in een string, maar stopt als er een 
        // ander karakter voorkomt dan een letter. De methode geeft terug hoe vaak een ‘a‘ voorkomt.
        string d = "aaaabbbbb1aaa";
        Console.WriteLine("Resultaat Opdracht D: " + aantalA(d));
    }

    // Opdracht A
    static int somFor(int a, int n)
    {
        int som = 0;
        for (int i = a; i <= n; i++)
        {
            som += i;
        }
        return som;
    }

    static int somWhile(int a, int n)
    {
        int som = 0;
        int i = a;
        while (i <= n)
        {
            som += i;
            i++;
        }
        return som;
    }

    static int somForEach(int a, int n)
    {
        int som = 0;
        int[] getallen = new int[n - a + 1];
        for (int i = 0; i < getallen.Length; i++)
            getallen[i] = a + i;

        foreach (int getal in getallen)
            som += getal;

        return som;
    }

    // Opdracht B
    static int aantalcijfersForeach(string b)
    {
        int aantal = 0;
        foreach (char ch in b)
            if (char.IsDigit(ch)) aantal++;
        return aantal;
    }

    static int aantalcijfersFor(string b)
    {
        int aantal = 0;
        for (int i = 0; i < b.Length; i++)
            if (char.IsDigit(b[i])) aantal++;
        return aantal;
    }

    static int aantalcijfersWhile(string b)
    {
        int aantal = 0, i = 0;
        while (i < b.Length)
        {
            if (char.IsDigit(b[i])) aantal++;
            i++;
        }
        return aantal;
    }

    // Opdracht C
    static int begincijfersForeach(string c)
    {
        int aantal = 0;
        bool stoppen = false;
        foreach (char ch in c)
        {
            if (char.IsDigit(ch) && !stoppen) aantal++;
            else stoppen = true;
        }
        return aantal;
    }

    static int begincijfersFor(string z)
    {
        int aantal = 0;
        bool stoppen = false;
        for (int i = 0; i < z.Length; i++)
        {
            if (char.IsDigit(z[i]) && !stoppen) aantal++;
            else stoppen = true;
        }
        return aantal;
    }

    static int begincijfersWhile(string z)
    {
        int aantal = 0, i = 0;
        bool stoppen = false;
        while (i < z.Length)
        {
            if (char.IsDigit(z[i]) && !stoppen) aantal++;
            else stoppen = true;
            i++;
        }
        return aantal;
    }

    // Opdracht D
    static int aantalA(string l)
    {
        int aantal = 0;
        bool stoppen = false;
        for (int i = 0; i < l.Length; i++)
        {
            if (l[i] == 'a' && !stoppen) aantal++;
            else if (!char.IsLetter(l[i])) stoppen = true;
        }
        return aantal;
    }
}
