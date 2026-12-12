using System;
using System.IO;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("usage: uniqlines-cs <file>");
            return 2;
        }

        try
        {
            foreach (var line in Uniqlines.FilterFile(args[0]))
            {
                Console.WriteLine(line);
            }

            return 0;
        }
        catch (Exception exception) when (
            exception is IOException ||
            exception is UnauthorizedAccessException ||
            exception is ArgumentException ||
            exception is NotSupportedException)
        {
            Console.Error.WriteLine($"uniqlines-cs: cannot read file: {args[0]}");
            return 1;
        }
    }
}
