using System;
using System.Collections.Generic;

class program
{
    static void Main()
    {
        // Tests voor Opdracht A
        string testvoorbeeld = "{[()()]}";
        Console.WriteLine($"Haakjes '{testvoorbeeld}': {Haakjes(testvoorbeeld)}");
        string foutVoorbeeld = "([)]";
        Console.WriteLine($"Haakjes '{foutVoorbeeld}': {Haakjes(foutVoorbeeld)}");

        // Tests voor Opdracht B
        string palindroomVoorbeeld = "Race car"; // Met spatie en hoofdletter om logica te testen
        Console.WriteLine($"Palindroom '{palindroomVoorbeeld}': {Palindroom(palindroomVoorbeeld)}");
        string palindroomVoorbeeld2 = "hello";
        Console.WriteLine($"Palindroom '{palindroomVoorbeeld2}': {Palindroom(palindroomVoorbeeld2)}");

        // Tests voor Opdracht C
        // Let op: volgens opdracht met spaties, maar jouw inputstring in main was zonder. Beide werken nu.
        string RPNVoorbeeld = "3 2 5 * +";
        try
        {
            Console.WriteLine($"RPN '{RPNVoorbeeld}': {ReversedPolishNotation(RPNVoorbeeld)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    //opdracht A
    static bool Haakjes(string input)
    {
        Stack<char> stack = new Stack<char>();

        // Key = sluit, Value = open. Dit maakt opzoeken makkelijk.
        Dictionary<char, char> parenPairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char c in input)
        {
            // Check voor open haakjes
            if (parenPairs.ContainsValue(c))
            {
                stack.Push(c);
            }
            // Check voor sluit haakjes
            else if (parenPairs.ContainsKey(c))
            {
                // Als stack leeg is, hebben we een sluit zonder open -> fout
                if (stack.Count == 0)
                {
                    return false;
                }

                // Haal laatste open haakje op
                char open = stack.Pop();

                // Check of het bijbehorende open haakje matcht met wat we verwachten
                if (open != parenPairs[c])
                {
                    return false;
                }
            }
            // Overige karakters negeren we
        }

        // Als stack leeg is, is alles netjes afgesloten
        return stack.Count == 0;
    }

    //opdracht B
    static bool Palindroom(string input)
    {
        Stack<char> stack = new Stack<char>();
        Queue<char> queue = new Queue<char>();

        foreach (char c in input)
        {
            // Opdracht: leestekens negeren. We kijken alleen naar letters/cijfers.
            // Ook maken we er kleine letters van (Racecar = palindroom).
            if (char.IsLetterOrDigit(c))
            {
                char cleanChar = char.ToLower(c);
                stack.Push(cleanChar);
                queue.Enqueue(cleanChar);
            }
        }

        while (stack.Count > 0)
        {
            // Stack = LIFO, Queue = FIFO. Ze moeten gelijk zijn voor een palindroom.
            if (stack.Pop() != queue.Dequeue())
            {
                return false;
            }
        }

        return true;
    }

    //opdracht C
    static int ReversedPolishNotation(string input)
    {
        Stack<int> stack = new Stack<int>();

        foreach (char c in input)
        {
            // Belangrijk: spaties negeren (volgens opdracht staan die tussen tokens)
            if (c == ' ') continue;

            if (char.IsDigit(c))
            {
                // Char naar int omzetten ('5' - '0' = 5)
                stack.Push(c - '0');
            }
            else if (c == '+' || c == '-' || c == '*' || c == '/')
            {
                if (stack.Count < 2)
                {
                    throw new InvalidOperationException("Niet genoeg getallen op de stack voor operatie.");
                }

                // Let op de volgorde bij stack: eerst pop is de tweede operand!
                int operand2 = stack.Pop();
                int operand1 = stack.Pop();
                int result = 0;

                switch (c)
                {
                    case '+': result = operand1 + operand2; break;
                    case '-': result = operand1 - operand2; break;
                    case '*': result = operand1 * operand2; break;
                    case '/':
                        if (operand2 == 0) throw new DivideByZeroException("Kan niet delen door nul.");
                        result = operand1 / operand2;
                        break;
                }

                stack.Push(result);
            }
            else
            {
                throw new InvalidOperationException($"Ongeldig karakter '{c}' in input.");
            }
        }

        if (stack.Count != 1)
        {
            throw new InvalidOperationException("Ongeldige RPN expressie (te veel items over).");
        }

        return stack.Pop();
    }
}