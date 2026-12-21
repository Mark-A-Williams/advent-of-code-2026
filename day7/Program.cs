using System.Diagnostics;

var input = File.ReadAllLines("../inputs/7.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = FindShovelCoords(input);
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = 0;
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

Coords FindShovelCoords(string[] input)
{
    var locations = GetLocationsFromInput(input);
    Dictionary<string, Coords> coordsByLocation = [];

    var foundMoreCoords = true;

    while (foundMoreCoords)
    {
        var countBefore = coordsByLocation.Count;
        foreach (var location in locations)
        {
            if (coordsByLocation.ContainsKey(location.Id)) continue;

            if (location.Coords is not null)
            {
                coordsByLocation[location.Id] = location.Coords;
                continue;
            }

            if (location.Between.HasValue &&
                coordsByLocation.ContainsKey(location.Between.Value.Item1) &&
                coordsByLocation.ContainsKey(location.Between.Value.Item2))
            {
                coordsByLocation[location.Id] = Coords.Between(
                    coordsByLocation[location.Between.Value.Item1],
                    coordsByLocation[location.Between.Value.Item2]);

                continue;
            }

            if (location.RelativeTo.HasValue &&
                coordsByLocation.ContainsKey(location.RelativeTo.Value.Item1))
            {
                coordsByLocation[location.Id] = Coords.Add(
                    coordsByLocation[location.RelativeTo.Value.Item1],
                    location.RelativeTo.Value.Item2);

                continue;
            }
        }

        foundMoreCoords = coordsByLocation.Count > countBefore;
    }

    return coordsByLocation["SHOVEL"];
}

static ICollection<Location> GetLocationsFromInput(string[] input)
{
    return input.Select(line =>
    {
        var splitLine = line.Split(' ').ToArray();

        if (line.Contains("is at"))
        {
            // {A} is at {X,Y}
            var coords = splitLine.Last().Split(',').Select(int.Parse).ToArray();
            return new Location(splitLine[0], new Coords(coords[0], coords[1]), null, null);
        }

        if (line.Contains("between"))
        {
            // {A} is between {B} and {C}
            return new Location(splitLine[0], null, (splitLine[3], splitLine[5]), null);
        }

        if (line.Contains("from"))
        {
            // {A} is {X,Y} from {B}
            var coords = splitLine[2].Split(',').Select(int.Parse).ToArray();
            return new Location(splitLine[0], null, null, (splitLine[4], new Coords(coords[0], coords[1])));
        }

        throw new NotSupportedException($"Invalid line structure '{line}'");
    }).ToArray();
}

record Location(string Id, Coords? Coords, (string, string)? Between, (string, Coords)? RelativeTo);

record Coords(int X, int Y)
{
    public static Coords Add(Coords first, Coords second)
        => new(first.X + second.X, first.Y + second.Y);

    public static Coords Between(Coords first, Coords second)
        => new((first.X + second.X) / 2, (first.Y + second.Y) / 2);

    public override string ToString()
    {
        return $"{X},{Y}";
    }
}