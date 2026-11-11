namespace PrimeMaintenance
{
    partial class AddUserForm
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
            tblpnAddProduct = new TableLayoutPanel();
            pnHeader = new Panel();
            pnBody = new Panel();
            pnFields = new PrimeMaintenance.UIElements.RoundedPanel();
            lbPersonError = new Label();
            cbAdmin = new CheckBox();
            lbAdmin = new Label();
            lbPasswordError = new Label();
            lbUsernameError = new Label();
            btnHidePass = new Button();
            lbFieldHeader = new Label();
            txbxPassword = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbPassword = new Label();
            lbRole = new Label();
            cmbxPerson = new ComboBox();
            txbxUsername = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbUsername = new Label();
            btnAddUser = new Button();
            toolTip1 = new ToolTip(components);
            tblpnAddProduct.SuspendLayout();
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
            lbHeader.Size = new Size(151, 28);
            lbHeader.TabIndex = 1;
            lbHeader.Text = "Add Account";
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
            btnCloseForm.Location = new Point(439, 0);
            btnCloseForm.Margin = new Padding(4, 3, 4, 3);
            btnCloseForm.Name = "btnCloseForm";
            btnCloseForm.Size = new Size(72, 80);
            btnCloseForm.TabIndex = 14;
            btnCloseForm.Text = "X";
            btnCloseForm.UseVisualStyleBackColor = false;
            // 
            // tblpnAddProduct
            // 
            tblpnAddProduct.ColumnCount = 1;
            tblpnAddProduct.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnAddProduct.Controls.Add(pnHeader, 0, 0);
            tblpnAddProduct.Controls.Add(pnBody, 0, 1);
            tblpnAddProduct.Dock = DockStyle.Fill;
            tblpnAddProduct.Location = new Point(0, 0);
            tblpnAddProduct.Margin = new Padding(0);
            tblpnAddProduct.Name = "tblpnAddProduct";
            tblpnAddProduct.RowCount = 2;
            tblpnAddProduct.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tblpnAddProduct.RowStyles.Add(new RowStyle(SizeType.Percent, 84.63612F));
            tblpnAddProduct.Size = new Size(511, 636);
            tblpnAddProduct.TabIndex = 15;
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
            pnHeader.Size = new Size(511, 80);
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
            pnBody.Size = new Size(511, 556);
            pnBody.TabIndex = 1;
            // 
            // pnFields
            // 
            pnFields.BackColor = Color.FromArgb(69, 104, 130);
            pnFields.BorderColor = Color.FromArgb(69, 104, 130);
            pnFields.Controls.Add(lbPersonError);
            pnFields.Controls.Add(cbAdmin);
            pnFields.Controls.Add(lbAdmin);
            pnFields.Controls.Add(lbPasswordError);
            pnFields.Controls.Add(lbUsernameError);
            pnFields.Controls.Add(btnHidePass);
            pnFields.Controls.Add(lbFieldHeader);
            pnFields.Controls.Add(txbxPassword);
            pnFields.Controls.Add(lbPassword);
            pnFields.Controls.Add(lbRole);
            pnFields.Controls.Add(cmbxPerson);
            pnFields.Controls.Add(txbxUsername);
            pnFields.Controls.Add(lbUsername);
            pnFields.Controls.Add(btnAddUser);
            pnFields.Location = new Point(63, 29);
            pnFields.Margin = new Padding(4, 3, 4, 3);
            pnFields.Name = "pnFields";
            pnFields.Size = new Size(382, 502);
            pnFields.TabIndex = 14;
            pnFields.Thickness = 5F;
            // 
            // lbPersonError
            // 
            lbPersonError.Anchor = AnchorStyles.Bottom;
            lbPersonError.AutoSize = true;
            lbPersonError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbPersonError.ForeColor = Color.Tomato;
            lbPersonError.Location = new Point(158, 285);
            lbPersonError.Margin = new Padding(4, 0, 4, 0);
            lbPersonError.Name = "lbPersonError";
            lbPersonError.Size = new Size(140, 16);
            lbPersonError.TabIndex = 57;
            lbPersonError.Text = "The field cannot be blank";
            lbPersonError.Visible = false;
            // 
            // cbAdmin
            // 
            cbAdmin.AutoSize = true;
            cbAdmin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAdmin.Location = new Point(258, 370);
            cbAdmin.Name = "cbAdmin";
            cbAdmin.Size = new Size(15, 14);
            cbAdmin.TabIndex = 56;
            toolTip1.SetToolTip(cbAdmin, "Has permissions to create user acccounts");
            cbAdmin.UseVisualStyleBackColor = true;
            // 
            // lbAdmin
            // 
            lbAdmin.Anchor = AnchorStyles.Bottom;
            lbAdmin.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbAdmin.ForeColor = Color.White;
            lbAdmin.Location = new Point(112, 352);
            lbAdmin.Margin = new Padding(12, 12, 0, 3);
            lbAdmin.Name = "lbAdmin";
            lbAdmin.Size = new Size(154, 33);
            lbAdmin.TabIndex = 55;
            lbAdmin.Text = "Admin Permissions:";
            lbAdmin.TextAlign = ContentAlignment.BottomLeft;
            toolTip1.SetToolTip(lbAdmin, "Has permissions to create user acccounts");
            // 
            // lbPasswordError
            // 
            lbPasswordError.Anchor = AnchorStyles.Bottom;
            lbPasswordError.AutoSize = true;
            lbPasswordError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbPasswordError.ForeColor = Color.Tomato;
            lbPasswordError.Location = new Point(158, 203);
            lbPasswordError.Margin = new Padding(4, 0, 4, 0);
            lbPasswordError.Name = "lbPasswordError";
            lbPasswordError.Size = new Size(140, 16);
            lbPasswordError.TabIndex = 52;
            lbPasswordError.Text = "The field cannot be blank";
            lbPasswordError.Visible = false;
            // 
            // lbUsernameError
            // 
            lbUsernameError.Anchor = AnchorStyles.Bottom;
            lbUsernameError.AutoSize = true;
            lbUsernameError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbUsernameError.ForeColor = Color.Tomato;
            lbUsernameError.Location = new Point(158, 120);
            lbUsernameError.Margin = new Padding(4, 0, 4, 0);
            lbUsernameError.Name = "lbUsernameError";
            lbUsernameError.Size = new Size(140, 16);
            lbUsernameError.TabIndex = 51;
            lbUsernameError.Text = "The field cannot be blank";
            lbUsernameError.Visible = false;
            // 
            // btnHidePass
            // 
            btnHidePass.Anchor = AnchorStyles.Bottom;
            btnHidePass.BackColor = Color.White;
            btnHidePass.Cursor = Cursors.Hand;
            btnHidePass.FlatAppearance.BorderSize = 0;
            btnHidePass.FlatAppearance.MouseDownBackColor = Color.White;
            btnHidePass.FlatAppearance.MouseOverBackColor = Color.White;
            btnHidePass.FlatStyle = FlatStyle.Flat;
            btnHidePass.Image = Properties.Resources.hideeye;
            btnHidePass.Location = new Point(290, 232);
            btnHidePass.Margin = new Padding(0);
            btnHidePass.Name = "btnHidePass";
            btnHidePass.Size = new Size(35, 29);
            btnHidePass.TabIndex = 47;
            btnHidePass.UseVisualStyleBackColor = false;
            btnHidePass.Click += btnHidePass_Click;
            // 
            // lbFieldHeader
            // 
            lbFieldHeader.AutoSize = true;
            lbFieldHeader.BackColor = Color.Transparent;
            lbFieldHeader.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbFieldHeader.ForeColor = Color.White;
            lbFieldHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbFieldHeader.Location = new Point(96, 46);
            lbFieldHeader.Margin = new Padding(4, 0, 4, 0);
            lbFieldHeader.Name = "lbFieldHeader";
            lbFieldHeader.Size = new Size(182, 32);
            lbFieldHeader.TabIndex = 15;
            lbFieldHeader.Text = "Create Account";
            // 
            // txbxPassword
            // 
            txbxPassword.Anchor = AnchorStyles.Bottom;
            txbxPassword.BackColor = Color.White;
            txbxPassword.BorderColor = Color.Silver;
            txbxPassword.BorderFocusColor = Color.FromArgb(64, 64, 64);
            txbxPassword.BorderRadius = 5;
            txbxPassword.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxPassword.ForeColor = Color.DimGray;
            txbxPassword.Location = new Point(46, 225);
            txbxPassword.Margin = new Padding(12, 0, 12, 5);
            txbxPassword.MaxLength = 20;
            txbxPassword.Name = "txbxPassword";
            txbxPassword.Padding = new Padding(12, 8, 12, 8);
            txbxPassword.PasswordChar = true;
            txbxPassword.PlaceholderText = "Password";
            txbxPassword.Size = new Size(292, 37);
            txbxPassword.TabIndex = 46;
            // 
            // lbPassword
            // 
            lbPassword.Anchor = AnchorStyles.Bottom;
            lbPassword.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbPassword.ForeColor = Color.White;
            lbPassword.Location = new Point(52, 189);
            lbPassword.Margin = new Padding(12, 12, 0, 3);
            lbPassword.Name = "lbPassword";
            lbPassword.Size = new Size(237, 33);
            lbPassword.TabIndex = 45;
            lbPassword.Text = "Password";
            lbPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lbRole
            // 
            lbRole.Anchor = AnchorStyles.Bottom;
            lbRole.AutoSize = true;
            lbRole.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbRole.ForeColor = Color.White;
            lbRole.Location = new Point(52, 285);
            lbRole.Margin = new Padding(4, 0, 4, 0);
            lbRole.Name = "lbRole";
            lbRole.Size = new Size(56, 20);
            lbRole.TabIndex = 44;
            lbRole.Text = "Person";
            // 
            // cmbxPerson
            // 
            cmbxPerson.Anchor = AnchorStyles.Bottom;
            cmbxPerson.Cursor = Cursors.Hand;
            cmbxPerson.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxPerson.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxPerson.FormattingEnabled = true;
            cmbxPerson.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxPerson.Location = new Point(46, 308);
            cmbxPerson.Margin = new Padding(4, 3, 4, 3);
            cmbxPerson.Name = "cmbxPerson";
            cmbxPerson.Size = new Size(292, 29);
            cmbxPerson.TabIndex = 43;
            // 
            // txbxUsername
            // 
            txbxUsername.Anchor = AnchorStyles.Bottom;
            txbxUsername.BackColor = Color.White;
            txbxUsername.BorderColor = Color.Silver;
            txbxUsername.BorderFocusColor = Color.FromArgb(64, 64, 64);
            txbxUsername.BorderRadius = 5;
            txbxUsername.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxUsername.ForeColor = Color.DimGray;
            txbxUsername.Location = new Point(46, 142);
            txbxUsername.Margin = new Padding(12, 0, 12, 5);
            txbxUsername.MaxLength = 20;
            txbxUsername.Name = "txbxUsername";
            txbxUsername.Padding = new Padding(12, 8, 12, 8);
            txbxUsername.PlaceholderText = "Username";
            txbxUsername.Size = new Size(292, 37);
            txbxUsername.TabIndex = 16;
            // 
            // lbUsername
            // 
            lbUsername.Anchor = AnchorStyles.Bottom;
            lbUsername.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbUsername.ForeColor = Color.White;
            lbUsername.Location = new Point(52, 105);
            lbUsername.Margin = new Padding(12, 12, 0, 3);
            lbUsername.Name = "lbUsername";
            lbUsername.Size = new Size(237, 33);
            lbUsername.TabIndex = 15;
            lbUsername.Text = "Username";
            lbUsername.TextAlign = ContentAlignment.BottomLeft;
            // 
            // btnAddUser
            // 
            btnAddUser.Anchor = AnchorStyles.Bottom;
            btnAddUser.BackColor = Color.Black;
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(46, 419);
            btnAddUser.Margin = new Padding(0);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(292, 52);
            btnAddUser.TabIndex = 13;
            btnAddUser.Text = "Create New User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(511, 636);
            Controls.Add(tblpnAddProduct);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "AddUserForm";
            RightToLeft = RightToLeft.No;
            Text = "Manage Stock";
            tblpnAddProduct.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnBody.ResumeLayout(false);
            pnFields.ResumeLayout(false);
            pnFields.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnCloseForm;
        private System.Windows.Forms.TableLayoutPanel tblpnAddProduct;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.Label lbRole;
        private System.Windows.Forms.ComboBox cmbxPerson;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel pnBody;
        private UIElements.RoundedPanel pnFields;
        private UIElements.RoundedTxBx txbxPassword;
        private System.Windows.Forms.Label lbPassword;
        private UIElements.RoundedTxBx txbxUsername;
        private System.Windows.Forms.Label lbUsername;
        private System.Windows.Forms.Label lbFieldHeader;
        private System.Windows.Forms.Button btnHidePass;
        private System.Windows.Forms.Label lbPasswordError;
        private System.Windows.Forms.Label lbUsernameError;
        private CheckBox cbAdmin;
        private Label lbAdmin;
        private Label lbPersonError;
    }
}

