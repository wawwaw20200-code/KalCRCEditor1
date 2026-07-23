using System.Drawing;
using System.Windows.Forms;

namespace KalCRCEditor;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip1 = null!;
    private ToolStripMenuItem fileMenuItem = null!;
    private ToolStripMenuItem toolsMenuItem = null!;
    private ToolStripMenuItem helpMenuItem = null!;
    private ToolStrip toolStrip1 = null!;
    private ToolStripButton openCrcDatButton = null!;
    private ToolStripButton addFilesButton = null!;
    private ToolStripButton addFolderButton = null!;
    private ToolStripButton calculateButton = null!;
    private ToolStripButton saveButton = null!;
    private ToolStripButton exportSelectedButton = null!;
    private ToolStripButton exportAllButton = null!;
    private ComboBox filterComboBox = null!;
    private TextBox searchTextBox = null!;
    private DataGridView crcDataGridView = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel existingFilesLabel = null!;
    private ToolStripStatusLabel changedFilesLabel = null!;
    private ToolStripStatusLabel newFilesLabel = null!;
    private ToolStripStatusLabel missingFilesLabel = null!;
    private ToolStripStatusLabel totalFilesLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();

        menuStrip1 = new MenuStrip();
        fileMenuItem = new ToolStripMenuItem("File");
        toolsMenuItem = new ToolStripMenuItem("Tools");
        helpMenuItem = new ToolStripMenuItem("Help");
        menuStrip1.Items.AddRange(new ToolStripItem[] { fileMenuItem, toolsMenuItem, helpMenuItem });
        menuStrip1.BackColor = Color.FromArgb(28, 28, 28);
        menuStrip1.ForeColor = Color.White;
        menuStrip1.Font = new Font("Segoe UI", 10F);

        toolStrip1 = new ToolStrip();
        toolStrip1.BackColor = Color.FromArgb(40, 40, 40);
        toolStrip1.ForeColor = Color.White;
        toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
        openCrcDatButton = new ToolStripButton("Open crc.dat");
        addFilesButton = new ToolStripButton("Add Files");
        addFolderButton = new ToolStripButton("Add Folder");
        calculateButton = new ToolStripButton("Calculate");
        saveButton = new ToolStripButton("Save");
        exportSelectedButton = new ToolStripButton("Export Selected");
        exportAllButton = new ToolStripButton("Export All");
        toolStrip1.Items.AddRange(new ToolStripItem[] { openCrcDatButton, addFilesButton, addFolderButton, calculateButton, saveButton, exportSelectedButton, exportAllButton });

        filterComboBox = new ComboBox();
        filterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        filterComboBox.Width = 140;
        filterComboBox.Location = new Point(10, 38);
        filterComboBox.Items.AddRange(new object[] { "All", "Existing", "Changed", "New", "Missing" });
        filterComboBox.SelectedIndex = 0;

        searchTextBox = new TextBox();
        searchTextBox.Width = 260;
        searchTextBox.Location = new Point(160, 38);
        searchTextBox.PlaceholderText = "Search by filename, path, CRC...";

        crcDataGridView = new DataGridView();
        crcDataGridView.Dock = DockStyle.Fill;
        crcDataGridView.BackgroundColor = Color.FromArgb(24, 24, 24);
        crcDataGridView.GridColor = Color.FromArgb(60, 60, 60);
        crcDataGridView.BorderStyle = BorderStyle.None;
        crcDataGridView.AllowUserToAddRows = false;
        crcDataGridView.AllowUserToDeleteRows = false;
        crcDataGridView.ReadOnly = true;
        crcDataGridView.MultiSelect = true;
        crcDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        crcDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        crcDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
        crcDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        crcDataGridView.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
        crcDataGridView.DefaultCellStyle.ForeColor = Color.White;
        crcDataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 120, 180);
        crcDataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
        crcDataGridView.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "Filename", Name = "Filename", Width = 180 },
            new DataGridViewTextBoxColumn { HeaderText = "Relative Path", Name = "RelativePath", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "CRC32", Name = "CRC", Width = 120 },
            new DataGridViewTextBoxColumn { HeaderText = "Status", Name = "Status", Width = 90 }
        });

        statusStrip1 = new StatusStrip();
        statusStrip1.BackColor = Color.FromArgb(28, 28, 28);
        statusStrip1.ForeColor = Color.White;
        existingFilesLabel = new ToolStripStatusLabel("Existing: 0");
        changedFilesLabel = new ToolStripStatusLabel("Changed: 0");
        newFilesLabel = new ToolStripStatusLabel("New: 0");
        missingFilesLabel = new ToolStripStatusLabel("Missing: 0");
        totalFilesLabel = new ToolStripStatusLabel("Total: 0");
        statusStrip1.Items.AddRange(new ToolStripItem[] { existingFilesLabel, changedFilesLabel, newFilesLabel, missingFilesLabel, totalFilesLabel });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(18, 18, 18);
        ForeColor = Color.White;
        ClientSize = new Size(1200, 700);
        MinimumSize = new Size(900, 600);
        Text = "KalOnline CRC Editor";
        Font = new Font("Segoe UI", 9F);
        MainMenuStrip = menuStrip1;

        Controls.Add(crcDataGridView);
        Controls.Add(searchTextBox);
        Controls.Add(filterComboBox);
        Controls.Add(statusStrip1);
        Controls.Add(toolStrip1);
        Controls.Add(menuStrip1);

        ResumeLayout(false);
        PerformLayout();
    }
}
