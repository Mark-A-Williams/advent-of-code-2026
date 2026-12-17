using System.Diagnostics;

var input = File.ReadAllLines("../inputs/6.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = GetFullMapFromInput(input).FindCentralLightId();
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = Part2(input);
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static LightMap GetFullMapFromInput(IEnumerable<string> input)
{
    Dictionary<int, HashSet<int>> mapping = [];

    foreach (var line in input)
    {
        var split = line.Split('-');
        var origin = int.Parse(split[0]);
        var destinations = split[1].Split(',').Select(int.Parse);

        if (!mapping.ContainsKey(origin)) mapping.Add(origin, []);

        foreach (var destination in destinations)
        {
            if (!mapping.ContainsKey(destination)) mapping.Add(destination, []);

            mapping[origin].Add(destination);
            mapping[destination].Add(origin);
        }
    }

    return new(mapping);
}

(int X, int Y) Part2(IEnumerable<string> input)
{
    // Convert the dictionary into a matrix/2dArray by starting at a corner (one of the 4 dictionary entries with only 2 connections)
    // and traversing the array. So for (1,0) we take one of the two connected to (0,0) arbitrarily, then for (2,0) we take whichever of the
    // remaining connections of (1,0) has fewer than 4 neighbours. This carries on until we reach another corner (N,0) at which point we move
    // on to (0,1). Here we take the other light which was connected to (0,0). For (1,1), and indeed (x,y) we are then looking for the only entry
    // in the dictionary other than (x-1, y-1) which is connected to both (x-1, y) and (x, y-1). This continues until we reach a light with fewer
    // than 4 connections, at which point we start a new row, and continue until the matrix is full.
    // Note: could actually stop once 1,2,3,2026 are all placed.
    var map = GetFullMapFromInput(input);
    var matrix = map.GetAsMatrix();

    // Once we have the matrix, find the coords of 1, 2, and 3. Then do some maths to work out where 2026 is.
    var coord1 = GetCoordsOfLightById(matrix, 1);
    var coord2 = GetCoordsOfLightById(matrix, 2);
    var coord3 = GetCoordsOfLightById(matrix, 3);
    var coord2026 = GetCoordsOfLightById(matrix, 2026);

    // It is meant to be lower, so if it's higher, flip them all (anchoring by coord1)
    if (coord2.X > coord1.X)
    {
        coord2.X = coord1.X - (coord2.X - coord1.X);
        coord3.X = coord1.X - (coord3.X - coord1.X);
        coord2026.X = coord1.X - (coord2026.X - coord1.X);
    }

    // It is meant to be higher, so if it's lower, flip them all (anchoring by coord1)
    if (coord2.Y < coord1.Y)
    {
        coord2.Y = coord1.Y + (coord1.Y - coord2.Y);
        coord3.Y = coord1.Y + (coord1.Y - coord3.Y);
        coord2026.Y = coord1.Y + (coord1.Y - coord2026.Y);
    }

    var xDiffFromExpected = coord1.X - 47;
    var yDiffFromExpected = coord1.Y - 30;

    coord2026.X -= xDiffFromExpected;
    coord2026.Y -= yDiffFromExpected;

    return coord2026;
}

(int X, int Y) GetCoordsOfLightById(List<List<KeyValuePair<int, HashSet<int>>>> matrix, int id)
{
    var y = matrix.FindIndex(o => o.Any(light => light.Key == id));
    var x = matrix[y].FindIndex(o => o.Key == id);
    return (x, y);
}

public class LightMap(Dictionary<int, HashSet<int>> value)
{
    private readonly Dictionary<int, HashSet<int>> _value = value;

    public ICollection<int> LightIds => _value.Keys;

    public HashSet<int> GetIdsOfLightsOnEdge()
        => [.. _value.Where(o => o.Value.Count != 4).Select(o => o.Key)];

    /// <summary>
    /// Mutates this light map to remove the edge lights and all references to them.
    /// </summary>
    public LightMap TrimEdgeLights()
    {
        var edgeLights = GetIdsOfLightsOnEdge();

        var newValue = _value
            .Where(o => !edgeLights.Contains(o.Key))
            .ToDictionary(
                o => o.Key,
                o => o.Value.Where(v => !edgeLights.Contains(v)).ToHashSet());

        return new LightMap(newValue);
    }

    public int FindCentralLightId()
    {
        var map = new LightMap(_value);

        while (true)
        {
            if (map.LightIds.Count == 1) return map.LightIds.Single();

            map = map.TrimEdgeLights();
        }
    }

    public List<List<KeyValuePair<int, HashSet<int>>>> GetAsMatrix()
    {
        var sideLength = Convert.ToInt32(Math.Sqrt(LightIds.Count));
        var matrix = Enumerable.Range(0, sideLength)
            .Select(_ => Enumerable.Range(0, sideLength).Select(_ => new KeyValuePair<int, HashSet<int>>(0, [])).ToList())
            .ToList();

        var arbitraryStartCorner = _value.First(o => o.Value.Count == 2);

        matrix[0][0] = arbitraryStartCorner;
        matrix[0][1] = _value.Single(o => o.Key == arbitraryStartCorner.Value.First());

        // Rest of the top row
        for (int i = 2; i < sideLength; i++)
        {
            var connectionsToPrevious = matrix[0][i - 1].Value;

            // Exclude the one that we've already added (2 to the left) and below, by minimising count of neightbours (this is top row)
            var nextOnRight = connectionsToPrevious
                .Where(o => o != matrix[0][i - 2].Key)
                .MinBy(o => _value[o].Count);

            matrix[0][i] = _value.Single(o => o.Key == nextOnRight);
        }

        // Loop over remaining rows
        for (int y = 1; y < sideLength; y++)
        {
            int firstEntryId;

            if (y == 1) firstEntryId = matrix[0][0].Value.Single(o => o != matrix[0][1].Key);
            else
            {
                firstEntryId = matrix[y - 1][0].Value
                    .Where(o => o != matrix[y - 2][0].Key)
                    .Single(o => o != matrix[y - 1][1].Key);
            }

            matrix[y][0] = _value.Single(o => o.Key == firstEntryId);

            for (int x = 1; x < sideLength; x++)
            {
                var intersect = matrix[y - 1][x].Value.Intersect(matrix[y][x - 1].Value);
                var nextId = intersect.Single(o => o != matrix[y - 1][x - 1].Key);

                matrix[y][x] = _value.Single(o => o.Key == nextId);
            }
        }

        // PrintMatrix(matrix);

        return matrix;
    }

    public static void PrintMatrix(List<List<KeyValuePair<int, HashSet<int>>>> matrix)
    {
        foreach (var row in matrix)
        {
            Console.WriteLine(string.Join(',', row.Select(o => o.Key)));
        }
    }
}