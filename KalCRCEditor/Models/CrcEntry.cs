namespace KalCRCEditor.Models;

public class CrcEntry
{
    public string FileName { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public string Crc { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string Status { get; set; } = "NEW";
}
