using System.Diagnostics;

var map = File.ReadAllLines("../inputs/3.txt")
    .Select(line => line.Select(character => character == '#').ToArray())
    .ToArray();

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = CountArtificialForests(map);
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static int CountArtificialForests(bool[][] map)
{
    var height = map.Length;
    var width = map[0].Length;
    var squaresCount = 0;

    for (int y = 0; y < height - 1; y++)
    {
        for (int x = 0; x < width - 1; x++)
        {
            var isTree = map[y][x];
            if (!isTree) continue;

            squaresCount += GetNumberOfSquaresStartingAtPoint(x, y, map);
        }
    }
    return squaresCount;
}

static int GetNumberOfSquaresStartingAtPoint(int x, int y, bool[][] map)
{
    var height = map.Length;
    var width = map[0].Length;
    var remainingXDistance = width - x - 1;
    var remainingYDistance = height - y - 1;
    var maxSizeSquareToCheck = Math.Min(remainingXDistance, remainingYDistance);

    return Enumerable.Range(1, maxSizeSquareToCheck).Count(size => IsPositionTopLeftCornerOfSquare(x, y, size, map));
}

static bool IsPositionTopLeftCornerOfSquare(int x, int y, int size, bool[][] map)
    => map[y + size][x] && map[y][x + size] && map[y + size][x + size];