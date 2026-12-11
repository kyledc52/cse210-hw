using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        MapHandler maps = new MapHandler();

        maps.GenerateMapObject("Main", 15, 15, true);

        Map mainMap = maps.GetMap("Main");

        Console.CursorVisible = false;

        Console.Clear();
        DisplayMenu();
        Console.Clear();
        
        DateTime lastPlayerMoveTime = DateTime.MinValue;
        int playerMoveDelay = 125;

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                
                // Crate system
                if (key == ConsoleKey.E)
                {
                    mainMap.InteractWithPlayer();
                }

                else
                {
                    TimeSpan timeSinceLastMove = DateTime.Now - lastPlayerMoveTime;
                    if (timeSinceLastMove.TotalMilliseconds >= playerMoveDelay)
                    {
                        mainMap.SetPlayerInput(key);
                        mainMap.MovePlayer();
                        lastPlayerMoveTime = DateTime.Now;
                    }
                }
            }

            if (mainMap.HasEnteredGate())
            {
                Console.WriteLine("\nYou won!");
                break;
            }

            if (mainMap.PlayerHealthIsZero())
            {   Console.WriteLine("\nYou died!");
                break;
            }

            mainMap.MoveMonsterIfReady();

            Console.SetCursorPosition(0, 0);
            mainMap.Display();

            Thread.Sleep(16);
        }
    }

    // Displays start menu and prompts user if they want to play the game
    public static void DisplayMenu()
    {
        Console.WriteLine("Welcome to the Escape Game!");
        Thread.Sleep(4000);
        Console.WriteLine("The goal of the game is to avoid being seen and defeated by the monster that wildly roams around.");
        Console.WriteLine("Press E when you are near a crate or the gate. The crates look like the letter C.");
        Thread.Sleep(7000);
        Console.WriteLine("Your goal is to open all the crates and find the missing code in each of them.");
        Thread.Sleep(3000);
        Console.WriteLine("When you have collected the missing codes, go to the gate and enter the code to escape.");
        Thread.Sleep(3000);
        Console.WriteLine("Please make sure the console is fully open so the map has room to display.");
        Console.Write("Are you ready to play??? (Y or N): ");
        

        string input;

        while (true)
        {
            input = Console.ReadLine().Trim().ToUpper();

            if (input == "Y" || input == "N")
            {
                break;
            }

            Console.Write("Please enter Y or N: ");
        }

        if (input == "Y")
        {
            Console.WriteLine("Good luck!");
            Thread.Sleep(4000);
        }
        else
        {
            Console.WriteLine("Maybe next time!");
            Thread.Sleep(4000);
        }
    }
}