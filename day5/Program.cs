using System.Diagnostics;

var input = File.ReadAllText("../inputs/5.txt");
var instructions = GetInstructionsFromInput(input);

Stopwatch stopwatch = new();
stopwatch.Start();

var part1Result = GetSumOfOutputsReachableInAtMostThreeInstructions(instructions);
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();

var part2Result = GetAllReachableNumbers(instructions).Sum();
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static int GetSumOfOutputsReachableInAtMostThreeInstructions(List<Instruction> instructions)
{
    var start = "0";
    var outcomesAfterOneInstruction = instructions.Select(o => o.ApplyTo(start)).ToHashSet();
    var outcomesAfterTwoInstructions = outcomesAfterOneInstruction.SelectMany(x => instructions.Select(o => o.ApplyTo(x))).ToHashSet();
    var outcomesAfterThreeInstructions = outcomesAfterTwoInstructions.SelectMany(x => instructions.Select(o => o.ApplyTo(x))).ToHashSet();

    var allOutcomes = outcomesAfterOneInstruction.Concat(outcomesAfterTwoInstructions).Concat(outcomesAfterThreeInstructions).Select(int.Parse).ToHashSet();

    return allOutcomes.Sum();
}

HashSet<int> GetAllReachableNumbers(List<Instruction> instructions)
{
    HashSet<int> knownReachableNumbers = [0];
    bool continueLooping;
    do
    {
        var countBefore = knownReachableNumbers.Count;

        foreach (var number in knownReachableNumbers)
        {
            var reachableFromHere = GetAllNumbersReachableFromSource(number, instructions);
            knownReachableNumbers = [.. knownReachableNumbers, .. reachableFromHere];
        }

        continueLooping = knownReachableNumbers.Count > countBefore;
    }
    while (continueLooping);

    return knownReachableNumbers;
}

HashSet<int> GetAllNumbersReachableFromSource(int source, List<Instruction> instructions)
{
    var maxNumber = 9999;
    var reachableNumbers = instructions.Select(i => i.ApplyTo(source.ToString())).Select(int.Parse);
    return reachableNumbers.Where(o => o <= maxNumber).ToHashSet();
}

static List<Instruction> GetInstructionsFromInput(string input)
    => input.Split(' ')
            .Select(o => o.TrimStart('[').TrimEnd(']'))
            .Select(ParseRawInstruction)
            .ToList();

static Instruction ParseRawInstruction(string rawInstruction)
{
    if (rawInstruction == "oct") return new Oct();
    if (rawInstruction == "bksp") return new Backspace();
    if (rawInstruction.StartsWith('*')) return new Multiply(int.Parse(rawInstruction[1..]));
    if (rawInstruction.StartsWith('/')) return new Divide(int.Parse(rawInstruction[1..]));

    if (rawInstruction.Contains("->"))
    {
        var split = rawInstruction.Split("->");
        return new Replace(int.Parse(split[0]), int.Parse(split[1]));
    }

    if (int.TryParse(rawInstruction, out var appendValue)) return new Append(appendValue);

    throw new NotSupportedException($"Invalid instruction '{rawInstruction}'.");
}

interface Instruction
{
    string ApplyTo(string input);
}

record Append(int Value) : Instruction
{
    public string ApplyTo(string input) => input + Value.ToString();
}

record Multiply(int Value) : Instruction
{
    public string ApplyTo(string input) => (int.Parse(input) * Value).ToString();
}

record Divide(int Value) : Instruction
{
    public string ApplyTo(string input) => (int.Parse(input) / Value).ToString();
}

record Replace(int Find, int ReplaceWith) : Instruction
{
    // todo just pass inputs as string?
    public string ApplyTo(string input) => input.Replace(Find.ToString(), ReplaceWith.ToString());
}

record Oct() : Instruction
{
    public string ApplyTo(string input) => Convert.ToString(int.Parse(input), 8);
}

record Backspace() : Instruction
{
    public string ApplyTo(string input)
    {
        var backspaced = input[0..^1];
        return string.IsNullOrWhiteSpace(backspaced) ? "0" : backspaced;
    }
}