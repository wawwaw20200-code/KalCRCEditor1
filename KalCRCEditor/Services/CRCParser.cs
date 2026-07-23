using System.Text.RegularExpressions;
using KalCRCEditor.Models;

namespace KalCRCEditor.Services;

public class CRCParser
{
    private static readonly Regex EntryRegex = new(
        @"\(crcinfo\s*\(name\s+(?<name>.+?)\)\s*\(key\s+""(?<crc>[^""]+)""\)\s*\)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public List<CrcEntry> ParseFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("CRC file path cannot be empty.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The selected crc.dat file could not be found.", filePath);
        }

        var entries = new List<CrcEntry>();
        foreach (var line in File.ReadAllLines(filePath))
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith(";", StringComparison.Ordinal) || trimmed.StartsWith("#", StringComparison.Ordinal))
            {
                continue;
            }

            var match = EntryRegex.Match(trimmed);
            if (!match.Success)
            {
                continue;
            }

            var rawPath = match.Groups["name"].Value.Trim();
            var normalizedPath = NormalizePath(rawPath);
            entries.Add(new CrcEntry
            {
                FileName = Path.GetFileName(normalizedPath),
                RelativePath = normalizedPath,
                FilePath = normalizedPath,
                ComparisonPath = normalizedPath,
                CRC = match.Groups["crc"].Value.Trim().ToUpperInvariant(),
                Status = "EXISTING",
                Exists = true,
                Extension = Path.GetExtension(normalizedPath)
            });
        }

        return entries;
    }

    private static string NormalizePath(string path)
    {
        var normalized = path.Replace('/', '\\').Trim();
        if (normalized.StartsWith("data\\", StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized[5..];
        }

        normalized = normalized.TrimStart('\\');
        return normalized.Replace("\\\\", "\\").ToLowerInvariant();
    }
}
