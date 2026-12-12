using System;
using System.IO;

public static class Test
{
    public static void Main()
    {
        KeepsFirstOccurrenceInOriginalOrder();
        LeavesUniqueLinesUnchanged();
        KeepsOnlyFirstBlankLine();
        HandlesEmptyFile();
        HandlesFinalLineWithoutNewline();
        Console.WriteLine("uniqlines-cs tests passed");
    }

    private static void KeepsFirstOccurrenceInOriginalOrder()
    {
        AssertSequence(Uniqlines.Filter(new[] { "alpha", "beta", "alpha", "gamma", "beta" }), "alpha", "beta", "gamma");
    }

    private static void LeavesUniqueLinesUnchanged()
    {
        var input = new[] { "alpha", "Beta", " beta " };
        AssertSequence(Uniqlines.Filter(input), input);
    }

    private static void KeepsOnlyFirstBlankLine()
    {
        AssertSequence(Uniqlines.Filter(new[] { "", "alpha", "", " " }), "", "alpha", " ");
    }

    private static void HandlesEmptyFile()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, string.Empty);
            AssertSequence(Uniqlines.FilterFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void HandlesFinalLineWithoutNewline()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "first\nlast");
            AssertSequence(Uniqlines.FilterFile(path), "first", "last");
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void AssertSequence(string[] actual, params string[] expected)
    {
        if (actual.Length != expected.Length)
        {
            throw new Exception($"failed: expected {expected.Length} lines, got {actual.Length}");
        }

        for (var i = 0; i < expected.Length; i++)
        {
            if (!String.Equals(actual[i], expected[i], StringComparison.Ordinal))
            {
                throw new Exception($"failed at line {i}: expected [{expected[i]}], got [{actual[i]}]");
            }
        }
    }
}
