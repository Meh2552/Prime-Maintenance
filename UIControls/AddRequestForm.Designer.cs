namespace PrimeMaintenance
{
    partial class AddRequestForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lbHeader = new Label();
            btnCreateRequest = new Button();
            btnCloseForm = new Button();
            tblpnBody = new TableLayoutPanel();
            pnHeader = new Panel();
            pnBody = new Panel();
            btnRemoveMainPers = new Button();
            btnMainPers = new Button();
            lbMainPersError = new Label();
            lbMainPers = new Label();
            dtgridItemFields = new DataGridView();
            btnRequester = new Button();
            pnFields = new PrimeMaintenance.UIElements.RoundedPanel();
            lbStatusError = new Label();
            lbStatus = new Label();
            cmbxStatus = new ComboBox();
            lbMainTypeError = new Label();
            lbMainType = new Label();
            cmbxMainType = new ComboBox();
            lbDepartmentError = new Label();
            lbDepartment = new Label();
            cmbxDepartment = new ComboBox();
            lbTitleError = new Label();
            lbLocationError = new Label();
            lbTitle = new Label();
            lbLocation = new Label();
            txbxTitle = new PrimeMaintenance.UIElements.RoundedTxBx();
            txbxLocation = new PrimeMaintenance.UIElements.RoundedTxBx();
            txbxRequester = new PrimeMaintenance.UIElements.RoundedTxBx();
            lbRequester = new Label();
            tblpnBody.SuspendLayout();
            pnHeader.SuspendLayout();
            pnBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridItemFields).BeginInit();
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
            lbHeader.Location = new Point(29, 21);
            lbHeader.Margin = new Padding(4, 0, 4, 0);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(172, 28);
            lbHeader.TabIndex = 1;
            lbHeader.Text = "Create Request";
            // 
            // btnCreateRequest
            // 
            btnCreateRequest.Anchor = AnchorStyles.Bottom;
            btnCreateRequest.BackColor = Color.Silver;
            btnCreateRequest.Cursor = Cursors.Hand;
            btnCreateRequest.FlatAppearance.BorderSize = 0;
            btnCreateRequest.FlatStyle = FlatStyle.Flat;
            btnCreateRequest.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateRequest.ForeColor = Color.Black;
            btnCreateRequest.Location = new Point(408, 438);
            btnCreateRequest.Margin = new Padding(0);
            btnCreateRequest.Name = "btnCreateRequest";
            btnCreateRequest.Size = new Size(577, 85);
            btnCreateRequest.TabIndex = 13;
            btnCreateRequest.Text = "Create Request";
            btnCreateRequest.UseMnemonic = false;
            btnCreateRequest.UseVisualStyleBackColor = false;
            btnCreateRequest.Click += btnAddProduct_Click;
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
            btnCloseForm.Location = new Point(888, 0);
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
            tblpnBody.Size = new Size(961, 603);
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
            pnHeader.Size = new Size(961, 80);
            pnHeader.TabIndex = 0;
            pnHeader.MouseDown += pnHeader_MouseDown;
            // 
            // pnBody
            // 
            pnBody.BackColor = Color.FromArgb(22, 35, 26);
            pnBody.Controls.Add(btnRemoveMainPers);
            pnBody.Controls.Add(btnMainPers);
            pnBody.Controls.Add(lbMainPersError);
            pnBody.Controls.Add(lbMainPers);
            pnBody.Controls.Add(dtgridItemFields);
            pnBody.Controls.Add(btnRequester);
            pnBody.Controls.Add(pnFields);
            pnBody.Controls.Add(btnCreateRequest);
            pnBody.Controls.Add(txbxRequester);
            pnBody.Controls.Add(lbRequester);
            pnBody.Dock = DockStyle.Fill;
            pnBody.Location = new Point(0, 80);
            pnBody.Margin = new Padding(0);
            pnBody.Name = "pnBody";
            pnBody.Size = new Size(961, 523);
            pnBody.TabIndex = 1;
            // 
            // btnRemoveMainPers
            // 
            btnRemoveMainPers.Anchor = AnchorStyles.Left;
            btnRemoveMainPers.BackColor = Color.Black;
            btnRemoveMainPers.Cursor = Cursors.Hand;
            btnRemoveMainPers.FlatAppearance.BorderSize = 0;
            btnRemoveMainPers.FlatStyle = FlatStyle.Flat;
            btnRemoveMainPers.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemoveMainPers.ForeColor = Color.Tomato;
            btnRemoveMainPers.Location = new Point(771, 359);
            btnRemoveMainPers.Margin = new Padding(0);
            btnRemoveMainPers.Name = "btnRemoveMainPers";
            btnRemoveMainPers.Size = new Size(142, 34);
            btnRemoveMainPers.TabIndex = 70;
            btnRemoveMainPers.Text = "Remove Selected";
            btnRemoveMainPers.UseVisualStyleBackColor = false;
            btnRemoveMainPers.Click += btnRemoveMainPers_Click;
            // 
            // btnMainPers
            // 
            btnMainPers.Anchor = AnchorStyles.Left;
            btnMainPers.BackColor = Color.Silver;
            btnMainPers.Cursor = Cursors.Hand;
            btnMainPers.FlatAppearance.BorderSize = 0;
            btnMainPers.FlatStyle = FlatStyle.Flat;
            btnMainPers.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMainPers.ForeColor = Color.Black;
            btnMainPers.Location = new Point(478, 359);
            btnMainPers.Margin = new Padding(0);
            btnMainPers.Name = "btnMainPers";
            btnMainPers.Size = new Size(293, 34);
            btnMainPers.TabIndex = 69;
            btnMainPers.Text = "Browse Maintenance Personnel";
            btnMainPers.UseVisualStyleBackColor = false;
            btnMainPers.Click += btnMainPers_Click;
            // 
            // lbMainPersError
            // 
            lbMainPersError.Anchor = AnchorStyles.Bottom;
            lbMainPersError.AutoSize = true;
            lbMainPersError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMainPersError.ForeColor = Color.Tomato;
            lbMainPersError.Location = new Point(658, 149);
            lbMainPersError.Margin = new Padding(4, 0, 4, 0);
            lbMainPersError.Name = "lbMainPersError";
            lbMainPersError.Size = new Size(140, 16);
            lbMainPersError.TabIndex = 67;
            lbMainPersError.Text = "The field cannot be blank";
            lbMainPersError.Visible = false;
            // 
            // lbMainPers
            // 
            lbMainPers.AutoSize = true;
            lbMainPers.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMainPers.ForeColor = Color.WhiteSmoke;
            lbMainPers.Location = new Point(478, 144);
            lbMainPers.Margin = new Padding(4, 0, 4, 0);
            lbMainPers.Name = "lbMainPers";
            lbMainPers.Size = new Size(172, 21);
            lbMainPers.TabIndex = 22;
            lbMainPers.Text = "Maintenance Personnel";
            // 
            // dtgridItemFields
            // 
            dtgridItemFields.AllowUserToAddRows = false;
            dtgridItemFields.AllowUserToDeleteRows = false;
            dtgridItemFields.AllowUserToResizeRows = false;
            dtgridItemFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgridItemFields.BackgroundColor = Color.FromArgb(59, 63, 70);
            dtgridItemFields.BorderStyle = BorderStyle.None;
            dtgridItemFields.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Black;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.NullValue = "0";
            dataGridViewCellStyle1.Padding = new Padding(3, 5, 0, 3);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgridItemFields.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgridItemFields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgridItemFields.EnableHeadersVisualStyles = false;
            dtgridItemFields.GridColor = Color.Black;
            dtgridItemFields.Location = new Point(478, 173);
            dtgridItemFields.Margin = new Padding(29);
            dtgridItemFields.Name = "dtgridItemFields";
            dtgridItemFields.ReadOnly = true;
            dtgridItemFields.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dtgridItemFields.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dtgridItemFields.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 8F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.Silver;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dtgridItemFields.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dtgridItemFields.ScrollBars = ScrollBars.Vertical;
            dtgridItemFields.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgridItemFields.Size = new Size(435, 186);
            dtgridItemFields.TabIndex = 21;
            // 
            // btnRequester
            // 
            btnRequester.Anchor = AnchorStyles.Left;
            btnRequester.BackColor = Color.Silver;
            btnRequester.Cursor = Cursors.Hand;
            btnRequester.FlatAppearance.BorderSize = 0;
            btnRequester.FlatStyle = FlatStyle.Flat;
            btnRequester.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRequester.ForeColor = Color.Black;
            btnRequester.Location = new Point(790, 81);
            btnRequester.Margin = new Padding(4, 3, 4, 3);
            btnRequester.Name = "btnRequester";
            btnRequester.Size = new Size(123, 34);
            btnRequester.TabIndex = 20;
            btnRequester.Text = "Browse";
            btnRequester.UseVisualStyleBackColor = false;
            btnRequester.Click += btnRequester_Click;
            // 
            // pnFields
            // 
            pnFields.BackColor = Color.FromArgb(69, 104, 130);
            pnFields.BorderColor = Color.FromArgb(33, 35, 37);
            pnFields.Controls.Add(lbStatusError);
            pnFields.Controls.Add(lbStatus);
            pnFields.Controls.Add(cmbxStatus);
            pnFields.Controls.Add(lbMainTypeError);
            pnFields.Controls.Add(lbMainType);
            pnFields.Controls.Add(cmbxMainType);
            pnFields.Controls.Add(lbDepartmentError);
            pnFields.Controls.Add(lbDepartment);
            pnFields.Controls.Add(cmbxDepartment);
            pnFields.Controls.Add(lbTitleError);
            pnFields.Controls.Add(lbLocationError);
            pnFields.Controls.Add(lbTitle);
            pnFields.Controls.Add(lbLocation);
            pnFields.Controls.Add(txbxTitle);
            pnFields.Controls.Add(txbxLocation);
            pnFields.ForeColor = Color.Transparent;
            pnFields.Location = new Point(-39, -3);
            pnFields.Margin = new Padding(0);
            pnFields.Name = "pnFields";
            pnFields.Radius = 50;
            pnFields.Size = new Size(473, 534);
            pnFields.TabIndex = 15;
            pnFields.Thickness = 5F;
            // 
            // lbStatusError
            // 
            lbStatusError.Anchor = AnchorStyles.Bottom;
            lbStatusError.AutoSize = true;
            lbStatusError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbStatusError.ForeColor = Color.Tomato;
            lbStatusError.Location = new Point(154, 409);
            lbStatusError.Margin = new Padding(4, 0, 4, 0);
            lbStatusError.Name = "lbStatusError";
            lbStatusError.Size = new Size(140, 16);
            lbStatusError.TabIndex = 66;
            lbStatusError.Text = "The field cannot be blank";
            lbStatusError.Visible = false;
            // 
            // lbStatus
            // 
            lbStatus.Anchor = AnchorStyles.Bottom;
            lbStatus.AutoSize = true;
            lbStatus.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbStatus.ForeColor = Color.White;
            lbStatus.Location = new Point(93, 404);
            lbStatus.Margin = new Padding(4, 0, 4, 0);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(53, 21);
            lbStatus.TabIndex = 65;
            lbStatus.Text = "Status";
            // 
            // cmbxStatus
            // 
            cmbxStatus.Anchor = AnchorStyles.Bottom;
            cmbxStatus.Cursor = Cursors.Hand;
            cmbxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxStatus.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxStatus.FormattingEnabled = true;
            cmbxStatus.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxStatus.Location = new Point(91, 434);
            cmbxStatus.Margin = new Padding(4, 3, 4, 3);
            cmbxStatus.Name = "cmbxStatus";
            cmbxStatus.Size = new Size(334, 29);
            cmbxStatus.TabIndex = 64;
            // 
            // lbMainTypeError
            // 
            lbMainTypeError.Anchor = AnchorStyles.Bottom;
            lbMainTypeError.AutoSize = true;
            lbMainTypeError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMainTypeError.ForeColor = Color.Tomato;
            lbMainTypeError.Location = new Point(236, 321);
            lbMainTypeError.Margin = new Padding(4, 0, 4, 0);
            lbMainTypeError.Name = "lbMainTypeError";
            lbMainTypeError.Size = new Size(140, 16);
            lbMainTypeError.TabIndex = 63;
            lbMainTypeError.Text = "The field cannot be blank";
            lbMainTypeError.Visible = false;
            // 
            // lbMainType
            // 
            lbMainType.Anchor = AnchorStyles.Bottom;
            lbMainType.AutoSize = true;
            lbMainType.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMainType.ForeColor = Color.White;
            lbMainType.Location = new Point(93, 316);
            lbMainType.Margin = new Padding(4, 0, 4, 0);
            lbMainType.Name = "lbMainType";
            lbMainType.Size = new Size(135, 21);
            lbMainType.TabIndex = 62;
            lbMainType.Text = "Maintenance Type";
            // 
            // cmbxMainType
            // 
            cmbxMainType.Anchor = AnchorStyles.Bottom;
            cmbxMainType.Cursor = Cursors.Hand;
            cmbxMainType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxMainType.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbxMainType.FormattingEnabled = true;
            cmbxMainType.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            cmbxMainType.Location = new Point(91, 346);
            cmbxMainType.Margin = new Padding(4, 3, 4, 3);
            cmbxMainType.Name = "cmbxMainType";
            cmbxMainType.Size = new Size(334, 29);
            cmbxMainType.TabIndex = 61;
            // 
            // lbDepartmentError
            // 
            lbDepartmentError.Anchor = AnchorStyles.Bottom;
            lbDepartmentError.AutoSize = true;
            lbDepartmentError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbDepartmentError.ForeColor = Color.Tomato;
            lbDepartmentError.Location = new Point(196, 238);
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
            lbDepartment.Location = new Point(91, 233);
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
            cmbxDepartment.Location = new Point(89, 263);
            cmbxDepartment.Margin = new Padding(4, 3, 4, 3);
            cmbxDepartment.Name = "cmbxDepartment";
            cmbxDepartment.Size = new Size(334, 29);
            cmbxDepartment.TabIndex = 58;
            // 
            // lbTitleError
            // 
            lbTitleError.AutoSize = true;
            lbTitleError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTitleError.ForeColor = Color.Tomato;
            lbTitleError.Location = new Point(196, 60);
            lbTitleError.Margin = new Padding(4, 0, 4, 0);
            lbTitleError.Name = "lbTitleError";
            lbTitleError.Size = new Size(140, 16);
            lbTitleError.TabIndex = 32;
            lbTitleError.Text = "The field cannot be blank";
            lbTitleError.Visible = false;
            // 
            // lbLocationError
            // 
            lbLocationError.AutoSize = true;
            lbLocationError.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLocationError.ForeColor = Color.Tomato;
            lbLocationError.Location = new Point(168, 147);
            lbLocationError.Margin = new Padding(4, 0, 4, 0);
            lbLocationError.Name = "lbLocationError";
            lbLocationError.Size = new Size(140, 16);
            lbLocationError.TabIndex = 31;
            lbLocationError.Text = "The field cannot be blank";
            lbLocationError.Visible = false;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = Color.White;
            lbTitle.Location = new Point(89, 55);
            lbTitle.Margin = new Padding(4, 0, 4, 0);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(99, 21);
            lbTitle.TabIndex = 14;
            lbTitle.Text = "Request Title";
            // 
            // lbLocation
            // 
            lbLocation.AutoSize = true;
            lbLocation.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLocation.ForeColor = Color.White;
            lbLocation.Location = new Point(91, 142);
            lbLocation.Margin = new Padding(4, 0, 4, 0);
            lbLocation.Name = "lbLocation";
            lbLocation.Size = new Size(69, 21);
            lbLocation.TabIndex = 4;
            lbLocation.Text = "Location";
            // 
            // txbxTitle
            // 
            txbxTitle.BackColor = Color.FromArgb(238, 238, 238);
            txbxTitle.Cursor = Cursors.IBeam;
            txbxTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxTitle.ForeColor = Color.FromArgb(64, 64, 64);
            txbxTitle.Location = new Point(85, 84);
            txbxTitle.Margin = new Padding(5);
            txbxTitle.MaxLength = 60;
            txbxTitle.Name = "txbxTitle";
            txbxTitle.Padding = new Padding(12, 8, 12, 8);
            txbxTitle.PlaceholderColor = Color.Gray;
            txbxTitle.PlaceholderText = "ex. Request for maintenance";
            txbxTitle.Size = new Size(338, 34);
            txbxTitle.TabIndex = 0;
            // 
            // txbxLocation
            // 
            txbxLocation.AutocompleteMode = AutoCompleteMode.SuggestAppend;
            txbxLocation.AutocompleteSource = AutoCompleteSource.CustomSource;
            txbxLocation.BackColor = Color.FromArgb(238, 238, 238);
            txbxLocation.Cursor = Cursors.IBeam;
            txbxLocation.Font = new Font("Microsoft YaHei UI", 9F);
            txbxLocation.ForeColor = Color.FromArgb(64, 64, 64);
            txbxLocation.Location = new Point(87, 171);
            txbxLocation.Margin = new Padding(5);
            txbxLocation.MaxLength = 100;
            txbxLocation.Name = "txbxLocation";
            txbxLocation.Padding = new Padding(12, 8, 12, 8);
            txbxLocation.PlaceholderColor = Color.Gray;
            txbxLocation.PlaceholderText = "Location";
            txbxLocation.Size = new Size(338, 34);
            txbxLocation.TabIndex = 1;
            // 
            // txbxRequester
            // 
            txbxRequester.BackColor = Color.FromArgb(238, 238, 238);
            txbxRequester.Cursor = Cursors.IBeam;
            txbxRequester.Font = new Font("Microsoft YaHei UI", 9F);
            txbxRequester.ForeColor = Color.FromArgb(64, 64, 64);
            txbxRequester.Location = new Point(478, 81);
            txbxRequester.Margin = new Padding(5);
            txbxRequester.MaxLength = 9999;
            txbxRequester.Name = "txbxRequester";
            txbxRequester.Padding = new Padding(12, 8, 12, 8);
            txbxRequester.PlaceholderColor = Color.Gray;
            txbxRequester.PlaceholderText = "John Requester";
            txbxRequester.ReadOnly = true;
            txbxRequester.Size = new Size(303, 34);
            txbxRequester.TabIndex = 3;
            // 
            // lbRequester
            // 
            lbRequester.AutoSize = true;
            lbRequester.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbRequester.ForeColor = Color.WhiteSmoke;
            lbRequester.Location = new Point(478, 52);
            lbRequester.Margin = new Padding(4, 0, 4, 0);
            lbRequester.Name = "lbRequester";
            lbRequester.Size = new Size(80, 21);
            lbRequester.TabIndex = 19;
            lbRequester.Text = "Requester";
            // 
            // AddRequestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(961, 603);
            Controls.Add(tblpnBody);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "AddRequestForm";
            Text = "Add Product";
            tblpnBody.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnBody.ResumeLayout(false);
            pnBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridItemFields).EndInit();
            pnFields.ResumeLayout(false);
            pnFields.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Label lbLocation;
        private System.Windows.Forms.Button btnCreateRequest;
        private System.Windows.Forms.Button btnCloseForm;
        private System.Windows.Forms.TableLayoutPanel tblpnBody;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.Panel pnBody;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxLocation;
        private System.Windows.Forms.Label lbTitle;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxTitle;
        private System.Windows.Forms.Label lbRequester;
        private PrimeMaintenance.UIElements.RoundedTxBx txbxRequester;
        private PrimeMaintenance.UIElements.RoundedPanel pnFields;
        private System.Windows.Forms.Label lbGenderError;
        private System.Windows.Forms.Label lbTitleError;
        private System.Windows.Forms.Label lbLocationError;
        private Label lbDepartmentError;
        private Label lbDepartment;
        private ComboBox cmbxDepartment;
        private Label lbStatusError;
        private Label lbStatus;
        private ComboBox cmbxStatus;
        private Label lbMainTypeError;
        private Label lbMainType;
        private ComboBox cmbxMainType;
        private Button btnRequester;
        private Button btnMainPers;
        private Label lbMainPersError;
        private Label lbMainPers;
        private DataGridView dtgridItemFields;
        private Button btnRemoveMainPers;
    }
}

