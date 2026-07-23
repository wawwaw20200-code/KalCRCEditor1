namespace KalCRCEditor.Models;

public class CrcEntry
{
    public string Path { get; set; } = string.Empty;
    public string Crc { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public long Size { get; set; }
}
