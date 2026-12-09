using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Security.Cryptography;

/// <summary>
/// This class will check if usernames are acceptable according to the blocklist
/// </summary>
public static class NameFilter
{
    //Variables here
    private static readonly HashSet<string> BlockedHashes =
        LoadBlockedHashes();

    // Public methods

    /// <summary>
    /// Normalizes the name so that capitalization and surrounding spaces do not affect the filter
    /// </summary>
    /// <param name="name">The name which will be normalized.</param>
    /// <returns>The normalized name.</returns>
    public static string Normalize(string name)
    {
        return name.Normalize(NormalizationForm.FormKC)
                   .Trim()
                   .ToLowerInvariant();
    }

    /// <summary>
    /// Converts the normalized name into a SHA-256 hash
    /// </summary>
    /// <param name="name">The name which will be hashed.</param>
    /// <returns>The hash of the normalized name.</returns>
    public static string HashName(string name)
    {
        byte[] data = Encoding.UTF8.GetBytes(Normalize(name));

        return Convert.ToHexString(
            SHA256.HashData(data)
        ).ToLowerInvariant();
    }

    /// <summary>
    /// Checks if the user selected name is in the blocklist
    /// </summary>
    /// <param name="name">The name which will be checked.</param>
    /// <returns>True if the name is blocked, false if not.</returns>
    public static bool IsBlocked(string name)
    {
        return BlockedHashes.Contains(HashName(name));
    }

    // Private methods

    /// <summary>
    /// Loads the hashes from the embedded blocklist file
    /// </summary>
    /// <returns>A HashSet containing the blocked name hashes.</returns>
    private static HashSet<string> LoadBlockedHashes()
    {
        Assembly assembly = typeof(NameFilter).Assembly;

        // Locates the embedded blocklist file
        string resource = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith(".blocked_names.txt"));

        using Stream stream =
            assembly.GetManifestResourceStream(resource)!;

        using StreamReader reader = new StreamReader(stream);

        HashSet<string> hashes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Reads each line of the blocklist
        while (reader.ReadLine() is string line)
        {
            line = line.Trim();

            // Checks if the line is a valid SHA-256 hash
            if (line.Length == 64 && line.All(Uri.IsHexDigit))
                hashes.Add(line);
        }

        return hashes;
    }
}
