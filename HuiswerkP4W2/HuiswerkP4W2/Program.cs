char[,] board = new char[3, 3] {
    { ' ', ' ', ' ' },
    { ' ', ' ', ' ' },
    { ' ', ' ', ' ' }
};

Console.WriteLine("We gaan Boter, Kaas en Eieren spelen!");
Console.WriteLine("Speler 1 is X en Speler 2 is O.");
Console.WriteLine();
Console.WriteLine("Geef het vakje dat je wilt veroveren in het formaat: 'rij,kolom'");
Console.WriteLine("Let op: gebruik nummers van 1 t/m 3.");
Console.WriteLine("Voorbeeld:\t'1,2'");
Console.WriteLine("Druk op een toets om te beginnen!");
Console.ReadKey();



bool isPlayer1Turn = true;

while (true)
{
    Console.Clear();
    Console.WriteLine("We gaan beginnen! Hieronder zie je het speelveld:");
    PrintBoard(board);
    Console.WriteLine($"Beurt van Speler {(isPlayer1Turn ? 1 : 2)}. Voer je zet in:");

    string input = Console.ReadLine();
    if (string.IsNullOrEmpty(input) || !TryParseMove(input, out int row, out int col) || !IsValidMove(board, row, col))
    {
        Console.WriteLine("Ongeldige invoer, probeer opnieuw.");
        continue;
    }

    board[row, col] = isPlayer1Turn ? 'X' : 'O';

    if (CheckWin(board, isPlayer1Turn ? 'X' : 'O'))
    {
        PrintBoard(board);
        Console.WriteLine($"Speler {(isPlayer1Turn ? 1 : 2)} heeft gewonnen!");
        break;
    }

    if (IsBoardFull(board))
    {
        PrintBoard(board);
        Console.WriteLine("Het is gelijkspel!");
        break;
    }

    isPlayer1Turn = !isPlayer1Turn;
}

void PrintBoard(char[,] board)
{
    Console.Clear();
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            Console.Write(board[i, j]);
            if (j < 2) Console.Write("|");
        }
        Console.WriteLine();
        if (i < 2) Console.WriteLine("-----");
    }
}

bool TryParseMove(string input, out int row, out int col)
{
    row = -1;
    col = -1;
    var parts = input.Split(',');
    if (parts.Length != 2) return false;

    if (int.TryParse(parts[0], out row) && int.TryParse(parts[1], out col))
    {
        // Corrigeer invoer (1–3 wordt 0–2)
        row -= 1;
        col -= 1;

        return row >= 0 && row < 3 && col >= 0 && col < 3;
    }
    return false;
}

bool IsValidMove(char[,] board, int row, int col)
{
    return board[row, col] == ' ';
}

bool CheckWin(char[,] board, char player)
{
    for (int i = 0; i < 3; i++)
    {
        if ((board[i, 0] == player && board[i, 1] == player && board[i, 2] == player) ||
            (board[0, i] == player && board[1, i] == player && board[2, i] == player))
        {
            return true;
        }
    }
    if ((board[0, 0] == player && board[1, 1] == player && board[2, 2] == player) ||
        (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player))
    {
        return true;
    }

    return false;
}

bool IsBoardFull(char[,] board)
{
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            if (board[i, j] == ' ')
            {
                return false;
            }
        }
    }
    return true;
}
