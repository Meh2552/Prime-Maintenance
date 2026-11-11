namespace PrimeMaintenance
{
    partial class PersManager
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tblpnHeader = new TableLayoutPanel();
            pnHeader = new Panel();
            btnHome = new Button();
            btnReload = new Button();
            btnSearch = new Button();
            txbxSearch = new PrimeMaintenance.UIElements.RoundedTxBx();
            tblpnSideInfo = new TableLayoutPanel();
            tblpnSideInfoLayout = new TableLayoutPanel();
            pnSideInfo = new Panel();
            txbxProductInfoSI = new TextBox();
            btnCloseSideInfo = new Button();
            lbCaptionSI = new Label();
            pnSideInfoButtons = new Panel();
            btnDeleteMainPers = new Button();
            btnEditMainPers = new Button();
            btnMainPers = new Button();
            btnDeleteSelected = new Button();
            btnEditSelected = new Button();
            pnDeptMain = new Panel();
            rbtnAll = new RadioButton();
            rbtnMainPers = new RadioButton();
            btnCreate = new Button();
            dtgridPersFields = new DataGridView();
            toolTip1 = new ToolTip(components);
            tblpnHeader.SuspendLayout();
            pnHeader.SuspendLayout();
            tblpnSideInfo.SuspendLayout();
            tblpnSideInfoLayout.SuspendLayout();
            pnSideInfo.SuspendLayout();
            pnSideInfoButtons.SuspendLayout();
            pnDeptMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridPersFields).BeginInit();
            SuspendLayout();
            // 
            // tblpnHeader
            // 
            tblpnHeader.ColumnCount = 1;
            tblpnHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnHeader.Controls.Add(pnHeader, 0, 0);
            tblpnHeader.Controls.Add(tblpnSideInfo, 0, 1);
            tblpnHeader.Dock = DockStyle.Fill;
            tblpnHeader.Location = new Point(0, 0);
            tblpnHeader.Margin = new Padding(0);
            tblpnHeader.Name = "tblpnHeader";
            tblpnHeader.RowCount = 2;
            tblpnHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            tblpnHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnHeader.Size = new Size(1073, 779);
            tblpnHeader.TabIndex = 0;
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Black;
            pnHeader.Controls.Add(btnHome);
            pnHeader.Controls.Add(btnReload);
            pnHeader.Controls.Add(btnSearch);
            pnHeader.Controls.Add(txbxSearch);
            pnHeader.Dock = DockStyle.Fill;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Margin = new Padding(0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(1073, 69);
            pnHeader.TabIndex = 0;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Transparent;
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Image = Properties.Resources.home;
            btnHome.Location = new Point(15, 3);
            btnHome.Margin = new Padding(4, 3, 4, 3);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(47, 66);
            btnHome.TabIndex = 6;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnReload
            // 
            btnReload.BackColor = Color.Transparent;
            btnReload.Cursor = Cursors.Hand;
            btnReload.FlatAppearance.BorderSize = 0;
            btnReload.FlatStyle = FlatStyle.Flat;
            btnReload.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReload.ForeColor = Color.White;
            btnReload.Image = Properties.Resources.refresh;
            btnReload.Location = new Point(69, 3);
            btnReload.Margin = new Padding(4, 3, 4, 3);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(47, 66);
            btnReload.TabIndex = 5;
            btnReload.UseVisualStyleBackColor = false;
            btnReload.Click += btnReload_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Left;
            btnSearch.BackColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Image = Properties.Resources.search;
            btnSearch.Location = new Point(524, 18);
            btnSearch.Margin = new Padding(0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(34, 31);
            btnSearch.TabIndex = 5;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txbxSearch
            // 
            txbxSearch.Anchor = AnchorStyles.Left;
            txbxSearch.BackColor = Color.White;
            txbxSearch.BorderRadius = 15;
            txbxSearch.CausesValidation = false;
            txbxSearch.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txbxSearch.Location = new Point(124, 16);
            txbxSearch.Margin = new Padding(5);
            txbxSearch.Name = "txbxSearch";
            txbxSearch.Padding = new Padding(23, 8, 12, 8);
            txbxSearch.PlaceholderText = "Search";
            txbxSearch.Size = new Size(444, 33);
            txbxSearch.TabIndex = 0;
            txbxSearch.UnderlinedStyle = true;
            // 
            // tblpnSideInfo
            // 
            tblpnSideInfo.BackColor = Color.FromArgb(22, 35, 26);
            tblpnSideInfo.ColumnCount = 2;
            tblpnSideInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.52174F));
            tblpnSideInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 292F));
            tblpnSideInfo.Controls.Add(tblpnSideInfoLayout, 1, 0);
            tblpnSideInfo.Controls.Add(pnDeptMain, 0, 0);
            tblpnSideInfo.Dock = DockStyle.Fill;
            tblpnSideInfo.Location = new Point(0, 69);
            tblpnSideInfo.Margin = new Padding(0);
            tblpnSideInfo.Name = "tblpnSideInfo";
            tblpnSideInfo.RowCount = 1;
            tblpnSideInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnSideInfo.Size = new Size(1073, 710);
            tblpnSideInfo.TabIndex = 1;
            // 
            // tblpnSideInfoLayout
            // 
            tblpnSideInfoLayout.ColumnCount = 1;
            tblpnSideInfoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnSideInfoLayout.Controls.Add(pnSideInfo, 0, 0);
            tblpnSideInfoLayout.Controls.Add(pnSideInfoButtons, 0, 1);
            tblpnSideInfoLayout.Dock = DockStyle.Fill;
            tblpnSideInfoLayout.Location = new Point(781, 0);
            tblpnSideInfoLayout.Margin = new Padding(0);
            tblpnSideInfoLayout.Name = "tblpnSideInfoLayout";
            tblpnSideInfoLayout.RowCount = 2;
            tblpnSideInfoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnSideInfoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
            tblpnSideInfoLayout.Size = new Size(292, 710);
            tblpnSideInfoLayout.TabIndex = 3;
            // 
            // pnSideInfo
            // 
            pnSideInfo.BackColor = Color.FromArgb(35, 76, 106);
            pnSideInfo.Controls.Add(txbxProductInfoSI);
            pnSideInfo.Controls.Add(btnCloseSideInfo);
            pnSideInfo.Controls.Add(lbCaptionSI);
            pnSideInfo.Dock = DockStyle.Fill;
            pnSideInfo.Location = new Point(0, 0);
            pnSideInfo.Margin = new Padding(0);
            pnSideInfo.Name = "pnSideInfo";
            pnSideInfo.Size = new Size(292, 595);
            pnSideInfo.TabIndex = 3;
            // 
            // txbxProductInfoSI
            // 
            txbxProductInfoSI.BackColor = Color.FromArgb(35, 76, 106);
            txbxProductInfoSI.BorderStyle = BorderStyle.None;
            txbxProductInfoSI.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxProductInfoSI.ForeColor = Color.White;
            txbxProductInfoSI.Location = new Point(22, 42);
            txbxProductInfoSI.Margin = new Padding(0);
            txbxProductInfoSI.Multiline = true;
            txbxProductInfoSI.Name = "txbxProductInfoSI";
            txbxProductInfoSI.ReadOnly = true;
            txbxProductInfoSI.ScrollBars = ScrollBars.Vertical;
            txbxProductInfoSI.Size = new Size(270, 549);
            txbxProductInfoSI.TabIndex = 2;
            txbxProductInfoSI.Text = "Name: Shoe name model 123456789 - Real Color\r\nBrand: Brand name\r\nQuantity 29\r\nOther Infor: 213\r\nDescription: Description for a shoe made by brand name this is reall long";
            // 
            // btnCloseSideInfo
            // 
            btnCloseSideInfo.BackColor = Color.Transparent;
            btnCloseSideInfo.Cursor = Cursors.Hand;
            btnCloseSideInfo.FlatAppearance.BorderSize = 0;
            btnCloseSideInfo.FlatStyle = FlatStyle.Flat;
            btnCloseSideInfo.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCloseSideInfo.ForeColor = Color.White;
            btnCloseSideInfo.Location = new Point(0, 0);
            btnCloseSideInfo.Margin = new Padding(4, 3, 4, 3);
            btnCloseSideInfo.Name = "btnCloseSideInfo";
            btnCloseSideInfo.Size = new Size(35, 39);
            btnCloseSideInfo.TabIndex = 4;
            btnCloseSideInfo.Text = "X";
            btnCloseSideInfo.UseVisualStyleBackColor = false;
            btnCloseSideInfo.Click += btnCloseSideInfo_Click;
            // 
            // lbCaptionSI
            // 
            lbCaptionSI.AutoSize = true;
            lbCaptionSI.Font = new Font("Yu Gothic UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbCaptionSI.ForeColor = Color.White;
            lbCaptionSI.Location = new Point(167, 12);
            lbCaptionSI.Margin = new Padding(4, 0, 4, 0);
            lbCaptionSI.Name = "lbCaptionSI";
            lbCaptionSI.Size = new Size(87, 15);
            lbCaptionSI.TabIndex = 1;
            lbCaptionSI.Text = "Selected Person";
            // 
            // pnSideInfoButtons
            // 
            pnSideInfoButtons.BackColor = Color.FromArgb(35, 76, 106);
            pnSideInfoButtons.Controls.Add(btnDeleteMainPers);
            pnSideInfoButtons.Controls.Add(btnEditMainPers);
            pnSideInfoButtons.Controls.Add(btnMainPers);
            pnSideInfoButtons.Controls.Add(btnDeleteSelected);
            pnSideInfoButtons.Controls.Add(btnEditSelected);
            pnSideInfoButtons.Dock = DockStyle.Fill;
            pnSideInfoButtons.Location = new Point(0, 595);
            pnSideInfoButtons.Margin = new Padding(0);
            pnSideInfoButtons.Name = "pnSideInfoButtons";
            pnSideInfoButtons.Size = new Size(292, 115);
            pnSideInfoButtons.TabIndex = 4;
            // 
            // btnDeleteMainPers
            // 
            btnDeleteMainPers.BackColor = Color.Black;
            btnDeleteMainPers.Cursor = Cursors.Hand;
            btnDeleteMainPers.FlatAppearance.BorderSize = 0;
            btnDeleteMainPers.FlatStyle = FlatStyle.Flat;
            btnDeleteMainPers.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteMainPers.ForeColor = Color.Tomato;
            btnDeleteMainPers.Location = new Point(152, 66);
            btnDeleteMainPers.Margin = new Padding(4, 3, 4, 3);
            btnDeleteMainPers.Name = "btnDeleteMainPers";
            btnDeleteMainPers.Size = new Size(122, 39);
            btnDeleteMainPers.TabIndex = 7;
            btnDeleteMainPers.Text = "Remove Main Pers.";
            btnDeleteMainPers.UseVisualStyleBackColor = false;
            btnDeleteMainPers.Visible = false;
            btnDeleteMainPers.Click += btnDeleteMainPers_Click;
            // 
            // btnEditMainPers
            // 
            btnEditMainPers.BackColor = Color.Silver;
            btnEditMainPers.Cursor = Cursors.Hand;
            btnEditMainPers.FlatAppearance.BorderSize = 0;
            btnEditMainPers.FlatStyle = FlatStyle.Flat;
            btnEditMainPers.Font = new Font("Microsoft YaHei UI", 9F);
            btnEditMainPers.Location = new Point(22, 66);
            btnEditMainPers.Margin = new Padding(4, 3, 4, 3);
            btnEditMainPers.Name = "btnEditMainPers";
            btnEditMainPers.Size = new Size(122, 39);
            btnEditMainPers.TabIndex = 6;
            btnEditMainPers.Text = "Edit M.Pers Info";
            btnEditMainPers.UseVisualStyleBackColor = false;
            btnEditMainPers.Visible = false;
            btnEditMainPers.Click += btnEditMainPers_Click;
            // 
            // btnMainPers
            // 
            btnMainPers.BackColor = Color.Silver;
            btnMainPers.Cursor = Cursors.Hand;
            btnMainPers.FlatAppearance.BorderSize = 0;
            btnMainPers.FlatStyle = FlatStyle.Flat;
            btnMainPers.Font = new Font("Yu Gothic UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMainPers.ForeColor = Color.Black;
            btnMainPers.Location = new Point(22, 66);
            btnMainPers.Margin = new Padding(4, 3, 4, 3);
            btnMainPers.Name = "btnMainPers";
            btnMainPers.Size = new Size(252, 39);
            btnMainPers.TabIndex = 5;
            btnMainPers.Text = "Add To Maintenance Personnel";
            btnMainPers.UseVisualStyleBackColor = false;
            btnMainPers.Click += btnGoTo_Click;
            // 
            // btnDeleteSelected
            // 
            btnDeleteSelected.BackColor = Color.Black;
            btnDeleteSelected.Cursor = Cursors.Hand;
            btnDeleteSelected.FlatAppearance.BorderSize = 0;
            btnDeleteSelected.FlatStyle = FlatStyle.Flat;
            btnDeleteSelected.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteSelected.ForeColor = Color.Tomato;
            btnDeleteSelected.Location = new Point(152, 16);
            btnDeleteSelected.Margin = new Padding(4, 3, 4, 3);
            btnDeleteSelected.Name = "btnDeleteSelected";
            btnDeleteSelected.Size = new Size(122, 39);
            btnDeleteSelected.TabIndex = 4;
            btnDeleteSelected.Text = "Remove Selected";
            btnDeleteSelected.UseVisualStyleBackColor = false;
            btnDeleteSelected.Click += btnDeleteSelected_Click;
            // 
            // btnEditSelected
            // 
            btnEditSelected.BackColor = Color.Silver;
            btnEditSelected.Cursor = Cursors.Hand;
            btnEditSelected.FlatAppearance.BorderSize = 0;
            btnEditSelected.FlatStyle = FlatStyle.Flat;
            btnEditSelected.Font = new Font("Microsoft YaHei UI", 9F);
            btnEditSelected.Location = new Point(22, 16);
            btnEditSelected.Margin = new Padding(4, 3, 4, 3);
            btnEditSelected.Name = "btnEditSelected";
            btnEditSelected.Size = new Size(122, 39);
            btnEditSelected.TabIndex = 3;
            btnEditSelected.Text = "Edit Selected";
            btnEditSelected.UseVisualStyleBackColor = false;
            btnEditSelected.Click += btnEditSelected_Click;
            // 
            // pnDeptMain
            // 
            pnDeptMain.Controls.Add(rbtnAll);
            pnDeptMain.Controls.Add(rbtnMainPers);
            pnDeptMain.Controls.Add(btnCreate);
            pnDeptMain.Controls.Add(dtgridPersFields);
            pnDeptMain.Dock = DockStyle.Fill;
            pnDeptMain.Location = new Point(0, 0);
            pnDeptMain.Margin = new Padding(0);
            pnDeptMain.Name = "pnDeptMain";
            pnDeptMain.Size = new Size(781, 710);
            pnDeptMain.TabIndex = 4;
            // 
            // rbtnAll
            // 
            rbtnAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbtnAll.AutoSize = true;
            rbtnAll.Checked = true;
            rbtnAll.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnAll.ForeColor = Color.White;
            rbtnAll.Location = new Point(516, 39);
            rbtnAll.Name = "rbtnAll";
            rbtnAll.Size = new Size(42, 23);
            rbtnAll.TabIndex = 21;
            rbtnAll.TabStop = true;
            rbtnAll.Text = "All";
            rbtnAll.UseVisualStyleBackColor = true;
            rbtnAll.CheckedChanged += rbtn_CheckedChanged;
            // 
            // rbtnMainPers
            // 
            rbtnMainPers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbtnMainPers.AutoSize = true;
            rbtnMainPers.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnMainPers.ForeColor = Color.White;
            rbtnMainPers.Location = new Point(565, 39);
            rbtnMainPers.Name = "rbtnMainPers";
            rbtnMainPers.Size = new Size(171, 23);
            rbtnMainPers.TabIndex = 19;
            rbtnMainPers.Text = "Maintenance Personnel";
            rbtnMainPers.UseVisualStyleBackColor = true;
            rbtnMainPers.CheckedChanged += rbtn_CheckedChanged;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.Silver;
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreate.ForeColor = Color.Black;
            btnCreate.Image = Properties.Resources.edit;
            btnCreate.ImageAlign = ContentAlignment.MiddleLeft;
            btnCreate.Location = new Point(41, 28);
            btnCreate.Margin = new Padding(4, 3, 4, 3);
            btnCreate.Name = "btnCreate";
            btnCreate.Padding = new Padding(12, 0, 0, 0);
            btnCreate.Size = new Size(153, 39);
            btnCreate.TabIndex = 5;
            btnCreate.Text = "      New Requester";
            btnCreate.TextAlign = ContentAlignment.MiddleLeft;
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // dtgridPersFields
            // 
            dtgridPersFields.AllowUserToAddRows = false;
            dtgridPersFields.AllowUserToDeleteRows = false;
            dtgridPersFields.AllowUserToResizeRows = false;
            dtgridPersFields.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgridPersFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgridPersFields.BackgroundColor = Color.FromArgb(59, 63, 70);
            dtgridPersFields.BorderStyle = BorderStyle.None;
            dtgridPersFields.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Black;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.NullValue = "0";
            dataGridViewCellStyle1.Padding = new Padding(3, 5, 0, 3);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgridPersFields.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgridPersFields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgridPersFields.EnableHeadersVisualStyles = false;
            dtgridPersFields.GridColor = Color.Black;
            dtgridPersFields.Location = new Point(41, 83);
            dtgridPersFields.Margin = new Padding(0);
            dtgridPersFields.Name = "dtgridPersFields";
            dtgridPersFields.ReadOnly = true;
            dtgridPersFields.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dtgridPersFields.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dtgridPersFields.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 8F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.Silver;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dtgridPersFields.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dtgridPersFields.ScrollBars = ScrollBars.Vertical;
            dtgridPersFields.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgridPersFields.Size = new Size(695, 588);
            dtgridPersFields.TabIndex = 18;
            dtgridPersFields.CellFormatting += dtgridPersFields_CellFormatting;
            dtgridPersFields.SelectionChanged += dtgridPersFields_SelectionChanged;
            // 
            // PersManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblpnHeader);
            Margin = new Padding(0);
            Name = "PersManager";
            Size = new Size(1073, 779);
            tblpnHeader.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            tblpnSideInfo.ResumeLayout(false);
            tblpnSideInfoLayout.ResumeLayout(false);
            pnSideInfo.ResumeLayout(false);
            pnSideInfo.PerformLayout();
            pnSideInfoButtons.ResumeLayout(false);
            pnDeptMain.ResumeLayout(false);
            pnDeptMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridPersFields).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblpnHeader;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.TableLayoutPanel tblpnSideInfo;
        private System.Windows.Forms.Panel pnSideInfo;
        private System.Windows.Forms.TextBox txbxProductInfoSI;
        private System.Windows.Forms.Label lbCaptionSI;
        private System.Windows.Forms.TableLayoutPanel tblpnSideInfoLayout;
        private System.Windows.Forms.Panel pnSideInfoButtons;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.Button btnEditSelected;
        private UIElements.RoundedTxBx txbxSearch;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btnMainPers;
        private System.Windows.Forms.Button btnCloseSideInfo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnHome;
        private DataGridView dtgridPersFields;
        private Panel pnDeptMain;
        private RadioButton rbtnMainPers;
        private RadioButton rbtnAll;
        private Button btnDeleteMainPers;
        private Button btnEditMainPers;
    }
}
