var lines = File.ReadAllLines("../inputs/1.txt");

var ordered = lines
    .Select(int.Parse)
    .GroupBy(o => o)
    .OrderByDescending(o => o.Count())
    .Select(o => o.Key)
    .ToArray();

var part1Result = ordered[0] * ordered[1] * ordered[2];

Console.WriteLine($"Part 1 result: {part1Result}");

var part2Result = ordered[^1] * ordered[^2] * ordered[^3];
Console.WriteLine($"Part 2 result: {part2Result}");