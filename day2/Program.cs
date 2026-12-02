var program = File.ReadAllText("../inputs/2.txt").Select(MapColourToInt);

var current = 0;
var travelledDistance = 0;

foreach (var command in program)
{
    var travelledThisTime = command - current;
    if (travelledThisTime <= 0) travelledThisTime += 6;
    travelledDistance += travelledThisTime;

    current = command;
}

Console.WriteLine($"Part 1 result: {travelledDistance}");

int MapColourToInt(char colour)
    => colour switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new NotSupportedException("Invalid colour"),
    };