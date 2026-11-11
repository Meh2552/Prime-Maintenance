namespace PrimeMaintenance.UIControls
{
    partial class DTRangePrompt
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btnExit = new Button();
            lbHeader = new Label();
            btnConfirm = new Button();
            toolTip1 = new ToolTip(components);
            dtpFrom = new DateTimePicker();
            cbFrom = new CheckBox();
            lbFrom = new Label();
            lbTo = new Label();
            cbTo = new CheckBox();
            dtpTo = new DateTimePicker();
            lbDash = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(lbHeader);
            panel1.Location = new Point(-5, -2);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(504, 73);
            panel1.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExit.BackColor = Color.Black;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Microsoft YaHei UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(441, 0);
            btnExit.Margin = new Padding(0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(63, 73);
            btnExit.TabIndex = 9;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lbHeader
            // 
            lbHeader.BackColor = SystemColors.Desktop;
            lbHeader.Cursor = Cursors.Hand;
            lbHeader.Dock = DockStyle.Fill;
            lbHeader.Font = new Font("Microsoft YaHei UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeader.ForeColor = Color.FromArgb(210, 193, 182);
            lbHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbHeader.Location = new Point(0, 0);
            lbHeader.Margin = new Padding(4, 0, 4, 0);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(504, 73);
            lbHeader.TabIndex = 2;
            lbHeader.Text = "Choose a range of time";
            lbHeader.TextAlign = ContentAlignment.MiddleCenter;
            lbHeader.MouseDown += lbHeader_MouseDown;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirm.BackColor = Color.Black;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.DialogResult = DialogResult.OK;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(142, 203);
            btnConfirm.Margin = new Padding(0);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(227, 45);
            btnConfirm.TabIndex = 6;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // dtpFrom
            // 
            dtpFrom.CalendarFont = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.CustomFormat = "  MM/dd/yyyy HH:mm tt";
            dtpFrom.Font = new Font("Microsoft YaHei UI", 12F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(36, 134);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(195, 28);
            dtpFrom.TabIndex = 9;
            dtpFrom.Value = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // cbFrom
            // 
            cbFrom.AutoSize = true;
            cbFrom.Location = new Point(90, 112);
            cbFrom.Name = "cbFrom";
            cbFrom.Size = new Size(15, 14);
            cbFrom.TabIndex = 10;
            toolTip1.SetToolTip(cbFrom, "Fiters for items starting from this date and time");
            cbFrom.UseVisualStyleBackColor = true;
            // 
            // lbFrom
            // 
            lbFrom.AutoSize = true;
            lbFrom.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbFrom.ForeColor = Color.White;
            lbFrom.Location = new Point(36, 106);
            lbFrom.Margin = new Padding(4, 0, 4, 0);
            lbFrom.Name = "lbFrom";
            lbFrom.Size = new Size(47, 21);
            lbFrom.TabIndex = 63;
            lbFrom.Text = "From";
            // 
            // lbTo
            // 
            lbTo.AutoSize = true;
            lbTo.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTo.ForeColor = Color.White;
            lbTo.Location = new Point(269, 106);
            lbTo.Margin = new Padding(4, 0, 4, 0);
            lbTo.Name = "lbTo";
            lbTo.Size = new Size(27, 21);
            lbTo.TabIndex = 66;
            lbTo.Text = "To";
            // 
            // cbTo
            // 
            cbTo.AutoSize = true;
            cbTo.Location = new Point(303, 112);
            cbTo.Name = "cbTo";
            cbTo.Size = new Size(15, 14);
            cbTo.TabIndex = 65;
            toolTip1.SetToolTip(cbTo, "Fiters for items before this date and time");
            cbTo.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            dtpTo.CalendarFont = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.CustomFormat = "  MM/dd/yyyy HH:mm tt";
            dtpTo.Font = new Font("Microsoft YaHei UI", 12F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(269, 134);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(195, 28);
            dtpTo.TabIndex = 64;
            dtpTo.Value = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // lbDash
            // 
            lbDash.AutoSize = true;
            lbDash.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbDash.ForeColor = Color.White;
            lbDash.Location = new Point(238, 131);
            lbDash.Margin = new Padding(4, 0, 4, 0);
            lbDash.Name = "lbDash";
            lbDash.Size = new Size(24, 32);
            lbDash.TabIndex = 67;
            lbDash.Text = "-";
            // 
            // DTRangePrompt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(69, 104, 130);
            ClientSize = new Size(499, 266);
            Controls.Add(lbDash);
            Controls.Add(lbTo);
            Controls.Add(cbTo);
            Controls.Add(dtpTo);
            Controls.Add(lbFrom);
            Controls.Add(cbFrom);
            Controls.Add(dtpFrom);
            Controls.Add(btnConfirm);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "DTRangePrompt";
            Text = "DTRangePrompt";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ToolTip toolTip1;
        private DateTimePicker dtpFrom;
        private CheckBox cbFrom;
        private Label lbFrom;
        private Label lbTo;
        private CheckBox cbTo;
        private DateTimePicker dtpTo;
        private Label lbDash;
    }
}