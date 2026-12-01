var lines = File.ReadAllLines("../inputs/1.txt");

var top3 = lines
    .Select(int.Parse)
    .GroupBy(o => o)
    .OrderByDescending(o => o.Count())
    .Take(3)
    .Select(o => o.Key)
    .ToArray();

Console.WriteLine(top3[0] * top3[1] * top3[2]);

var bottom3 = lines
    .Select(int.Parse)
    .GroupBy(o => o)
    .OrderBy(o => o.Count())
    .Take(3)
    .Select(o => o.Key)
    .ToArray();

Console.WriteLine(bottom3[0] * bottom3[1] * bottom3[2]);