namespace PrimeMaintenance
{
    partial class GridPickerPrompt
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            toolTip1 = new ToolTip(components);
            tblpnUserLayout = new TableLayoutPanel();
            pnHeader = new Panel();
            btnCloseForm = new Button();
            btnHome = new Button();
            btnReload = new Button();
            btnSearch = new Button();
            txbxSearch = new PrimeMaintenance.UIElements.RoundedTxBx();
            dtgridItemFields = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnControlPanel = new Panel();
            btnCancel = new Button();
            btnConfirm = new Button();
            pnSelection = new Panel();
            lbSelected = new Label();
            txbxSelected = new TextBox();
            tblpnUserLayout.SuspendLayout();
            pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridItemFields).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            pnControlPanel.SuspendLayout();
            pnSelection.SuspendLayout();
            SuspendLayout();
            // 
            // tblpnUserLayout
            // 
            tblpnUserLayout.BackColor = Color.FromArgb(22, 35, 26);
            tblpnUserLayout.ColumnCount = 1;
            tblpnUserLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnUserLayout.Controls.Add(pnHeader, 0, 0);
            tblpnUserLayout.Controls.Add(dtgridItemFields, 0, 1);
            tblpnUserLayout.Controls.Add(tableLayoutPanel1, 0, 2);
            tblpnUserLayout.Dock = DockStyle.Fill;
            tblpnUserLayout.Location = new Point(0, 0);
            tblpnUserLayout.Margin = new Padding(0);
            tblpnUserLayout.Name = "tblpnUserLayout";
            tblpnUserLayout.RowCount = 3;
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            tblpnUserLayout.Size = new Size(825, 658);
            tblpnUserLayout.TabIndex = 2;
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Black;
            pnHeader.Controls.Add(btnCloseForm);
            pnHeader.Controls.Add(btnHome);
            pnHeader.Controls.Add(btnReload);
            pnHeader.Controls.Add(btnSearch);
            pnHeader.Controls.Add(txbxSearch);
            pnHeader.Dock = DockStyle.Fill;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Margin = new Padding(0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(825, 78);
            pnHeader.TabIndex = 1;
            pnHeader.MouseDoubleClick += pnHeader_MouseDown;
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
            btnCloseForm.Location = new Point(753, 0);
            btnCloseForm.Margin = new Padding(4, 3, 4, 3);
            btnCloseForm.Name = "btnCloseForm";
            btnCloseForm.Size = new Size(72, 78);
            btnCloseForm.TabIndex = 15;
            btnCloseForm.Text = "X";
            btnCloseForm.UseVisualStyleBackColor = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Transparent;
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Image = Properties.Resources.home;
            btnHome.Location = new Point(16, 8);
            btnHome.Margin = new Padding(4, 3, 4, 3);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(47, 66);
            btnHome.TabIndex = 10;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnReload
            // 
            btnReload.BackColor = Color.Transparent;
            btnReload.Cursor = Cursors.Hand;
            btnReload.FlatAppearance.BorderSize = 0;
            btnReload.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnReload.FlatStyle = FlatStyle.Flat;
            btnReload.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReload.ForeColor = Color.White;
            btnReload.Image = Properties.Resources.refresh;
            btnReload.Location = new Point(70, 8);
            btnReload.Margin = new Padding(4, 3, 4, 3);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(47, 66);
            btnReload.TabIndex = 8;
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
            btnSearch.Location = new Point(447, 26);
            btnSearch.Margin = new Padding(0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(34, 31);
            btnSearch.TabIndex = 9;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txbxSearch
            // 
            txbxSearch.Anchor = AnchorStyles.Left;
            txbxSearch.BackColor = Color.White;
            txbxSearch.BorderRadius = 15;
            txbxSearch.CausesValidation = false;
            txbxSearch.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txbxSearch.Location = new Point(139, 23);
            txbxSearch.Margin = new Padding(4);
            txbxSearch.Name = "txbxSearch";
            txbxSearch.Padding = new Padding(20, 7, 10, 7);
            txbxSearch.PlaceholderText = "Search";
            txbxSearch.Size = new Size(353, 36);
            txbxSearch.TabIndex = 7;
            txbxSearch.UnderlinedStyle = true;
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
            dtgridItemFields.Dock = DockStyle.Fill;
            dtgridItemFields.EnableHeadersVisualStyles = false;
            dtgridItemFields.GridColor = Color.Black;
            dtgridItemFields.Location = new Point(29, 107);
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
            dtgridItemFields.Size = new Size(767, 388);
            dtgridItemFields.TabIndex = 17;
            dtgridItemFields.CellFormatting += dtgridItemFields_CellFormatting;
            dtgridItemFields.SelectionChanged += dtgridItemFields_SelectionChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.06061F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.939394F));
            tableLayoutPanel1.Controls.Add(pnControlPanel, 1, 0);
            tableLayoutPanel1.Controls.Add(pnSelection, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 524);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(825, 134);
            tableLayoutPanel1.TabIndex = 19;
            // 
            // pnControlPanel
            // 
            pnControlPanel.BackColor = Color.FromArgb(35, 76, 106);
            pnControlPanel.Controls.Add(btnCancel);
            pnControlPanel.Controls.Add(btnConfirm);
            pnControlPanel.Dock = DockStyle.Fill;
            pnControlPanel.Location = new Point(611, 0);
            pnControlPanel.Margin = new Padding(0);
            pnControlPanel.Name = "pnControlPanel";
            pnControlPanel.Size = new Size(214, 134);
            pnControlPanel.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Left;
            btnCancel.BackColor = Color.Black;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancel.Location = new Point(32, 68);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(10, 0, 0, 0);
            btnCancel.Size = new Size(151, 42);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel ";
            btnCancel.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Left;
            btnConfirm.BackColor = Color.Silver;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm.ForeColor = Color.Black;
            btnConfirm.Location = new Point(32, 17);
            btnConfirm.Margin = new Padding(4, 3, 4, 3);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(151, 42);
            btnConfirm.TabIndex = 8;
            btnConfirm.Text = "Confirm Selected";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // pnSelection
            // 
            pnSelection.BackColor = Color.FromArgb(35, 76, 106);
            pnSelection.Controls.Add(lbSelected);
            pnSelection.Controls.Add(txbxSelected);
            pnSelection.Dock = DockStyle.Fill;
            pnSelection.Location = new Point(0, 0);
            pnSelection.Margin = new Padding(0);
            pnSelection.Name = "pnSelection";
            pnSelection.Size = new Size(611, 134);
            pnSelection.TabIndex = 0;
            // 
            // lbSelected
            // 
            lbSelected.AutoSize = true;
            lbSelected.Font = new Font("Microsoft YaHei UI Light", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbSelected.ForeColor = Color.White;
            lbSelected.Location = new Point(39, 10);
            lbSelected.Margin = new Padding(4, 0, 4, 0);
            lbSelected.Name = "lbSelected";
            lbSelected.Size = new Size(88, 19);
            lbSelected.TabIndex = 9;
            lbSelected.Text = "Selected Item";
            // 
            // txbxSelected
            // 
            txbxSelected.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txbxSelected.BackColor = Color.FromArgb(69, 104, 130);
            txbxSelected.BorderStyle = BorderStyle.None;
            txbxSelected.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxSelected.ForeColor = Color.White;
            txbxSelected.Location = new Point(29, 32);
            txbxSelected.Margin = new Padding(4, 3, 4, 3);
            txbxSelected.Multiline = true;
            txbxSelected.Name = "txbxSelected";
            txbxSelected.ReadOnly = true;
            txbxSelected.ScrollBars = ScrollBars.Vertical;
            txbxSelected.Size = new Size(562, 78);
            txbxSelected.TabIndex = 9;
            // 
            // GridPickerPrompt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 238, 238);
            ClientSize = new Size(825, 658);
            Controls.Add(tblpnUserLayout);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "GridPickerPrompt";
            RightToLeft = RightToLeft.No;
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Picker Dialog";
            tblpnUserLayout.ResumeLayout(false);
            pnHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgridItemFields).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            pnControlPanel.ResumeLayout(false);
            pnSelection.ResumeLayout(false);
            pnSelection.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
        private TableLayoutPanel tblpnUserLayout;
        private DataGridView dtgridItemFields;
        private TableLayoutPanel tblpnHeaderLayout;
        private Panel pnHeader;
        private Button btnHome;
        private Button btnReload;
        private Button btnSearch;
        private UIElements.RoundedTxBx txbxSearch;
        private Label lbHeaderTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnControlPanel;
        private Button btnCancel;
        private Button btnConfirm;
        private Panel pnSelection;
        private Label lbSelected;
        private TextBox txbxSelected;
        private Button btnCloseForm;
    }
}

