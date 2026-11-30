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
        char[,] map = Create(15, 8);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        map[5, 9] = '$';
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        if ((y >= 0 && y < map.GetLength(0)) && (x >= 0 && x < map.GetLength(1)))
        {
            return true;
        }
        // V TODO: sprawdź cztery granice przed odczytem map[y, x].
        return false;
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        if (!IsInside(map, x, y))
        {
            return false;
        }
        // V TODO: pole jest dostępne, gdy leży na mapie i nie jest ścianą.
        return map[y, x] != '#';
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        if (map == null)
        {
            return 0;
        }

        int count = 0;
        int rozmiaY = map.GetLength(0);
        int rozmiaX = map.GetLength(1);
        int sciany = 0;
        int podloga = 0;
        int skarby = 0;
        int wyjscieX = -1;
        int wyjscieY = -1;

        for (int y = 0; y < rozmiaY; y++)
        {
            for (int x = 0; x < rozmiaX; x++)
            {
                if (map[y, x] == symbol)
                {
                    count++;
                }

                if (map[y, x] == '#')
                {
                    sciany++;
                }

                if (map[y, x] == '.')
                {
                    podloga++;
                }

                if (map[y, x] == '$')
                {
                    skarby++;
                }

                if (map[y, x] == '>')
                {
                    wyjscieX = x;
                    wyjscieY = y;
                }
            }
        }
        return count;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        // V TODO: zwróć współrzędne pierwszego wystąpienia.
        foundX = -1;
        foundY = -1;
        
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == symbol)
                {
                    foundX = x;
                    foundY = y;
                    return true;
                }
            }
        }
        return false;
    }
}
