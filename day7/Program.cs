using System.Diagnostics;

var input = File.ReadAllLines("../inputs/7.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var map = BuildLocationMap(input);

PrintMap(map);

var part1Result = map["SHOVEL"];
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = map["X"];
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static Dictionary<string, Coords> BuildLocationMap(string[] input)
{
    var locations = GetLocationsFromInput(input);

    var allLocationIds = locations.Select(o => o.Id)
        .Concat(locations.Select(o => o.Between?.First))
        .Concat(locations.Select(o => o.Between?.Second))
        .Concat(locations.Select(o => o.RelativeTo?.Id))
        .Where(o => o is not null)
        .Distinct()
        .Order();

    Dictionary<string, Coords> coordsByLocation = [];

    var foundMoreCoords = true;

    while (foundMoreCoords)
    {
        var countBefore = coordsByLocation.Count;
        foreach (var location in locations)
        {
            if (location.Coords is not null)
            {
                coordsByLocation[location.Id] = location.Coords;
            }

            else if (location.Between.HasValue)
            {
                if (coordsByLocation.ContainsKey(location.Between.Value.First) &&
                    coordsByLocation.ContainsKey(location.Between.Value.Second))
                {
                    coordsByLocation[location.Id] = Coords.Between(
                        coordsByLocation[location.Between.Value.First],
                        coordsByLocation[location.Between.Value.Second]);
                    continue;
                }

                if (coordsByLocation.ContainsKey(location.Id) &&
                    coordsByLocation.ContainsKey(location.Between.Value.First))
                {
                    coordsByLocation[location.Between.Value.Second] = Coords.Extrapolate(
                        coordsByLocation[location.Between.Value.First],
                        coordsByLocation[location.Id]);
                    continue;
                }

                if (coordsByLocation.ContainsKey(location.Id) &&
                    coordsByLocation.ContainsKey(location.Between.Value.Second))
                {
                    coordsByLocation[location.Between.Value.First] = Coords.Extrapolate(
                        coordsByLocation[location.Between.Value.Second],
                        coordsByLocation[location.Id]);
                    continue;
                }
            }
            else if (location.RelativeTo.HasValue)
            {
                if (coordsByLocation.ContainsKey(location.RelativeTo.Value.Id))
                {
                    coordsByLocation[location.Id] = Coords.Add(
                        coordsByLocation[location.RelativeTo.Value.Id],
                        location.RelativeTo.Value.Diff);
                    continue;
                }

                if (coordsByLocation.ContainsKey(location.Id))
                {
                    coordsByLocation[location.RelativeTo.Value.Id] = Coords.Subtract(
                        coordsByLocation[location.Id],
                        location.RelativeTo.Value.Diff);
                    continue;
                }
            }
        }

        foundMoreCoords = coordsByLocation.Count > countBefore;
    }

    // Console.WriteLine(coordsByLocation.Count);
    // Console.WriteLine(allLocationIds.Count());

    var locationIdsNotMapped = allLocationIds.Where(o => !coordsByLocation.ContainsKey(o));
    // Console.WriteLine(locationIdsNotMapped.Count());

    // foreach (var foo in locationIdsNotMapped)
    // {
    //     Console.WriteLine(foo);
    // }

    var linesMentioningUnmappedLocations = locations.Where(
        o => locationIdsNotMapped.Any(l => o.Id == l || o.Between?.First == l || o.Between?.Second == l || o.RelativeTo?.Id == l));

    var linesMentioningBothMappedAndUnmappedLocations = linesMentioningUnmappedLocations.Where(
        o => coordsByLocation.Any(l => o.Id == l.Key || o.Between?.First == l.Key || o.Between?.Second == l.Key || o.RelativeTo?.Id == l.Key));

    foreach (var foo in linesMentioningBothMappedAndUnmappedLocations)
    {
        Console.WriteLine(foo);
    }

    // Console.WriteLine(linesMentioningUnmappedLocations.Count());
    // Console.WriteLine(linesMentioningBothMappedAndUnmappedLocations.Count());
    return coordsByLocation;
}

static void PrintMap(Dictionary<string, Coords> map)
{
    foreach (var location in map.OrderBy(o => o.Key))
    {
        Console.WriteLine($"{location.Key}: ({location.Value})");
    }

    Console.WriteLine($"Length: {map.Count}");
}

static ICollection<Location> GetLocationsFromInput(string[] input)
    => input.Select((line, i) =>
    {
        var splitLine = line.Split(' ').ToArray();

        if (line.Contains("is at"))
        {
            // {A} is at {X,Y}
            var coords = splitLine.Last().Split(',').Select(int.Parse).ToArray();
            return new Location(i + 1, splitLine[0], new Coords(coords[0], coords[1]), null, null);
        }

        if (line.Contains("between"))
        {
            // {A} is between {B} and {C}
            return new Location(i + 1, splitLine[0], null, (splitLine[3], splitLine[5]), null);
        }

        if (line.Contains("from"))
        {
            // {A} is {X,Y} from {B}
            var coords = splitLine[2].Split(',').Select(int.Parse).ToArray();
            return new Location(i + 1, splitLine[0], null, null, (splitLine[4], new Coords(coords[0], coords[1])));
        }

        throw new NotSupportedException($"Invalid line structure '{line}'");
    }).ToArray();

record Location(int LineNumber, string Id, Coords? Coords, (string First, string Second)? Between, (string Id, Coords Diff)? RelativeTo);

record Coords(int X, int Y)
{
    public static Coords Add(Coords first, Coords second)
        => new(first.X + second.X, first.Y + second.Y);

    public static Coords Subtract(Coords first, Coords second)
        => new(first.X - second.X, first.Y - second.Y);

    public static Coords Between(Coords first, Coords second)
        => new((first.X + second.X) / 2, (first.Y + second.Y) / 2);

    // E.g. Extrapolate((2,2), (3,3)) => (4,4). Order of input matters!
    public static Coords Extrapolate(Coords first, Coords second)
        => new(second.X * 2 - first.X, second.Y * 2 - first.Y);

    public override string ToString()
    {
        return $"{X},{Y}";
    }
}