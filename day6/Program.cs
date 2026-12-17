using System.Diagnostics;

var input = File.ReadAllLines("../inputs/6.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = GetFullMapFromInput(input).FindCentralLightId();
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = 0;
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
            Console.WriteLine($"Remaining lights: {map.LightIds.Count}");
        }
    }
}