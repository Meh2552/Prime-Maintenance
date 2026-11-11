namespace PrimeMaintenance
{
    partial class AddMainPersForm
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
            lbHeader = new Label();
            btnCloseForm = new Button();
            tblpnBody = new TableLayoutPanel();
            pnHeader = new Panel();
            pnBody = new Panel();
            pnFields = new PrimeMaintenance.UIElements.RoundedPanel();
            lbBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lbCivil = new Label();
            cmbxCivil = new ComboBox();
            lbGender = new Label();
            cmbxGender = new ComboBox();
            lbJobTitleError = new Label();
            lbFieldHeader = new Label();
            txbxJobTitle = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbJobTitle = new Label();
            btnAddMainPers = new Button();
            toolTip1 = new ToolTip(components);
            tblpnBody.SuspendLayout();
            pnHeader.SuspendLayout();
            pnBody.SuspendLayout();
            pnFields.SuspendLayout();
            SuspendLayout();
            // 
            // lbHeader
            // 
            lbHeader.AutoSize = true;
            lbHeader.BackColor = SystemColors.Desktop;
            lbHeader.Font = new Font("Microsoft YaHei UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeader.ForeColor = Color.FromArgb(210, 193, 182);
            lbHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbHeader.Location = new Point(26, 21);
            lbHeader.Margin = new Padding(4, 0, 4, 0);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(311, 28);
            lbHeader.TabIndex = 1;
            lbHeader.Text = "Add Maintenance Personnel";
            lbHeader.MouseDown += pnHeader_MouseDown;
            // 
            // btnCloseForm
            // 
            btnCloseForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnCloseForm.BackColor = Color.Black;
            btnCloseForm.Cursor = Cursors.Hand;
            btnCloseForm.DialogResult = DialogResult.Cancel;
            btnCloseForm.FlatAppearance.BorderSize = 0;
            btnCloseForm.FlatStyle = FlatStyle.Flat;
            btnCloseForm.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseForm.ForeColor = Color.White;
            btnCloseForm.Location = new Point(510, 0);
            btnCloseForm.Margin = new Padding(4, 3, 4, 3);
            btnCloseForm.Name = "btnCloseForm";
            btnCloseForm.Size = new Size(72, 80);
            btnCloseForm.TabIndex = 14;
            btnCloseForm.Text = "X";
            btnCloseForm.UseVisualStyleBackColor = false;
            // 
            // tblpnBody
            // 
            tblpnBody.ColumnCount = 1;
            tblpnBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnBody.Controls.Add(pnHeader, 0, 0);
            tblpnBody.Controls.Add(pnBody, 0, 1);
            tblpnBody.Dock = DockStyle.Fill;
            tblpnBody.Location = new Point(0, 0);
            tblpnBody.Margin = new Padding(0);
            tblpnBody.Name = "tblpnBody";
            tblpnBody.RowCount = 2;
            tblpnBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tblpnBody.RowStyles.Add(new RowStyle(SizeType.Percent, 84.63612F));
            tblpnBody.Size = new Size(582, 658);
            tblpnBody.TabIndex = 15;
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Black;
            pnHeader.Controls.Add(lbHeader);
            pnHeader.Controls.Add(btnCloseForm);
            pnHeader.Cursor = Cursors.Hand;
            pnHeader.Dock = DockStyle.Fill;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Margin = new Padding(0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(582, 80);
            pnHeader.TabIndex = 0;
            pnHeader.MouseDown += pnHeader_MouseDown;
            // 
            // pnBody
            // 
            pnBody.BackColor = Color.FromArgb(22, 35, 26);
            pnBody.Controls.Add(pnFields);
            pnBody.Dock = DockStyle.Fill;
            pnBody.Location = new Point(0, 80);
            pnBody.Margin = new Padding(0);
            pnBody.Name = "pnBody";
            pnBody.Size = new Size(582, 578);
            pnBody.TabIndex = 1;
            // 
            // pnFields
            // 
            pnFields.BackColor = Color.FromArgb(69, 104, 130);
            pnFields.BorderColor = Color.FromArgb(69, 104, 130);
            pnFields.Controls.Add(lbBirthDate);
            pnFields.Controls.Add(dtpBirthDate);
            pnFields.Controls.Add(lbCivil);
            pnFields.Controls.Add(cmbxCivil);
            pnFields.Controls.Add(lbGender);
            pnFields.Controls.Add(cmbxGender);
            pnFields.Controls.Add(lbJobTitleError);
            pnFields.Controls.Add(lbFieldHeader);
            pnFields.Controls.Add(txbxJobTitle);
            pnFields.Controls.Add(lbJobTitle);
            pnFields.Controls.Add(btnAddMainPers);
            pnFields.Location = new Point(63, 29);
            pnFields.Margin = new Padding(4, 3, 4, 3);
            pnFields.Name = "pnFields";
            pnFields.Size = new Size(449, 519);
            pnFields.TabIndex = 14;
            pnFields.Thickness = 5F;
            // 
            // lbBirthDate
            // 
            lbBirthDate.AutoSize = true;
            lbBirthDate.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbBirthDate.ForeColor = Color.White;
            lbBirthDate.Location = new Point(68, 311);
            lbBirthDate.Margin = new Padding(4, 0, 4, 0);
            lbBirthDate.Name = "lbBirthDate";
            lbBirthDate.Size = new Size(103, 21);
            lbBirthDate.TabIndex = 67;
            lbBirthDate.Text = "Date of Birth";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(62, 341);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(321, 29);
            dtpBirthDate.TabIndex = 66;
            // 
            // lbCivil
            // 
            lbCivil.AutoSize = true;
            lbCivil.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCivil.ForeColor = Color.White;
            lbCivil.Location = new Point(189, 220);
            lbCivil.Margin = new Padding(4, 0, 4, 0);
            lbCivil.Name = "lbCivil";
            lbCivil.Size = new Size(89, 21);
            lbCivil.TabIndex = 65;
            lbCivil.Text = "Civil Status";
            // 
            // cmbxCivil
            // 
            cmbxCivil.Cursor = Cursors.Hand;
            cmbxCivil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxCivil.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxCivil.FormattingEnabled = true;
            cmbxCivil.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxCivil.Location = new Point(185, 250);
            cmbxCivil.Margin = new Padding(4, 3, 4, 3);
            cmbxCivil.Name = "cmbxCivil";
            cmbxCivil.Size = new Size(198, 29);
            cmbxCivil.TabIndex = 64;
            // 
            // lbGender
            // 
            lbGender.AutoSize = true;
            lbGender.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbGender.ForeColor = Color.White;
            lbGender.Location = new Point(68, 220);
            lbGender.Margin = new Padding(4, 0, 4, 0);
            lbGender.Name = "lbGender";
            lbGender.Size = new Size(64, 21);
            lbGender.TabIndex = 62;
            lbGender.Text = "Gender";
            // 
            // cmbxGender
            // 
            cmbxGender.Cursor = Cursors.Hand;
            cmbxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxGender.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxGender.FormattingEnabled = true;
            cmbxGender.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxGender.Location = new Point(64, 250);
            cmbxGender.Margin = new Padding(4, 3, 4, 3);
            cmbxGender.Name = "cmbxGender";
            cmbxGender.Size = new Size(104, 29);
            cmbxGender.TabIndex = 61;
            // 
            // lbJobTitleError
            // 
            lbJobTitleError.AutoSize = true;
            lbJobTitleError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbJobTitleError.ForeColor = Color.Tomato;
            lbJobTitleError.Location = new Point(224, 131);
            lbJobTitleError.Margin = new Padding(4, 0, 4, 0);
            lbJobTitleError.Name = "lbJobTitleError";
            lbJobTitleError.Size = new Size(140, 16);
            lbJobTitleError.TabIndex = 51;
            lbJobTitleError.Text = "The field cannot be blank";
            lbJobTitleError.Visible = false;
            // 
            // lbFieldHeader
            // 
            lbFieldHeader.BackColor = Color.Transparent;
            lbFieldHeader.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbFieldHeader.ForeColor = Color.White;
            lbFieldHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbFieldHeader.Location = new Point(0, 59);
            lbFieldHeader.Margin = new Padding(4, 0, 4, 0);
            lbFieldHeader.Name = "lbFieldHeader";
            lbFieldHeader.Size = new Size(445, 32);
            lbFieldHeader.TabIndex = 15;
            lbFieldHeader.Text = "Add Maintenance Personnel";
            lbFieldHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txbxJobTitle
            // 
            txbxJobTitle.BackColor = Color.White;
            txbxJobTitle.BorderColor = Color.Silver;
            txbxJobTitle.BorderFocusColor = Color.FromArgb(64, 64, 64);
            txbxJobTitle.BorderRadius = 5;
            txbxJobTitle.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxJobTitle.ForeColor = Color.DimGray;
            txbxJobTitle.Location = new Point(62, 151);
            txbxJobTitle.Margin = new Padding(12, 0, 12, 5);
            txbxJobTitle.MaxLength = 100;
            txbxJobTitle.Name = "txbxJobTitle";
            txbxJobTitle.Padding = new Padding(12, 8, 12, 8);
            txbxJobTitle.PlaceholderText = "Name";
            txbxJobTitle.Size = new Size(321, 37);
            txbxJobTitle.TabIndex = 16;
            // 
            // lbJobTitle
            // 
            lbJobTitle.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbJobTitle.ForeColor = Color.White;
            lbJobTitle.Location = new Point(68, 114);
            lbJobTitle.Margin = new Padding(12, 12, 0, 3);
            lbJobTitle.Name = "lbJobTitle";
            lbJobTitle.Size = new Size(237, 33);
            lbJobTitle.TabIndex = 15;
            lbJobTitle.Text = "Job Title";
            lbJobTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // btnAddMainPers
            // 
            btnAddMainPers.Anchor = AnchorStyles.Bottom;
            btnAddMainPers.BackColor = Color.Black;
            btnAddMainPers.Cursor = Cursors.Hand;
            btnAddMainPers.FlatAppearance.BorderSize = 0;
            btnAddMainPers.FlatStyle = FlatStyle.Flat;
            btnAddMainPers.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddMainPers.ForeColor = Color.White;
            btnAddMainPers.Location = new Point(62, 429);
            btnAddMainPers.Margin = new Padding(0);
            btnAddMainPers.Name = "btnAddMainPers";
            btnAddMainPers.Size = new Size(321, 52);
            btnAddMainPers.TabIndex = 13;
            btnAddMainPers.Text = "Add To Maintenance Personnel";
            btnAddMainPers.UseVisualStyleBackColor = false;
            btnAddMainPers.Click += btnAddUser_Click;
            // 
            // AddMainPersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(582, 658);
            Controls.Add(tblpnBody);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "AddMainPersForm";
            RightToLeft = RightToLeft.No;
            Text = "Manage Stock";
            tblpnBody.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnBody.ResumeLayout(false);
            pnFields.ResumeLayout(false);
            pnFields.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Button btnAddMainPers;
        private System.Windows.Forms.Button btnCloseForm;
        private System.Windows.Forms.TableLayoutPanel tblpnBody;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel pnBody;
        private UIElements.RoundedPanel pnFields;
        private UIElements.RoundedTxBx txbxJobTitle;
        private System.Windows.Forms.Label lbJobTitle;
        private System.Windows.Forms.Label lbFieldHeader;
        private System.Windows.Forms.Label lbJobTitleError;
        private Label lbCivil;
        private ComboBox cmbxCivil;
        private Label lbGender;
        private ComboBox cmbxGender;
        private DateTimePicker dtpBirthDate;
        private Label lbBirthDate;
    }
}

