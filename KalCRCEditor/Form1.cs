using System.Text;
using System.Text.RegularExpressions;
using KalCRCEditor.Helpers;
using KalCRCEditor.Models;
using KalCRCEditor.Services;

namespace KalCRCEditor;

public partial class Form1 : Form
{
    private readonly List<CrcEntry> _entries = new();
    private readonly List<CrcEntry> _crcDatEntries = new();
    private readonly List<CrcEntry> _displayedEntries = new();
    private string? _currentCrcDatPath;

    public Form1()
    {
        InitializeComponent();
        AllowDrop = true;
        addFolderButton.Click += addFolderButton_Click;
        openCrcDatButton.Click += openCrcDatButton_Click;
        saveButton.Click += saveButton_Click;
        exportSelectedButton.Click += exportSelectedButton_Click;
        exportAllButton.Click += exportAllButton_Click;
        filterComboBox.SelectedIndexChanged += filterComboBox_SelectedIndexChanged;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        DragEnter += Form1_DragEnter;
        DragDrop += Form1_DragDrop;
        UpdateStatusStrip();
    }

    private void openCrcDatButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "crc.dat files|*.dat|All files|*.*",
            Title = "Open crc.dat"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _currentCrcDatPath = dialog.FileName;
            _crcDatEntries.Clear();
            _crcDatEntries.AddRange(new CRCParser().ParseFile(dialog.FileName));
            PopulateGrid();
            UpdateStatusStrip();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Failed to read crc.dat", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void addFolderButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Select the root folder to scan",
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            totalFilesLabel.Text = "Scanning...";
            Application.DoEvents();

            var scanner = new FolderScanner();
            var scannedEntries = scanner.ScanFolder(dialog.SelectedPath, (processed, total, _) =>
            {
                totalFilesLabel.Text = $"Scanning: {processed}/{total}";
                Application.DoEvents();
            });

            _entries.Clear();
            _entries.AddRange(CompareEntries(scannedEntries));
            PopulateGrid();
            UpdateStatusStrip();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Scan failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private List<CrcEntry> CompareEntries(List<CrcEntry> scannedEntries)
    {
        var results = new List<CrcEntry>();
        var scannedLookup = scannedEntries.ToDictionary(entry => entry.ComparisonPath, entry => entry, StringComparer.OrdinalIgnoreCase);

        foreach (var scannedEntry in scannedEntries)
        {
            var existingEntry = _crcDatEntries.FirstOrDefault(entry => string.Equals(entry.ComparisonPath, scannedEntry.ComparisonPath, StringComparison.OrdinalIgnoreCase));
            if (existingEntry is null)
            {
                scannedEntry.Status = "NEW";
                scannedEntry.Exists = false;
            }
            else if (string.Equals(existingEntry.CRC, scannedEntry.CRC, StringComparison.OrdinalIgnoreCase))
            {
                scannedEntry.Status = "EXISTING";
                scannedEntry.Exists = true;
            }
            else
            {
                scannedEntry.Status = "CHANGED";
                scannedEntry.Exists = true;
            }

            results.Add(scannedEntry);
        }

        foreach (var crcDatEntry in _crcDatEntries)
        {
            if (scannedLookup.ContainsKey(crcDatEntry.ComparisonPath))
            {
                continue;
            }

            results.Add(new CrcEntry
            {
                FileName = Path.GetFileName(crcDatEntry.FilePath),
                RelativePath = crcDatEntry.RelativePath,
                FilePath = crcDatEntry.FilePath,
                FullPath = string.Empty,
                ComparisonPath = crcDatEntry.ComparisonPath,
                CRC = crcDatEntry.CRC,
                Extension = crcDatEntry.Extension,
                Status = "MISSING",
                Exists = false
            });
        }

        return results.OrderBy(entry => entry.RelativePath, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private void PopulateGrid()
    {
        crcDataGridView.Rows.Clear();
        _displayedEntries.Clear();

        var filter = filterComboBox.SelectedItem?.ToString() ?? "All";
        var searchText = searchTextBox.Text?.Trim() ?? string.Empty;

        foreach (var entry in _entries.Where(entry => MatchesFilter(entry, filter) && MatchesSearch(entry, searchText)))
        {
            _displayedEntries.Add(entry);
            var rowIndex = crcDataGridView.Rows.Add(entry.FileName, entry.RelativePath, entry.CRC, entry.Status);
            var row = crcDataGridView.Rows[rowIndex];
            row.DefaultCellStyle.BackColor = GetRowColor(entry.Status);
            row.DefaultCellStyle.ForeColor = Color.Black;
        }
    }

    private void filterComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        PopulateGrid();
    }

    private void searchTextBox_TextChanged(object? sender, EventArgs e)
    {
        PopulateGrid();
    }

    private void UpdateStatusStrip()
    {
        existingFilesLabel.Text = $"Existing: {_entries.Count(entry => string.Equals(entry.Status, "EXISTING", StringComparison.OrdinalIgnoreCase))}";
        changedFilesLabel.Text = $"Changed: {_entries.Count(entry => string.Equals(entry.Status, "CHANGED", StringComparison.OrdinalIgnoreCase))}";
        newFilesLabel.Text = $"New: {_entries.Count(entry => string.Equals(entry.Status, "NEW", StringComparison.OrdinalIgnoreCase))}";
        missingFilesLabel.Text = $"Missing: {_entries.Count(entry => string.Equals(entry.Status, "MISSING", StringComparison.OrdinalIgnoreCase))}";
        totalFilesLabel.Text = $"Total: {_entries.Count}";
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var entriesToSave = PrepareEntriesForSave();
            if (entriesToSave.Count == 0)
            {
                MessageBox.Show(this, "No entries to save.", "Save CRC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var savePath = string.IsNullOrWhiteSpace(_currentCrcDatPath)
                ? PromptForSavePath()
                : _currentCrcDatPath;

            if (string.IsNullOrWhiteSpace(savePath))
            {
                return;
            }

            if (File.Exists(savePath))
            {
                File.Copy(savePath, savePath + ".bak", overwrite: true);
            }

            var lines = entriesToSave.Select(entry => $"(crcinfo (name data\\{entry.RelativePath}) (key \"{entry.CRC}\"))").ToList();
            File.WriteAllLines(savePath, lines);
            _currentCrcDatPath = savePath;
            MessageBox.Show(this, "Saved successfully.", "Save CRC", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void exportSelectedButton_Click(object? sender, EventArgs e)
    {
        var selectedEntries = crcDataGridView.SelectedRows.Cast<DataGridViewRow>()
            .Select(row => _displayedEntries[row.Index])
            .Where(entry => entry is not null)
            .Select(entry => BuildCrcInfoLine(entry))
            .ToList();

        if (selectedEntries.Count == 0)
        {
            MessageBox.Show(this, "No rows selected.", "Export Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Clipboard.SetText(string.Join(Environment.NewLine, selectedEntries));
        MessageBox.Show(this, "Selected CRC info copied to clipboard.", "Export Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void exportAllButton_Click(object? sender, EventArgs e)
    {
        var lines = _entries.Select(BuildCrcInfoLine).ToList();
        if (lines.Count == 0)
        {
            MessageBox.Show(this, "No entries to export.", "Export All", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Clipboard.SetText(string.Join(Environment.NewLine, lines));
        MessageBox.Show(this, "All CRC info copied to clipboard.", "Export All", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Form1_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void Form1_DragDrop(object? sender, DragEventArgs e)
    {
        var files = e.Data?.GetData(DataFormats.FileDrop) as string[];
        if (files is null || files.Length == 0)
        {
            return;
        }

        var path = files[0];
        if (Directory.Exists(path))
        {
            ScanFolder(path);
            return;
        }

        if (File.Exists(path) && Path.GetExtension(path).Equals(".dat", StringComparison.OrdinalIgnoreCase))
        {
            OpenCrcDat(path);
        }
    }

    private void ScanFolder(string rootPath)
    {
        try
        {
            totalFilesLabel.Text = "Scanning...";
            Application.DoEvents();

            var scanner = new FolderScanner();
            var scannedEntries = scanner.ScanFolder(rootPath, (processed, total, _) =>
            {
                totalFilesLabel.Text = $"Scanning: {processed}/{total}";
                Application.DoEvents();
            });

            _entries.Clear();
            _entries.AddRange(CompareEntries(scannedEntries));
            PopulateGrid();
            UpdateStatusStrip();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Scan failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenCrcDat(string filePath)
    {
        try
        {
            _currentCrcDatPath = filePath;
            _crcDatEntries.Clear();
            _crcDatEntries.AddRange(new CRCParser().ParseFile(filePath));
            PopulateGrid();
            UpdateStatusStrip();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Failed to read crc.dat", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private List<CrcEntry> PrepareEntriesForSave()
    {
        var normalizedEntries = _entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.RelativePath))
            .Select(entry => new CrcEntry
            {
                RelativePath = NormalizeForExport(entry.RelativePath),
                CRC = NormalizeCrc(entry.CRC),
                FileName = entry.FileName,
                FilePath = entry.FilePath,
                FullPath = entry.FullPath,
                ComparisonPath = entry.ComparisonPath,
                Status = entry.Status,
                Extension = entry.Extension,
                Exists = entry.Exists
            })
            .GroupBy(entry => entry.RelativePath, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(entry => entry.RelativePath, StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var entry in normalizedEntries)
        {
            if (!Regex.IsMatch(entry.CRC, "^[0-9A-F]{8}$", RegexOptions.IgnoreCase))
            {
                throw new InvalidOperationException($"Invalid CRC for '{entry.RelativePath}': {entry.CRC}");
            }
        }

        return normalizedEntries;
    }

    private string PromptForSavePath()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "crc.dat files|*.dat|All files|*.*",
            FileName = "crc.dat",
            Title = "Save crc.dat"
        };

        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : string.Empty;
    }

    private static string BuildCrcInfoLine(CrcEntry entry)
    {
        return $"(crcinfo (name data\\{entry.RelativePath}) (key \"{entry.CRC}\"))";
    }

    private static string NormalizeForExport(string path)
    {
        var normalized = path.Replace('/', '\\').Trim();
        normalized = normalized.TrimStart('\\');
        normalized = normalized.Replace("\\\\", "\\").ToLowerInvariant();
        return normalized.StartsWith("data\\", StringComparison.OrdinalIgnoreCase)
            ? normalized[5..]
            : normalized;
    }

    private static string NormalizeCrc(string crc)
    {
        return crc?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    private static bool MatchesFilter(CrcEntry entry, string filter)
    {
        return filter switch
        {
            "Existing" => string.Equals(entry.Status, "EXISTING", StringComparison.OrdinalIgnoreCase),
            "Changed" => string.Equals(entry.Status, "CHANGED", StringComparison.OrdinalIgnoreCase),
            "New" => string.Equals(entry.Status, "NEW", StringComparison.OrdinalIgnoreCase),
            "Missing" => string.Equals(entry.Status, "MISSING", StringComparison.OrdinalIgnoreCase),
            _ => true
        };
    }

    private static bool MatchesSearch(CrcEntry entry, string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return true;
        }

        var query = searchText.ToLowerInvariant();
        return entry.FileName.ToLowerInvariant().Contains(query, StringComparison.Ordinal)
            || entry.Extension.ToLowerInvariant().Contains(query, StringComparison.Ordinal)
            || entry.RelativePath.ToLowerInvariant().Contains(query, StringComparison.Ordinal)
            || entry.CRC.ToLowerInvariant().Contains(query, StringComparison.Ordinal);
    }

    private static Color GetRowColor(string status)
    {
        return status.ToUpperInvariant() switch
        {
            "EXISTING" => Color.White,
            "CHANGED" => Color.Yellow,
            "NEW" => Color.LightGreen,
            "MISSING" => Color.LightCoral,
            _ => Color.White
        };
    }
}
