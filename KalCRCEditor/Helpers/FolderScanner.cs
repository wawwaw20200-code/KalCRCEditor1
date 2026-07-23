using KalCRCEditor.Models;
using KalCRCEditor.Services;

namespace KalCRCEditor.Helpers;

public class FolderScanner
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".gb",
        ".gtx",
        ".dds",
        ".bmp",
        ".tga",
        ".wav",
        ".ogg",
        ".txt",
        ".ini"
    };

    public List<CrcEntry> ScanFolder(string rootFolder, Action<int, int, string>? progress = null)
    {
        if (string.IsNullOrWhiteSpace(rootFolder))
        {
            throw new ArgumentException("Root folder cannot be empty.", nameof(rootFolder));
        }

        var fullRoot = Path.GetFullPath(rootFolder);
        var files = Directory.EnumerateFiles(fullRoot, "*", SearchOption.AllDirectories)
            .Where(file => SupportedExtensions.Contains(Path.GetExtension(file)))
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var entries = new List<CrcEntry>(files.Count);
        for (int index = 0; index < files.Count; index++)
        {
            var filePath = files[index];
            var relativePath = GetRelativePath(fullRoot, filePath);
            var normalizedPath = NormalizePath(relativePath);

            entries.Add(new CrcEntry
            {
                FileName = Path.GetFileName(filePath),
                RelativePath = normalizedPath,
                FilePath = normalizedPath,
                FullPath = filePath,
                ComparisonPath = normalizedPath,
                CRC = CRC32.ComputeFile(filePath),
                Extension = Path.GetExtension(filePath),
                Status = "NEW",
                Exists = false
            });

            progress?.Invoke(index + 1, files.Count, filePath);
        }

        return entries;
    }

    private static string GetRelativePath(string rootFolder, string filePath)
    {
        var fullRoot = Path.GetFullPath(rootFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullFile = Path.GetFullPath(filePath);

        if (fullFile.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
        {
            var relative = fullFile.Substring(fullRoot.Length).TrimStart('\\', '/');
            return relative.Replace('/', '\\').Replace(Path.DirectorySeparatorChar, '\\').Replace(Path.AltDirectorySeparatorChar, '\\');
        }

        return Path.GetFileName(filePath);
    }

    private static string NormalizePath(string path)
    {
        var normalized = path.Replace('/', '\\').Trim();
        normalized = normalized.TrimStart('\\');
        return normalized.Replace("\\\\", "\\").ToLowerInvariant();
    }
}
