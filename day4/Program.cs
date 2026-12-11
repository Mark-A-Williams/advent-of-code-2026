using System.Diagnostics;

var barcodes = File.ReadAllLines("../inputs/4.txt");

Stopwatch stopwatch = new();
stopwatch.Start();
var part1Result = barcodes.Sum(o => GetFewestPossibleInstructionsForBarcode(o));
stopwatch.Stop();
Console.WriteLine($"Part 1 result: {part1Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

stopwatch.Restart();
var dasMegaBarcode = string.Concat(barcodes);
var part2Result = GetFewestPossibleInstructionsForBarcode(dasMegaBarcode);
stopwatch.Stop();
Console.WriteLine($"Part 2 result: {part2Result} ({stopwatch.ElapsedMilliseconds}ms elapsed)");

static int GetFewestPossibleInstructionsForBarcode(string barcode)
{
    for (int length = 1; length < barcode.Length; length++)
    {
        if (DoesInstructionLengthSuffice(length, barcode)) return length;
    }

    return barcode.Length;
}

static bool DoesInstructionLengthSuffice(int instructionLength, string barcode)
{
    var chunks = barcode.Chunk(instructionLength);

    for (int i = 0; i < instructionLength; i++)
    {
        var relevantCharacters = chunks
            .Select(chunk => GetIndexedCharOrDefault(chunk, i))
            .Where(o => o.HasValue)
            .Where(o => o != '?');

        if (relevantCharacters.Distinct().Count() > 1) return false;
    }

    return true;
}

static char? GetIndexedCharOrDefault(char[] array, int index) => index >= array.Length ? null : array[index];