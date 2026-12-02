using System;

namespace TicTacToe
{
    class Program
    {
        static char[,] board = new char[3, 3];
        static char currentPlayer = 'X';
        static int movesCount = 0;
        static bool isGameActive = true;

        static void Main(string[] args)
        {
            bool wantToPlay = true;
            while (wantToPlay)
            {
                InitializeBoard();
                isGameActive = true;
                currentPlayer = 'X';
                movesCount = 0;

                Console.WriteLine("Добро пожаловать в игру Крестики-нолики!");

                while (isGameActive)
                {
                    DisplayBoard();
                    Console.WriteLine($"Ход игрока {currentPlayer}.");

                    GetValidMove(out int row, out int col);

                    board[row, col] = currentPlayer;
                    movesCount++;

                    if (CheckWin())
                    {
                        DisplayBoard();
                        Console.WriteLine($"Поздравляем! Игрок {currentPlayer} победил!");
                        isGameActive = false;
                    }
                    else if (CheckDraw())
                    {
                        DisplayBoard();
                        Console.WriteLine("Ничья! Все клетки заполнены.");
                        isGameActive = false;
                    }
                    else
                    {
                        currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                    }
                }

                Console.WriteLine("Хотите сыграть еще раз? (да/нет)");
                string answer = Console.ReadLine()?.Trim().ToLower();
                wantToPlay = (answer == "да" || answer == "y" || answer == "yes");
            }
            Console.WriteLine("Спасибо за игру!");
        }

        static void InitializeBoard()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    board[i, j] = ' ';
        }

        static void DisplayBoard()
        {
            Console.Clear();
            Console.WriteLine("  1 2 3");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{i + 1} ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j]);
                    if (j < 2) Console.Write("|");
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("  -----");
            }
        }

        static void GetValidMove(out int row, out int col)
        {
            while (true)
            {
                Console.WriteLine("Введите строку и столбец через пробел (например: 1 2):");
                string[] input = Console.ReadLine().Split(' ');

                if (input.Length == 2 && int.TryParse(input[0], out row) && int.TryParse(input[1], out col))
                {
                    row--; col--;
                    if (row >= 0 && row < 3 && col >= 0 && col < 3)
                    {
                        if (board[row, col] == ' ')
                            return;
                        else
                            Console.WriteLine("Эта клетка уже занята!");
                    }
                    else
                    {
                        Console.WriteLine("Координаты должны быть от 1 до 3.");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный формат ввода. Введите два числа через пробел.");
                }
            }
        }

        static bool CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != ' ' && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2]) return true;
                if (board[0, i] != ' ' && board[0, i] == board[1, i] && board[1, i] == board[2, i]) return true;
            }

            if (board[0, 0] != ' ' && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2]) return true;
            if (board[0, 2] != ' ' && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0]) return true;

            return false;
        }

        static bool CheckDraw()
        {
            return movesCount == 9;
        }
    }
}
