using System.Globalization;
using System.IO;

namespace KalCRCEditor.Services;

public class CRC32
{
    private const uint Polynomial = 0xEDB88320u;

    public static string ComputeFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        using var stream = File.OpenRead(filePath);
        uint crc = 0xFFFFFFFFu;
        byte[] buffer = new byte[81920];

        int bytesRead;
        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (int i = 0; i < bytesRead; i++)
            {
                crc ^= buffer[i];
                for (int bit = 0; bit < 8; bit++)
                {
                    if ((crc & 1u) == 1u)
                    {
                        crc = (crc >> 1) ^ Polynomial;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
        }

        crc ^= 0xFFFFFFFFu;
        return crc.ToString("X8", CultureInfo.InvariantCulture).ToUpperInvariant();
    }

    public static string GenerateCRCInfo(string rootFolder, string filePath)
    {
        if (string.IsNullOrWhiteSpace(rootFolder))
        {
            throw new ArgumentException("Root folder cannot be empty.", nameof(rootFolder));
        }

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        var crc = ComputeFile(filePath);
        var fullRoot = Path.GetFullPath(rootFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullFile = Path.GetFullPath(filePath);

        string relativePath;
        if (fullFile.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
        {
            relativePath = fullFile.Substring(fullRoot.Length).TrimStart('\\', '/');
        }
        else
        {
            relativePath = Path.GetFileName(filePath);
        }

        relativePath = relativePath.Replace('/', '\\').Replace(Path.DirectorySeparatorChar, '\\').Replace(Path.AltDirectorySeparatorChar, '\\');
        relativePath = relativePath.TrimStart('\\');
        relativePath = relativePath.ToLowerInvariant();

        return $"(crcinfo (name data\\{relativePath}) (key \"{crc}\"))";
    }
}
