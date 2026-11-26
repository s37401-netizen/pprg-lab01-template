namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        char[,] map = new char[height, width];
        if (width >= 3 && height >= 3)
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (i == 0 || j == 0 || i == height - 1 || j == width - 1)
                    {
                        map[i, j] = '#';
                    }
                    else
                    {
                        map[i, j] = '.';
                    }
                }
            }
            return map;
        }
        
        // V TODO: zbuduj podłogę i ściany na krawędziach.
        return map;
    }

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        if ((x >= 0 && x < map.GetLength(0)) && (y >= 0 && y < map.GetLength(1)))
        {
            return true;
        }
        // V TODO: sprawdź cztery granice przed odczytem map[y, x].
        return false;
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        if (map[x, y] != '#')
        {
            return true;
        }
        // TODO: pole jest dostępne, gdy leży na mapie i nie jest ścianą.
        return false;
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        int rozmiaX = map.GetLength(0);
        int rozmiaY = map.GetLength(1);
        int sciany = 0;
        int podloga = 0;
        int skarby = 0;
        int wyjscieX = -1;
        int wyjscieY = -1;
        for (int i = 0; i < map.GetLength(0);i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] == '#')
                {
                    sciany++;
                }

                if (map[i, j] == '.')
                {
                    podloga++;
                }

                if (map[i, j] == '$')
                {
                    skarby++;
                }

                if (map[i, j] == '>')
                {
                    wyjscieX = j;
                    wyjscieY = i;
                }
            }
        }
        Console.WriteLine($"Rozmiar: {rozmiaY} * {rozmiaX}");
        Console.WriteLine($"Ściany: {sciany}");
        Console.WriteLine($"Podloga: {podloga}");
        Console.WriteLine($"Skarby: {skarby}");
        Console.WriteLine($"Wyjście: x={wyjscieX}, y={wyjscieY}");
        // V TODO: policz wystąpienia symbolu na całej mapie.
        return 0;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        // TODO: zwróć współrzędne pierwszego wystąpienia.
        foundX = -1;
        foundY = -1;
        return false;
    }
}
