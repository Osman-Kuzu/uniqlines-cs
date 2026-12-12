using System;
using System.Collections.Generic;
using System.IO;

public static class Uniqlines
{
    public static string[] Filter(IEnumerable<string> lines)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var unique = new List<string>();

        foreach (var line in lines)
        {
            if (seen.Add(line))
            {
                unique.Add(line);
            }
        }

        return unique.ToArray();
    }

    public static string[] FilterFile(string path)
    {
        return Filter(File.ReadLines(path));
    }
}
