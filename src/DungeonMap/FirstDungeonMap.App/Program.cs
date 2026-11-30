using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        // V TODO: wyświetl mapę wierszami za pomocą dwóch pętli.
        for (int j = 0; j < map.GetLength(0); j++)
        {
            for (int i = 0; i < map.GetLength(1); i++)
            {
                Console.Write(map[j, i]);
            }
            Console.WriteLine();
        }
        
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
    }

    private static void Task2()
    {
        const int width = 8;
        const int height = 5;
        char[,] map = new char[height, width];
        // V TODO: wypełnij krawędzie '#', a wnętrze '.'.
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (i == 0 || j == 0 || i == height - 1 || j == width - 1)
                {
                    map[i, j] = '#';
                    Console.Write(map[i, j]);
                }
                else
                {
                    map[i, j] = '.';
                    Console.Write(map[i, j]);
                }
            }
            Console.WriteLine();
        }
        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 10);
        map[1, 10] = '>';
        map[8, 4] = '$';
        map[8, 5] = '#';
        map[8, 6] = '#';
        // V TODO: dodaj wyjście, skarb i przeszkody.
        MapRenderer.Print(map);
    }

    private static void Task4()
    {
        int playerX = 1;
        int playerY = 10;
        char[,] map = DungeonMap.CreateSample();
        if (map[playerX, playerY] == '.')
        {
            map[playerX,playerY] = '@';
        }
        
        // V TODO: wyświetl '@' jako nakładkę, nie zapisując go do mapy.
        MapRenderer.Print(map, PlayerX, PlayerY);
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 }, { 20, 3 }, { 10, 5 } };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);

        int width = map.GetLength(1);
        int height = map.GetLength(0);

        int walls = DungeonMap.CountSymbol(map, '#');
        int floors = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');

        bool foundExit = DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY);
        bool foundBang = DungeonMap.TryFindSymbol(map, '!', out int bangX, out int bangY);

        Console.WriteLine($"Rozmiar: {width} × {height}");
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floors}");
        Console.WriteLine($"Skarby: {treasures}");
        Console.WriteLine(foundExit ? $"Wyjście: x={exitX}, y={exitY}" : "Wyjście: brak"); ;
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateSample();
        // V TODO: zaprojektuj własną mapę projektu.
        MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();
        int width = map.GetLength(1);
        int height = map.GetLength(0);

        int walls = DungeonMap.CountSymbol(map, '#');
        int floors = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');

        bool foundExit = DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY);
        bool foundBang = DungeonMap.TryFindSymbol(map, '!', out int bangX, out int bangY);

        Console.WriteLine($"Rozmiar: {width} X {height} ({width * height} pól)");
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floors}");
        Console.WriteLine($"Skarby: {treasures}");
        Console.WriteLine(foundExit ? $"Wyjście: x={exitX}, y={exitY}" : "Wyjście: brak"); ;
    }
}
