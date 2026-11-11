namespace PrimeMaintenance
{
    partial class EditDepartmentForm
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
            label1 = new Label();
            txbxDescription = new RichTextBox();
            lbLocationError = new Label();
            lbNameError = new Label();
            lbFieldHeader = new Label();
            txbxLocation = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbLocation = new Label();
            txbxName = new PrimeMaintenance.UIElements.RoundedTxBx();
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
            lbHeader.Size = new Size(188, 28);
            lbHeader.TabIndex = 1;
            lbHeader.Text = "Edit Department";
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
            btnCloseForm.Location = new Point(618, 0);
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
            tblpnAddProduct.Size = new Size(690, 660);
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
            pnHeader.Size = new Size(690, 80);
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
            pnBody.Size = new Size(690, 580);
            pnBody.TabIndex = 1;
            // 
            // pnFields
            // 
            pnFields.BackColor = Color.FromArgb(69, 104, 130);
            pnFields.BorderColor = Color.FromArgb(69, 104, 130);
            pnFields.Controls.Add(label1);
            pnFields.Controls.Add(txbxDescription);
            pnFields.Controls.Add(lbLocationError);
            pnFields.Controls.Add(lbNameError);
            pnFields.Controls.Add(lbFieldHeader);
            pnFields.Controls.Add(txbxLocation);
            pnFields.Controls.Add(lbLocation);
            pnFields.Controls.Add(txbxName);
            pnFields.Controls.Add(lbUsername);
            pnFields.Controls.Add(btnAddUser);
            pnFields.Location = new Point(63, 29);
            pnFields.Margin = new Padding(4, 3, 4, 3);
            pnFields.Name = "pnFields";
            pnFields.Size = new Size(556, 524);
            pnFields.TabIndex = 14;
            pnFields.Thickness = 5F;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom;
            label1.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(60, 265);
            label1.Margin = new Padding(12, 12, 0, 3);
            label1.Name = "label1";
            label1.Size = new Size(237, 33);
            label1.TabIndex = 54;
            label1.Text = "Description";
            label1.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txbxDescription
            // 
            txbxDescription.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxDescription.Location = new Point(54, 304);
            txbxDescription.Name = "txbxDescription";
            txbxDescription.Size = new Size(442, 106);
            txbxDescription.TabIndex = 53;
            txbxDescription.Text = "";
            // 
            // lbLocationError
            // 
            lbLocationError.Anchor = AnchorStyles.Bottom;
            lbLocationError.AutoSize = true;
            lbLocationError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLocationError.ForeColor = Color.Tomato;
            lbLocationError.Location = new Point(339, 189);
            lbLocationError.Margin = new Padding(4, 0, 4, 0);
            lbLocationError.Name = "lbLocationError";
            lbLocationError.Size = new Size(140, 16);
            lbLocationError.TabIndex = 52;
            lbLocationError.Text = "The field cannot be blank";
            lbLocationError.Visible = false;
            // 
            // lbNameError
            // 
            lbNameError.Anchor = AnchorStyles.Bottom;
            lbNameError.AutoSize = true;
            lbNameError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNameError.ForeColor = Color.Tomato;
            lbNameError.Location = new Point(339, 106);
            lbNameError.Margin = new Padding(4, 0, 4, 0);
            lbNameError.Name = "lbNameError";
            lbNameError.Size = new Size(140, 16);
            lbNameError.TabIndex = 51;
            lbNameError.Text = "The field cannot be blank";
            lbNameError.Visible = false;
            // 
            // lbFieldHeader
            // 
            lbFieldHeader.BackColor = Color.Transparent;
            lbFieldHeader.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbFieldHeader.ForeColor = Color.White;
            lbFieldHeader.ImageAlign = ContentAlignment.MiddleLeft;
            lbFieldHeader.Location = new Point(0, 35);
            lbFieldHeader.Margin = new Padding(4, 0, 4, 0);
            lbFieldHeader.Name = "lbFieldHeader";
            lbFieldHeader.Size = new Size(556, 32);
            lbFieldHeader.TabIndex = 15;
            lbFieldHeader.Text = "Edit Department";
            lbFieldHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txbxLocation
            // 
            txbxLocation.Anchor = AnchorStyles.Bottom;
            txbxLocation.BackColor = Color.White;
            txbxLocation.BorderColor = Color.Silver;
            txbxLocation.BorderFocusColor = Color.FromArgb(64, 64, 64);
            txbxLocation.BorderRadius = 5;
            txbxLocation.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxLocation.ForeColor = Color.DimGray;
            txbxLocation.Location = new Point(54, 209);
            txbxLocation.Margin = new Padding(12, 0, 12, 5);
            txbxLocation.MaxLength = 100;
            txbxLocation.Name = "txbxLocation";
            txbxLocation.Padding = new Padding(12, 8, 12, 8);
            txbxLocation.PlaceholderText = "Location";
            txbxLocation.Size = new Size(442, 37);
            txbxLocation.TabIndex = 46;
            // 
            // lbLocation
            // 
            lbLocation.Anchor = AnchorStyles.Bottom;
            lbLocation.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbLocation.ForeColor = Color.White;
            lbLocation.Location = new Point(60, 173);
            lbLocation.Margin = new Padding(12, 12, 0, 3);
            lbLocation.Name = "lbLocation";
            lbLocation.Size = new Size(237, 33);
            lbLocation.TabIndex = 45;
            lbLocation.Text = "Location";
            lbLocation.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txbxName
            // 
            txbxName.Anchor = AnchorStyles.Bottom;
            txbxName.BackColor = Color.White;
            txbxName.BorderColor = Color.Silver;
            txbxName.BorderFocusColor = Color.FromArgb(64, 64, 64);
            txbxName.BorderRadius = 5;
            txbxName.Font = new Font("Microsoft YaHei UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxName.ForeColor = Color.DimGray;
            txbxName.Location = new Point(54, 126);
            txbxName.Margin = new Padding(12, 0, 12, 5);
            txbxName.MaxLength = 60;
            txbxName.Name = "txbxName";
            txbxName.Padding = new Padding(12, 8, 12, 8);
            txbxName.PlaceholderText = "Name";
            txbxName.Size = new Size(442, 37);
            txbxName.TabIndex = 16;
            // 
            // lbUsername
            // 
            lbUsername.Anchor = AnchorStyles.Bottom;
            lbUsername.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold);
            lbUsername.ForeColor = Color.White;
            lbUsername.Location = new Point(60, 89);
            lbUsername.Margin = new Padding(12, 12, 0, 3);
            lbUsername.Name = "lbUsername";
            lbUsername.Size = new Size(237, 33);
            lbUsername.TabIndex = 15;
            lbUsername.Text = "Name";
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
            btnAddUser.Location = new Point(54, 442);
            btnAddUser.Margin = new Padding(0);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(442, 52);
            btnAddUser.TabIndex = 13;
            btnAddUser.Text = "Confirm Department Changes";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // EditDepartmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(690, 660);
            Controls.Add(tblpnAddProduct);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "EditDepartmentForm";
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
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel pnBody;
        private UIElements.RoundedPanel pnFields;
        private UIElements.RoundedTxBx txbxLocation;
        private System.Windows.Forms.Label lbLocation;
        private UIElements.RoundedTxBx txbxName;
        private System.Windows.Forms.Label lbUsername;
        private System.Windows.Forms.Label lbFieldHeader;
        private System.Windows.Forms.Label lbLocationError;
        private System.Windows.Forms.Label lbNameError;
        private RichTextBox txbxDescription;
        private Label label1;
    }
}

