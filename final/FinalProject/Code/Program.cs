using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        MapHandler maps = new MapHandler();

        maps.GenerateMapObject("Main", 15, 15, true);
        // maps.GenerateMapObject("Side", 6, 6);

        Map mainMap = maps.GetMap("Main");
        // Map sideMap = maps.GetMap("Side");

        Console.CursorVisible = false;
        Console.Clear();

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                
                // Crate system
                if (key == ConsoleKey.E)
                {
                    mainMap.InteractWithCrate();
                }

                mainMap.SetPlayerInput(key);
                mainMap.MovePlayer();
            }
            mainMap.MoveMonsterIfReady();

            Console.SetCursorPosition(0, 0);
            mainMap.Display();

            Thread.Sleep(16);
        }
    }
}