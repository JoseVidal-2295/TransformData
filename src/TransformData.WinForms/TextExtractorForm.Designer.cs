namespace TransformData.WinForms
{
    partial class TextExtractorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPreset = new Label();
            cbPreset = new ComboBox();
            lblPattern = new Label();
            txtPattern = new TextBox();
            chkRemoveDuplicates = new CheckBox();
            chkIgnoreCase = new CheckBox();
            btnExtract = new Button();
            btnClear = new Button();
            splitContainer = new SplitContainer();
            grpInput = new GroupBox();
            txtInput = new TextBox();
            grpOutput = new GroupBox();
            txtOutput = new TextBox();
            lblStatus = new Label();
            btnCopy = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            grpInput.SuspendLayout();
            grpOutput.SuspendLayout();
            SuspendLayout();
            // 
            // lblPreset
            // 
            lblPreset.AutoSize = true;
            lblPreset.Location = new Point(12, 16);
            lblPreset.Name = "lblPreset";
            lblPreset.Size = new Size(42, 15);
            lblPreset.TabIndex = 0;
            lblPreset.Text = "&Preset:";
            // 
            // cbPreset
            // 
            cbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPreset.Location = new Point(72, 12);
            cbPreset.Name = "cbPreset";
            cbPreset.Size = new Size(300, 23);
            cbPreset.TabIndex = 1;
            cbPreset.SelectedIndexChanged += cbPreset_SelectedIndexChanged;
            // 
            // lblPattern
            // 
            lblPattern.AutoSize = true;
            lblPattern.Location = new Point(12, 48);
            lblPattern.Name = "lblPattern";
            lblPattern.Size = new Size(48, 15);
            lblPattern.TabIndex = 2;
            lblPattern.Text = "Pa&ttern:";
            // 
            // txtPattern
            // 
            txtPattern.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPattern.Font = new Font("Consolas", 9.75F);
            txtPattern.Location = new Point(72, 44);
            txtPattern.Name = "txtPattern";
            txtPattern.Size = new Size(876, 23);
            txtPattern.TabIndex = 3;
            // 
            // chkRemoveDuplicates
            // 
            chkRemoveDuplicates.AutoSize = true;
            chkRemoveDuplicates.Location = new Point(72, 78);
            chkRemoveDuplicates.Name = "chkRemoveDuplicates";
            chkRemoveDuplicates.Size = new Size(127, 19);
            chkRemoveDuplicates.TabIndex = 4;
            chkRemoveDuplicates.Text = "Remove &duplicates";
            chkRemoveDuplicates.UseVisualStyleBackColor = true;
            // 
            // chkIgnoreCase
            // 
            chkIgnoreCase.AutoSize = true;
            chkIgnoreCase.Location = new Point(220, 78);
            chkIgnoreCase.Name = "chkIgnoreCase";
            chkIgnoreCase.Size = new Size(88, 19);
            chkIgnoreCase.TabIndex = 5;
            chkIgnoreCase.Text = "&Ignore case";
            chkIgnoreCase.UseVisualStyleBackColor = true;
            // 
            // btnExtract
            // 
            btnExtract.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExtract.Location = new Point(758, 74);
            btnExtract.Name = "btnExtract";
            btnExtract.Size = new Size(92, 27);
            btnExtract.TabIndex = 6;
            btnExtract.Text = "&Extract";
            btnExtract.UseVisualStyleBackColor = true;
            btnExtract.Click += btnExtract_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Location = new Point(856, 74);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(92, 27);
            btnClear.TabIndex = 7;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // splitContainer
            // 
            splitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer.Location = new Point(12, 112);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(grpInput);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(grpOutput);
            splitContainer.Size = new Size(936, 440);
            splitContainer.SplitterDistance = 468;
            splitContainer.TabIndex = 8;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtInput);
            grpInput.Dock = DockStyle.Fill;
            grpInput.Name = "grpInput";
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "Input";
            // 
            // txtInput
            // 
            txtInput.Dock = DockStyle.Fill;
            txtInput.Font = new Font("Consolas", 9.75F);
            txtInput.MaxLength = 0;
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Both;
            txtInput.TabIndex = 0;
            txtInput.WordWrap = false;
            // 
            // grpOutput
            // 
            grpOutput.Controls.Add(txtOutput);
            grpOutput.Dock = DockStyle.Fill;
            grpOutput.Name = "grpOutput";
            grpOutput.TabIndex = 0;
            grpOutput.TabStop = false;
            grpOutput.Text = "Output";
            // 
            // txtOutput
            // 
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Font = new Font("Consolas", 9.75F);
            txtOutput.MaxLength = 0;
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Both;
            txtOutput.TabIndex = 0;
            txtOutput.WordWrap = false;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.Location = new Point(12, 566);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(780, 20);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Paste the text to process, choose a pattern and click Extract.";
            // 
            // btnCopy
            // 
            btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopy.Location = new Point(818, 561);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(130, 27);
            btnCopy.TabIndex = 10;
            btnCopy.Text = "Copy &output";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // TextExtractorForm
            // 
            AcceptButton = btnExtract;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 600);
            Controls.Add(btnCopy);
            Controls.Add(lblStatus);
            Controls.Add(splitContainer);
            Controls.Add(btnClear);
            Controls.Add(btnExtract);
            Controls.Add(chkIgnoreCase);
            Controls.Add(chkRemoveDuplicates);
            Controls.Add(txtPattern);
            Controls.Add(lblPattern);
            Controls.Add(cbPreset);
            Controls.Add(lblPreset);
            MinimumSize = new Size(700, 450);
            Name = "TextExtractorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Text Extractor";
            Load += TextExtractorForm_Load;
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpOutput.ResumeLayout(false);
            grpOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPreset;
        private ComboBox cbPreset;
        private Label lblPattern;
        private TextBox txtPattern;
        private CheckBox chkRemoveDuplicates;
        private CheckBox chkIgnoreCase;
        private Button btnExtract;
        private Button btnClear;
        private SplitContainer splitContainer;
        private GroupBox grpInput;
        private TextBox txtInput;
        private GroupBox grpOutput;
        private TextBox txtOutput;
        private Label lblStatus;
        private Button btnCopy;
    }
}
