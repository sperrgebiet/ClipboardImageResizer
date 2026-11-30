namespace ClipboardImageResizer
{
    partial class MainWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Button btnCheckClipboard;
        private PictureBox picPreview;
        private Label lblCurrentSize;
        private GroupBox grpTargetSize;
        private Label lblTargetWidth;
        private Label lblTargetHeight;
        private NumericUpDown nudTargetWidth;
        private NumericUpDown nudTargetHeight;
        private CheckBox chkAnchor;
        private Label lblTargetRatioCaption;
        private Label lblTargetRatio;
        private Button btnCopyResized;
        private Button btnHelp;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            btnCheckClipboard = new Button();
            picPreview = new PictureBox();
            lblCurrentSize = new Label();
            grpTargetSize = new GroupBox();
            lblTargetRatio = new Label();
            lblTargetRatioCaption = new Label();
            chkAnchor = new CheckBox();
            nudTargetHeight = new NumericUpDown();
            nudTargetWidth = new NumericUpDown();
            lblTargetHeight = new Label();
            lblTargetWidth = new Label();
            btnCopyResized = new Button();
            btnHelp = new Button();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            grpTargetSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTargetHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTargetWidth).BeginInit();
            SuspendLayout();
            // 
            // btnCheckClipboard
            // 
            btnCheckClipboard.Location = new Point(24, 24);
            btnCheckClipboard.Name = "btnCheckClipboard";
            btnCheckClipboard.Size = new Size(200, 32);
            btnCheckClipboard.TabIndex = 0;
            btnCheckClipboard.Text = "Check Clipboard";
            btnCheckClipboard.UseVisualStyleBackColor = true;
            btnCheckClipboard.Click += btnCheckClipboard_Click;
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(24, 72);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(460, 280);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            // 
            // lblCurrentSize
            // 
            lblCurrentSize.AutoSize = true;
            lblCurrentSize.Location = new Point(24, 366);
            lblCurrentSize.Name = "lblCurrentSize";
            lblCurrentSize.Size = new Size(191, 15);
            lblCurrentSize.TabIndex = 2;
            lblCurrentSize.Text = "Current: no image loaded (Ratio: -)";
            // 
            // grpTargetSize
            // 
            grpTargetSize.Controls.Add(lblTargetRatio);
            grpTargetSize.Controls.Add(lblTargetRatioCaption);
            grpTargetSize.Controls.Add(chkAnchor);
            grpTargetSize.Controls.Add(nudTargetHeight);
            grpTargetSize.Controls.Add(nudTargetWidth);
            grpTargetSize.Controls.Add(lblTargetHeight);
            grpTargetSize.Controls.Add(lblTargetWidth);
            grpTargetSize.Location = new Point(510, 72);
            grpTargetSize.Name = "grpTargetSize";
            grpTargetSize.Size = new Size(260, 188);
            grpTargetSize.TabIndex = 3;
            grpTargetSize.TabStop = false;
            grpTargetSize.Text = "Target Size";
            // 
            // lblTargetRatio
            // 
            lblTargetRatio.AutoSize = true;
            lblTargetRatio.Location = new Point(20, 152);
            lblTargetRatio.Name = "lblTargetRatio";
            lblTargetRatio.Size = new Size(12, 15);
            lblTargetRatio.TabIndex = 6;
            lblTargetRatio.Text = "-";
            // 
            // lblTargetRatioCaption
            // 
            lblTargetRatioCaption.AutoSize = true;
            lblTargetRatioCaption.Location = new Point(20, 127);
            lblTargetRatioCaption.Name = "lblTargetRatioCaption";
            lblTargetRatioCaption.Size = new Size(115, 15);
            lblTargetRatioCaption.TabIndex = 5;
            lblTargetRatioCaption.Text = "Size relation (W / H):";
            // 
            // chkAnchor
            // 
            chkAnchor.AutoSize = true;
            chkAnchor.Location = new Point(20, 96);
            chkAnchor.Name = "chkAnchor";
            chkAnchor.Size = new Size(116, 19);
            chkAnchor.TabIndex = 4;
            chkAnchor.Text = "Keep aspect ratio";
            chkAnchor.UseVisualStyleBackColor = true;
            chkAnchor.CheckedChanged += chkAnchor_CheckedChanged;
            // 
            // nudTargetHeight
            // 
            nudTargetHeight.Location = new Point(84, 61);
            nudTargetHeight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudTargetHeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTargetHeight.Name = "nudTargetHeight";
            nudTargetHeight.Size = new Size(145, 23);
            nudTargetHeight.TabIndex = 3;
            nudTargetHeight.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudTargetHeight.ValueChanged += nudTargetHeight_ValueChanged;
            // 
            // nudTargetWidth
            // 
            nudTargetWidth.Location = new Point(84, 30);
            nudTargetWidth.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudTargetWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTargetWidth.Name = "nudTargetWidth";
            nudTargetWidth.Size = new Size(145, 23);
            nudTargetWidth.TabIndex = 1;
            nudTargetWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudTargetWidth.ValueChanged += nudTargetWidth_ValueChanged;
            // 
            // lblTargetHeight
            // 
            lblTargetHeight.AutoSize = true;
            lblTargetHeight.Location = new Point(20, 63);
            lblTargetHeight.Name = "lblTargetHeight";
            lblTargetHeight.Size = new Size(43, 15);
            lblTargetHeight.TabIndex = 2;
            lblTargetHeight.Text = "Height";
            // 
            // lblTargetWidth
            // 
            lblTargetWidth.AutoSize = true;
            lblTargetWidth.Location = new Point(20, 32);
            lblTargetWidth.Name = "lblTargetWidth";
            lblTargetWidth.Size = new Size(39, 15);
            lblTargetWidth.TabIndex = 0;
            lblTargetWidth.Text = "Width";
            // 
            // btnCopyResized
            // 
            btnCopyResized.Location = new Point(510, 280);
            btnCopyResized.Name = "btnCopyResized";
            btnCopyResized.Size = new Size(260, 38);
            btnCopyResized.TabIndex = 4;
            btnCopyResized.Text = "Copy Resized Image to Clipboard";
            btnCopyResized.UseVisualStyleBackColor = true;
            btnCopyResized.Click += btnCopyResized_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHelp.Location = new Point(760, 382);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(28, 28);
            btnHelp.TabIndex = 5;
            btnHelp.Text = "?";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 420);
            Controls.Add(btnHelp);
            Controls.Add(btnCopyResized);
            Controls.Add(grpTargetSize);
            Controls.Add(lblCurrentSize);
            Controls.Add(picPreview);
            Controls.Add(btnCheckClipboard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clipboard Image Resizer";
            FormClosing += MainWindow_FormClosing;
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            grpTargetSize.ResumeLayout(false);
            grpTargetSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTargetHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTargetWidth).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
