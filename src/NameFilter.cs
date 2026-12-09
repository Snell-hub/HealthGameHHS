using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Security.Cryptography;

public static class NameFilter
{
    private static readonly HashSet<string> BlockedHashes =
        LoadBlockedHashes();

    public static string Normalize(string name)
    {
        return name.Normalize(NormalizationForm.FormKC)
                   .Trim()
                   .ToLowerInvariant();
    }

    public static string HashName(string name)
    {
        byte[] data = Encoding.UTF8.GetBytes(Normalize(name));

        return Convert.ToHexString(
            SHA256.HashData(data)
        ).ToLowerInvariant();
    }

    public static bool IsBlocked(string name)
    {
        return BlockedHashes.Contains(HashName(name));
    }

    private static HashSet<string> LoadBlockedHashes()
    {
        Assembly assembly = typeof(NameFilter).Assembly;

        string resource = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith(".blocked_names.txt"));

        using Stream stream =
            assembly.GetManifestResourceStream(resource)!;

        using StreamReader reader = new StreamReader(stream);

        HashSet<string> hashes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (reader.ReadLine() is string line)
        {
            line = line.Trim();

            if (line.Length == 64 && line.All(Uri.IsHexDigit))
                hashes.Add(line);
        }

        return hashes;
    }
}
