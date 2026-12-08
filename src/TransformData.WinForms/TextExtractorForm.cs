using TransformData.Core;

namespace TransformData.WinForms;

public partial class TextExtractorForm : Form
{
    private const string Caption = "Text Extractor";

    public TextExtractorForm()
    {
        InitializeComponent();
    }

    private void TextExtractorForm_Load(object? sender, EventArgs e)
    {
        cbPreset.DataSource = ExtractionPreset.All.ToList();
    }

    private void cbPreset_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cbPreset.SelectedItem is ExtractionPreset preset)
        {
            txtPattern.Text = preset.Pattern;
        }
    }

    private void btnExtract_Click(object? sender, EventArgs e)
    {
        var options = new ExtractionOptions
        {
            RemoveDuplicates = chkRemoveDuplicates.Checked,
            IgnoreCase = chkIgnoreCase.Checked,
        };

        try
        {
            var result = TextExtractor.Extract(txtInput.Text, txtPattern.Text, options);

            txtOutput.Text = result.ToText(Environment.NewLine);
            lblStatus.Text = result.MatchCount == 0
                ? "No matches were found."
                : $"{result.MatchCount} match(es), {result.Values.Count} value(s) written to the output.";
        }
        catch (InvalidPatternException exception)
        {
            MessageBox.Show(this, exception.Message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPattern.Focus();
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtInput.Clear();
        txtOutput.Clear();
        lblStatus.Text = string.Empty;
        txtInput.Focus();
    }

    private void btnCopy_Click(object? sender, EventArgs e)
    {
        if (txtOutput.TextLength == 0)
        {
            return;
        }

        Clipboard.SetText(txtOutput.Text);
        lblStatus.Text = "Output copied to the clipboard.";
    }
}
