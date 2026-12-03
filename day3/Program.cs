using System.Diagnostics;

var map = File.ReadAllLines("../inputs/3.txt")
    .Select(line => line.Select(character => character == '#').ToArray())
    .ToArray();

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = CountArtificialForests(map, includeRotations: false);
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = CountArtificialForests(map, includeRotations: true);
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static int CountArtificialForests(bool[][] map, bool includeRotations)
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

            squaresCount += GetNumberOfAlignedSquaresStartingAtPoint(x, y, map);

            if (includeRotations) squaresCount += GetNumberOfWonkySquaresDescendingFromPoint(x, y, map);
        }
    }

    return squaresCount;
}

static int GetNumberOfAlignedSquaresStartingAtPoint(int x, int y, bool[][] map)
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

static int GetNumberOfWonkySquaresDescendingFromPoint(int x, int y, bool[][] map)
{
    var height = map.Length;
    var combinedDistanceToCheck = height - y - 1; // idk, probably not unreasonable
    var result = 0;

    for (var sideLength = 2; sideLength <= combinedDistanceToCheck; sideLength++)
    {
        result += GetNumberOfWonkySquaresOfSideLengthDescendingFromPoint(x, y, sideLength, map);
    }

    return result;
}

static int GetNumberOfWonkySquaresOfSideLengthDescendingFromPoint(int x, int y, int sideLength, bool[][] map)
{
    var result = 0;

    for (var increment1 = 1; increment1 <= sideLength / 2; increment1++)
    {
        var increment2 = sideLength - increment1;

        result += CountWonkySquaresOfSpecificIncrements(x, y, increment1, increment2, map);
    }

    return result;
}

// Imagining increment1 as <= increment2 but it doesn't matter
static int CountWonkySquaresOfSpecificIncrements(int x, int y, int increment1, int increment2, bool[][] map)
{
    bool rightFacingSquare = false;
    bool leftFacingSquare = false;
    var result = 0;

    try
    {
        rightFacingSquare = map[y + increment1][x + increment2] &&
        map[y + increment2][x - increment1] &&
        map[y + increment1 + increment2][x + increment2 - increment1];

        if (rightFacingSquare) result++;
    }
    catch (IndexOutOfRangeException)
    {

    }

    if (increment1 == increment2) return result; // Don't double count diamond shapes

    try
    {
        leftFacingSquare = map[y + increment1][x - increment2] &&
        map[y + increment2][x + increment1] &&
        map[y + increment1 + increment2][x - increment2 + increment1];

        if (leftFacingSquare) result++;
    }
    catch (IndexOutOfRangeException)
    {

    }

    return result;
}