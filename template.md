```cs
using System.Diagnostics;

var input = File.ReadAllLines("../inputs/{DAY}.example.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = 0;
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var part2Result = 0;
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");
```