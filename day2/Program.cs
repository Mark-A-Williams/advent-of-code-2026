var program = File.ReadAllText("../inputs/2.txt").Select(MapColourToInt);

var part1Result = GetTravelledDistance(program);

Console.WriteLine($"Part 1 result: {part1Result}");

var modifiedProgram = program.OrderDescending();

var part2Result = GetTravelledDistance(modifiedProgram);

Console.WriteLine($"Part 2 result: {part2Result}");

static int GetTravelledDistance(IEnumerable<int> program)
{
    var current = 0;
    var travelledDistance = 0;

    foreach (var command in program)
    {
        var travelledThisTime = command - current;
        if (travelledThisTime <= 0) travelledThisTime += 6;
        travelledDistance += travelledThisTime;

        current = command;
    }

    return travelledDistance;
}

int MapColourToInt(char colour)
    => colour switch
    {
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        'r' => 6,
        _ => throw new NotSupportedException("Invalid colour"),
    };