namespace PrimeMaintenance
{
    partial class EditRequesterForm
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
            lbHeader = new Label();
            btnConfirmChanges = new Button();
            btnCloseForm = new Button();
            tblpnBody = new TableLayoutPanel();
            pnHeader = new Panel();
            pnBody = new Panel();
            lbContactInfoError = new Label();
            lbDisclaimer = new Label();
            pnFields = new PrimeMaintenance.UIElements.RoundedPanel();
            lbDepartmentError = new Label();
            lbDepartment = new Label();
            cmbxDepartment = new ComboBox();
            lbFirstNameError = new Label();
            lbMiddleNameError = new Label();
            lbLastNameError = new Label();
            lbFirstName = new Label();
            lbLastName = new Label();
            txbxLastName = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbMiddleName = new Label();
            txbxFirstName = new PrimeMaintenance.UIElements.RoundedTxBx();
            txbxMiddleName = new PrimeMaintenance.UIElements.RoundedTxBx();
            roundedPanel2 = new PrimeMaintenance.UIElements.RoundedPanel();
            txbxEmail = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbEmail = new Label();
            txbxLandlineNo = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbLandlineNo = new Label();
            txbxMobileNo = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbMobileNo = new Label();
            lbContactInfo = new Label();
            tblpnBody.SuspendLayout();
            pnHeader.SuspendLayout();
            pnBody.SuspendLayout();
            pnFields.SuspendLayout();
            roundedPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // lbHeader
            // 
            lbHeader.AutoSize = true;
            lbHeader.BackColor = SystemColors.Desktop;
            lbHeader.Font = new Font("Microsoft YaHei UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeader.ForeColor = Color.FromArgb(210, 193, 182);
            lbHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbHeader.Location = new Point(29, 21);
            lbHeader.Margin = new Padding(4, 0, 4, 0);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(166, 28);
            lbHeader.TabIndex = 1;
            lbHeader.Text = "Edit Requester";
            // 
            // btnConfirmChanges
            // 
            btnConfirmChanges.Anchor = AnchorStyles.Bottom;
            btnConfirmChanges.BackColor = Color.Silver;
            btnConfirmChanges.Cursor = Cursors.Hand;
            btnConfirmChanges.FlatAppearance.BorderSize = 0;
            btnConfirmChanges.FlatStyle = FlatStyle.Flat;
            btnConfirmChanges.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmChanges.ForeColor = Color.Black;
            btnConfirmChanges.Location = new Point(385, 438);
            btnConfirmChanges.Margin = new Padding(0);
            btnConfirmChanges.Name = "btnConfirmChanges";
            btnConfirmChanges.Size = new Size(538, 85);
            btnConfirmChanges.TabIndex = 13;
            btnConfirmChanges.Text = "Confirm Changes";
            btnConfirmChanges.UseMnemonic = false;
            btnConfirmChanges.UseVisualStyleBackColor = false;
            btnConfirmChanges.Click += btnAddProduct_Click;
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
            btnCloseForm.Location = new Point(806, 0);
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
            tblpnBody.Size = new Size(879, 603);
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
            pnHeader.Size = new Size(879, 80);
            pnHeader.TabIndex = 0;
            pnHeader.MouseDown += pnHeader_MouseDown;
            // 
            // pnBody
            // 
            pnBody.BackColor = Color.FromArgb(22, 35, 26);
            pnBody.Controls.Add(lbContactInfoError);
            pnBody.Controls.Add(lbDisclaimer);
            pnBody.Controls.Add(pnFields);
            pnBody.Controls.Add(btnConfirmChanges);
            pnBody.Controls.Add(roundedPanel2);
            pnBody.Controls.Add(lbContactInfo);
            pnBody.Dock = DockStyle.Fill;
            pnBody.Location = new Point(0, 80);
            pnBody.Margin = new Padding(0);
            pnBody.Name = "pnBody";
            pnBody.Size = new Size(879, 523);
            pnBody.TabIndex = 1;
            // 
            // lbContactInfoError
            // 
            lbContactInfoError.AutoSize = true;
            lbContactInfoError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbContactInfoError.ForeColor = Color.Tomato;
            lbContactInfoError.Location = new Point(645, 38);
            lbContactInfoError.Margin = new Padding(4, 0, 4, 0);
            lbContactInfoError.Name = "lbContactInfoError";
            lbContactInfoError.Size = new Size(169, 16);
            lbContactInfoError.TabIndex = 33;
            lbContactInfoError.Text = "At least one field must be filled";
            lbContactInfoError.Visible = false;
            // 
            // lbDisclaimer
            // 
            lbDisclaimer.AutoSize = true;
            lbDisclaimer.Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbDisclaimer.ForeColor = Color.WhiteSmoke;
            lbDisclaimer.Location = new Point(510, 372);
            lbDisclaimer.Margin = new Padding(4, 0, 4, 0);
            lbDisclaimer.Name = "lbDisclaimer";
            lbDisclaimer.Size = new Size(232, 15);
            lbDisclaimer.TabIndex = 33;
            lbDisclaimer.Text = "*At least one form of contact must be filled";
            // 
            // pnFields
            // 
            pnFields.BackColor = Color.FromArgb(69, 104, 130);
            pnFields.BorderColor = Color.FromArgb(33, 35, 37);
            pnFields.Controls.Add(lbDepartmentError);
            pnFields.Controls.Add(lbDepartment);
            pnFields.Controls.Add(cmbxDepartment);
            pnFields.Controls.Add(lbFirstNameError);
            pnFields.Controls.Add(lbMiddleNameError);
            pnFields.Controls.Add(lbLastNameError);
            pnFields.Controls.Add(lbFirstName);
            pnFields.Controls.Add(lbLastName);
            pnFields.Controls.Add(txbxLastName);
            pnFields.Controls.Add(lbMiddleName);
            pnFields.Controls.Add(txbxFirstName);
            pnFields.Controls.Add(txbxMiddleName);
            pnFields.ForeColor = Color.Transparent;
            pnFields.Location = new Point(-39, -3);
            pnFields.Margin = new Padding(0);
            pnFields.Name = "pnFields";
            pnFields.Radius = 50;
            pnFields.Size = new Size(473, 534);
            pnFields.TabIndex = 15;
            pnFields.Thickness = 5F;
            // 
            // lbDepartmentError
            // 
            lbDepartmentError.Anchor = AnchorStyles.Bottom;
            lbDepartmentError.AutoSize = true;
            lbDepartmentError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbDepartmentError.ForeColor = Color.Tomato;
            lbDepartmentError.Location = new Point(196, 364);
            lbDepartmentError.Margin = new Padding(4, 0, 4, 0);
            lbDepartmentError.Name = "lbDepartmentError";
            lbDepartmentError.Size = new Size(140, 16);
            lbDepartmentError.TabIndex = 60;
            lbDepartmentError.Text = "The field cannot be blank";
            lbDepartmentError.Visible = false;
            // 
            // lbDepartment
            // 
            lbDepartment.Anchor = AnchorStyles.Bottom;
            lbDepartment.AutoSize = true;
            lbDepartment.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbDepartment.ForeColor = Color.White;
            lbDepartment.Location = new Point(95, 359);
            lbDepartment.Margin = new Padding(4, 0, 4, 0);
            lbDepartment.Name = "lbDepartment";
            lbDepartment.Size = new Size(93, 21);
            lbDepartment.TabIndex = 59;
            lbDepartment.Text = "Department";
            // 
            // cmbxDepartment
            // 
            cmbxDepartment.Anchor = AnchorStyles.Bottom;
            cmbxDepartment.Cursor = Cursors.Hand;
            cmbxDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxDepartment.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxDepartment.FormattingEnabled = true;
            cmbxDepartment.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxDepartment.Location = new Point(91, 389);
            cmbxDepartment.Margin = new Padding(4, 3, 4, 3);
            cmbxDepartment.Name = "cmbxDepartment";
            cmbxDepartment.Size = new Size(334, 29);
            cmbxDepartment.TabIndex = 58;
            // 
            // lbFirstNameError
            // 
            lbFirstNameError.AutoSize = true;
            lbFirstNameError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbFirstNameError.ForeColor = Color.Tomato;
            lbFirstNameError.Location = new Point(183, 57);
            lbFirstNameError.Margin = new Padding(4, 0, 4, 0);
            lbFirstNameError.Name = "lbFirstNameError";
            lbFirstNameError.Size = new Size(140, 16);
            lbFirstNameError.TabIndex = 32;
            lbFirstNameError.Text = "The field cannot be blank";
            lbFirstNameError.Visible = false;
            // 
            // lbMiddleNameError
            // 
            lbMiddleNameError.AutoSize = true;
            lbMiddleNameError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMiddleNameError.ForeColor = Color.Tomato;
            lbMiddleNameError.Location = new Point(201, 161);
            lbMiddleNameError.Margin = new Padding(4, 0, 4, 0);
            lbMiddleNameError.Name = "lbMiddleNameError";
            lbMiddleNameError.Size = new Size(140, 16);
            lbMiddleNameError.TabIndex = 31;
            lbMiddleNameError.Text = "The field cannot be blank";
            lbMiddleNameError.Visible = false;
            // 
            // lbLastNameError
            // 
            lbLastNameError.AutoSize = true;
            lbLastNameError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLastNameError.ForeColor = Color.Tomato;
            lbLastNameError.Location = new Point(183, 261);
            lbLastNameError.Margin = new Padding(4, 0, 4, 0);
            lbLastNameError.Name = "lbLastNameError";
            lbLastNameError.Size = new Size(140, 16);
            lbLastNameError.TabIndex = 30;
            lbLastNameError.Text = "The field cannot be blank";
            lbLastNameError.Visible = false;
            // 
            // lbFirstName
            // 
            lbFirstName.AutoSize = true;
            lbFirstName.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbFirstName.ForeColor = Color.White;
            lbFirstName.Location = new Point(89, 52);
            lbFirstName.Margin = new Padding(4, 0, 4, 0);
            lbFirstName.Name = "lbFirstName";
            lbFirstName.Size = new Size(86, 21);
            lbFirstName.TabIndex = 14;
            lbFirstName.Text = "First Name";
            // 
            // lbLastName
            // 
            lbLastName.AutoSize = true;
            lbLastName.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLastName.ForeColor = Color.WhiteSmoke;
            lbLastName.Location = new Point(91, 256);
            lbLastName.Margin = new Padding(4, 0, 4, 0);
            lbLastName.Name = "lbLastName";
            lbLastName.Size = new Size(84, 21);
            lbLastName.TabIndex = 17;
            lbLastName.Text = "Last Name";
            // 
            // txbxLastName
            // 
            txbxLastName.AutocompleteMode = AutoCompleteMode.SuggestAppend;
            txbxLastName.AutocompleteSource = AutoCompleteSource.CustomSource;
            txbxLastName.BackColor = Color.FromArgb(238, 238, 238);
            txbxLastName.Cursor = Cursors.IBeam;
            txbxLastName.Font = new Font("Microsoft YaHei UI", 9F);
            txbxLastName.ForeColor = Color.FromArgb(64, 64, 64);
            txbxLastName.Location = new Point(87, 285);
            txbxLastName.Margin = new Padding(5);
            txbxLastName.MaxLength = 50;
            txbxLastName.Name = "txbxLastName";
            txbxLastName.Padding = new Padding(12, 8, 12, 8);
            txbxLastName.PlaceholderColor = Color.Gray;
            txbxLastName.PlaceholderText = "Last Name";
            txbxLastName.Size = new Size(338, 34);
            txbxLastName.TabIndex = 2;
            // 
            // lbMiddleName
            // 
            lbMiddleName.AutoSize = true;
            lbMiddleName.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMiddleName.ForeColor = Color.White;
            lbMiddleName.Location = new Point(89, 156);
            lbMiddleName.Margin = new Padding(4, 0, 4, 0);
            lbMiddleName.Name = "lbMiddleName";
            lbMiddleName.Size = new Size(104, 21);
            lbMiddleName.TabIndex = 4;
            lbMiddleName.Text = "Middle Name";
            // 
            // txbxFirstName
            // 
            txbxFirstName.BackColor = Color.FromArgb(238, 238, 238);
            txbxFirstName.Cursor = Cursors.IBeam;
            txbxFirstName.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxFirstName.ForeColor = Color.FromArgb(64, 64, 64);
            txbxFirstName.Location = new Point(85, 81);
            txbxFirstName.Margin = new Padding(5);
            txbxFirstName.MaxLength = 50;
            txbxFirstName.Name = "txbxFirstName";
            txbxFirstName.Padding = new Padding(12, 8, 12, 8);
            txbxFirstName.PlaceholderColor = Color.Gray;
            txbxFirstName.PlaceholderText = "First Name";
            txbxFirstName.Size = new Size(338, 34);
            txbxFirstName.TabIndex = 0;
            // 
            // txbxMiddleName
            // 
            txbxMiddleName.AutocompleteMode = AutoCompleteMode.SuggestAppend;
            txbxMiddleName.AutocompleteSource = AutoCompleteSource.CustomSource;
            txbxMiddleName.BackColor = Color.FromArgb(238, 238, 238);
            txbxMiddleName.Cursor = Cursors.IBeam;
            txbxMiddleName.Font = new Font("Microsoft YaHei UI", 9F);
            txbxMiddleName.ForeColor = Color.FromArgb(64, 64, 64);
            txbxMiddleName.Location = new Point(85, 185);
            txbxMiddleName.Margin = new Padding(5);
            txbxMiddleName.MaxLength = 50;
            txbxMiddleName.Name = "txbxMiddleName";
            txbxMiddleName.Padding = new Padding(12, 8, 12, 8);
            txbxMiddleName.PlaceholderColor = Color.Gray;
            txbxMiddleName.PlaceholderText = "Middle Name";
            txbxMiddleName.Size = new Size(338, 34);
            txbxMiddleName.TabIndex = 1;
            // 
            // roundedPanel2
            // 
            roundedPanel2.Controls.Add(txbxEmail);
            roundedPanel2.Controls.Add(lbEmail);
            roundedPanel2.Controls.Add(txbxLandlineNo);
            roundedPanel2.Controls.Add(lbLandlineNo);
            roundedPanel2.Controls.Add(txbxMobileNo);
            roundedPanel2.Controls.Add(lbMobileNo);
            roundedPanel2.Location = new Point(488, 69);
            roundedPanel2.Margin = new Padding(4, 3, 4, 3);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Radius = 1;
            roundedPanel2.Size = new Size(335, 300);
            roundedPanel2.TabIndex = 20;
            roundedPanel2.Thickness = 2F;
            // 
            // txbxEmail
            // 
            txbxEmail.BackColor = Color.FromArgb(238, 238, 238);
            txbxEmail.Cursor = Cursors.IBeam;
            txbxEmail.Font = new Font("Microsoft YaHei UI", 9F);
            txbxEmail.ForeColor = Color.FromArgb(64, 64, 64);
            txbxEmail.Location = new Point(22, 233);
            txbxEmail.Margin = new Padding(5);
            txbxEmail.MaxLength = 320;
            txbxEmail.Name = "txbxEmail";
            txbxEmail.Padding = new Padding(12, 8, 12, 8);
            txbxEmail.PlaceholderColor = Color.Gray;
            txbxEmail.PlaceholderText = "ex. example@email.com";
            txbxEmail.Size = new Size(288, 34);
            txbxEmail.TabIndex = 24;
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbEmail.ForeColor = Color.WhiteSmoke;
            lbEmail.Location = new Point(27, 204);
            lbEmail.Margin = new Padding(4, 0, 4, 0);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(48, 21);
            lbEmail.TabIndex = 25;
            lbEmail.Text = "Email";
            // 
            // txbxLandlineNo
            // 
            txbxLandlineNo.BackColor = Color.FromArgb(238, 238, 238);
            txbxLandlineNo.Cursor = Cursors.IBeam;
            txbxLandlineNo.Font = new Font("Microsoft YaHei UI", 9F);
            txbxLandlineNo.ForeColor = Color.FromArgb(64, 64, 64);
            txbxLandlineNo.Location = new Point(22, 145);
            txbxLandlineNo.Margin = new Padding(5);
            txbxLandlineNo.MaxLength = 15;
            txbxLandlineNo.Name = "txbxLandlineNo";
            txbxLandlineNo.Padding = new Padding(12, 8, 12, 8);
            txbxLandlineNo.PlaceholderColor = Color.Gray;
            txbxLandlineNo.PlaceholderText = "ex. 549-1234";
            txbxLandlineNo.Size = new Size(288, 34);
            txbxLandlineNo.TabIndex = 21;
            // 
            // lbLandlineNo
            // 
            lbLandlineNo.AutoSize = true;
            lbLandlineNo.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLandlineNo.ForeColor = Color.WhiteSmoke;
            lbLandlineNo.Location = new Point(27, 113);
            lbLandlineNo.Margin = new Padding(4, 0, 4, 0);
            lbLandlineNo.Name = "lbLandlineNo";
            lbLandlineNo.Size = new Size(97, 21);
            lbLandlineNo.TabIndex = 22;
            lbLandlineNo.Text = "Landline No.";
            // 
            // txbxMobileNo
            // 
            txbxMobileNo.BackColor = Color.FromArgb(238, 238, 238);
            txbxMobileNo.Cursor = Cursors.IBeam;
            txbxMobileNo.Font = new Font("Microsoft YaHei UI", 9F);
            txbxMobileNo.ForeColor = Color.FromArgb(64, 64, 64);
            txbxMobileNo.Location = new Point(22, 54);
            txbxMobileNo.Margin = new Padding(5);
            txbxMobileNo.MaxLength = 15;
            txbxMobileNo.Name = "txbxMobileNo";
            txbxMobileNo.Padding = new Padding(12, 8, 12, 8);
            txbxMobileNo.PlaceholderColor = Color.Gray;
            txbxMobileNo.PlaceholderText = "ex. 0999999999";
            txbxMobileNo.Size = new Size(288, 34);
            txbxMobileNo.TabIndex = 3;
            // 
            // lbMobileNo
            // 
            lbMobileNo.AutoSize = true;
            lbMobileNo.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMobileNo.ForeColor = Color.WhiteSmoke;
            lbMobileNo.Location = new Point(27, 25);
            lbMobileNo.Margin = new Padding(4, 0, 4, 0);
            lbMobileNo.Name = "lbMobileNo";
            lbMobileNo.Size = new Size(86, 21);
            lbMobileNo.TabIndex = 19;
            lbMobileNo.Text = "Mobile No.";
            // 
            // lbContactInfo
            // 
            lbContactInfo.AutoSize = true;
            lbContactInfo.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbContactInfo.ForeColor = Color.WhiteSmoke;
            lbContactInfo.Location = new Point(488, 33);
            lbContactInfo.Margin = new Padding(4, 0, 4, 0);
            lbContactInfo.Name = "lbContactInfo";
            lbContactInfo.Size = new Size(149, 21);
            lbContactInfo.TabIndex = 21;
            lbContactInfo.Text = "Contact Information";
            // 
            // EditRequesterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(879, 603);
            Controls.Add(tblpnBody);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "EditRequesterForm";
            Text = "Add Product";
            tblpnBody.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnBody.ResumeLayout(false);
            pnBody.PerformLayout();
            pnFields.ResumeLayout(false);
            pnFields.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            roundedPanel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Label lbMiddleName;
        private System.Windows.Forms.Button btnConfirmChanges;
        private System.Windows.Forms.Button btnCloseForm;
        private System.Windows.Forms.TableLayoutPanel tblpnBody;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.Panel pnBody;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxMiddleName;
        private System.Windows.Forms.Label lbFirstName;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxFirstName;
        private System.Windows.Forms.Label lbLastName;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxLastName;
        private System.Windows.Forms.Label lbMobileNo;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxMobileNo;
        private PrimeMaintenance.UIElements.RoundedPanel pnFields;
        private PrimeMaintenance.UIElements.RoundedPanel roundedPanel2;
        private System.Windows.Forms.Label lbContactInfo;
        private System.Windows.Forms.Label lbGenderError;
        private System.Windows.Forms.Label lbFirstNameError;
        private System.Windows.Forms.Label lbMiddleNameError;
        private System.Windows.Forms.Label lbLastNameError;
        private System.Windows.Forms.Label lbDisclaimer;
        private UIElements.RoundedTxBx txbxEmail;
        private System.Windows.Forms.Label lbEmail;
        private UIElements.RoundedTxBx txbxLandlineNo;
        private System.Windows.Forms.Label lbLandlineNo;
        private Label lbContactInfoError;
        private Label lbDepartmentError;
        private Label lbDepartment;
        private ComboBox cmbxDepartment;
    }
}

