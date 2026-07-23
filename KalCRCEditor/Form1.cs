using System.Linq;
using KalCRCEditor.Helpers;
using KalCRCEditor.Models;

namespace KalCRCEditor;

public partial class Form1 : Form
{
    private readonly List<CrcEntry> _entries = new();

    public Form1()
    {
        InitializeComponent();
        addFolderButton.Click += addFolderButton_Click;
        UpdateStatusStrip();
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
            newFilesLabel.Text = "New: 0";
            changedFilesLabel.Text = "Changed: 0";

            var scanner = new FolderScanner();
            var results = scanner.ScanFolder(dialog.SelectedPath, (processed, total, _) =>
            {
                totalFilesLabel.Text = $"Scanning: {processed}/{total}";
                Application.DoEvents();
            });

            _entries.Clear();
            _entries.AddRange(results);
            PopulateGrid();
            UpdateStatusStrip();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Scan failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateGrid()
    {
        crcDataGridView.Rows.Clear();

        foreach (var entry in _entries)
        {
            crcDataGridView.Rows.Add(entry.FileName, entry.RelativePath, entry.Crc, entry.Extension, entry.Status);
        }
    }

    private void UpdateStatusStrip()
    {
        totalFilesLabel.Text = $"Total Files: {_entries.Count}";
        newFilesLabel.Text = $"New: {_entries.Count(entry => string.Equals(entry.Status, "NEW", StringComparison.OrdinalIgnoreCase))}";
        changedFilesLabel.Text = $"Changed: {_entries.Count(entry => string.Equals(entry.Status, "CHANGED", StringComparison.OrdinalIgnoreCase))}";
    }
}
