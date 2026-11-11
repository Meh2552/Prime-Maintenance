namespace PrimeMaintenance
{
    partial class UserManager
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lbHeaderTitle = new Label();
            tblpnUserLayout = new TableLayoutPanel();
            dtgridUserFields = new DataGridView();
            tblpnHeaderLayout = new TableLayoutPanel();
            pnHeader = new Panel();
            btnHome = new Button();
            btnReload = new Button();
            btnSearch = new Button();
            txbxSearch = new PrimeMaintenance.UIElements.RoundedTxBx();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnControlPanel = new Panel();
            btnArchiveAcc = new Button();
            btnAddAcc = new Button();
            btnEditAcc = new Button();
            pnSelection = new Panel();
            lbSelected = new Label();
            txbxSelectedUser = new TextBox();
            tblpnUserLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgridUserFields).BeginInit();
            tblpnHeaderLayout.SuspendLayout();
            pnHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnControlPanel.SuspendLayout();
            pnSelection.SuspendLayout();
            SuspendLayout();
            // 
            // lbHeaderTitle
            // 
            lbHeaderTitle.AutoSize = true;
            lbHeaderTitle.BackColor = Color.Black;
            lbHeaderTitle.Dock = DockStyle.Fill;
            lbHeaderTitle.Font = new Font("Microsoft YaHei UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeaderTitle.ForeColor = Color.FromArgb(210, 193, 182);
            lbHeaderTitle.Location = new Point(646, 0);
            lbHeaderTitle.Margin = new Padding(0);
            lbHeaderTitle.Name = "lbHeaderTitle";
            lbHeaderTitle.Size = new Size(462, 78);
            lbHeaderTitle.TabIndex = 3;
            lbHeaderTitle.Text = "Prime Maintenance User Management";
            lbHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblpnUserLayout
            // 
            tblpnUserLayout.BackColor = Color.FromArgb(22, 35, 26);
            tblpnUserLayout.ColumnCount = 1;
            tblpnUserLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnUserLayout.Controls.Add(dtgridUserFields, 0, 1);
            tblpnUserLayout.Controls.Add(tblpnHeaderLayout, 0, 0);
            tblpnUserLayout.Controls.Add(tableLayoutPanel1, 0, 2);
            tblpnUserLayout.Dock = DockStyle.Fill;
            tblpnUserLayout.Location = new Point(0, 0);
            tblpnUserLayout.Margin = new Padding(0);
            tblpnUserLayout.Name = "tblpnUserLayout";
            tblpnUserLayout.RowCount = 3;
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnUserLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            tblpnUserLayout.Size = new Size(1108, 710);
            tblpnUserLayout.TabIndex = 1;
            // 
            // dtgridUserFields
            // 
            dtgridUserFields.AllowUserToAddRows = false;
            dtgridUserFields.AllowUserToDeleteRows = false;
            dtgridUserFields.AllowUserToResizeRows = false;
            dtgridUserFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgridUserFields.BackgroundColor = Color.FromArgb(59, 63, 70);
            dtgridUserFields.BorderStyle = BorderStyle.None;
            dtgridUserFields.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Black;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.NullValue = "0";
            dataGridViewCellStyle1.Padding = new Padding(3, 5, 0, 3);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgridUserFields.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgridUserFields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgridUserFields.Dock = DockStyle.Fill;
            dtgridUserFields.EnableHeadersVisualStyles = false;
            dtgridUserFields.GridColor = Color.Black;
            dtgridUserFields.Location = new Point(29, 107);
            dtgridUserFields.Margin = new Padding(29);
            dtgridUserFields.Name = "dtgridUserFields";
            dtgridUserFields.ReadOnly = true;
            dtgridUserFields.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dtgridUserFields.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dtgridUserFields.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 8F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.Silver;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dtgridUserFields.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dtgridUserFields.ScrollBars = ScrollBars.Vertical;
            dtgridUserFields.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgridUserFields.Size = new Size(1050, 440);
            dtgridUserFields.TabIndex = 17;
            dtgridUserFields.CellFormatting += dtgridUserFields_CellFormatting;
            dtgridUserFields.SelectionChanged += dtgridUserFields_SelectionChanged;
            // 
            // tblpnHeaderLayout
            // 
            tblpnHeaderLayout.ColumnCount = 2;
            tblpnHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58.30325F));
            tblpnHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.69675F));
            tblpnHeaderLayout.Controls.Add(pnHeader, 0, 0);
            tblpnHeaderLayout.Controls.Add(lbHeaderTitle, 1, 0);
            tblpnHeaderLayout.Dock = DockStyle.Fill;
            tblpnHeaderLayout.Location = new Point(0, 0);
            tblpnHeaderLayout.Margin = new Padding(0);
            tblpnHeaderLayout.Name = "tblpnHeaderLayout";
            tblpnHeaderLayout.RowCount = 1;
            tblpnHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnHeaderLayout.Size = new Size(1108, 78);
            tblpnHeaderLayout.TabIndex = 18;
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
            pnHeader.Size = new Size(646, 78);
            pnHeader.TabIndex = 1;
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
            btnSearch.Location = new Point(446, 25);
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
            txbxSearch.Location = new Point(138, 22);
            txbxSearch.Margin = new Padding(4);
            txbxSearch.Name = "txbxSearch";
            txbxSearch.Padding = new Padding(20, 7, 10, 7);
            txbxSearch.PlaceholderText = "Search";
            txbxSearch.Size = new Size(353, 36);
            txbxSearch.TabIndex = 7;
            txbxSearch.UnderlinedStyle = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.24549F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.7545128F));
            tableLayoutPanel1.Controls.Add(pnControlPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(pnSelection, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 576);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1108, 134);
            tableLayoutPanel1.TabIndex = 19;
            // 
            // pnControlPanel
            // 
            pnControlPanel.BackColor = Color.FromArgb(35, 76, 106);
            pnControlPanel.Controls.Add(btnArchiveAcc);
            pnControlPanel.Controls.Add(btnAddAcc);
            pnControlPanel.Controls.Add(btnEditAcc);
            pnControlPanel.Dock = DockStyle.Fill;
            pnControlPanel.Location = new Point(0, 0);
            pnControlPanel.Margin = new Padding(0);
            pnControlPanel.Name = "pnControlPanel";
            pnControlPanel.Size = new Size(734, 134);
            pnControlPanel.TabIndex = 2;
            // 
            // btnArchiveAcc
            // 
            btnArchiveAcc.Anchor = AnchorStyles.Right;
            btnArchiveAcc.BackColor = Color.Black;
            btnArchiveAcc.Cursor = Cursors.Hand;
            btnArchiveAcc.FlatAppearance.BorderSize = 0;
            btnArchiveAcc.FlatStyle = FlatStyle.Flat;
            btnArchiveAcc.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnArchiveAcc.ForeColor = Color.Tomato;
            btnArchiveAcc.Location = new Point(550, 27);
            btnArchiveAcc.Margin = new Padding(4, 3, 4, 3);
            btnArchiveAcc.Name = "btnArchiveAcc";
            btnArchiveAcc.Size = new Size(154, 79);
            btnArchiveAcc.TabIndex = 7;
            btnArchiveAcc.Text = "Archive Selected";
            btnArchiveAcc.UseVisualStyleBackColor = false;
            btnArchiveAcc.Click += btnArchiveAcc_Click;
            // 
            // btnAddAcc
            // 
            btnAddAcc.Anchor = AnchorStyles.Left;
            btnAddAcc.BackColor = Color.Silver;
            btnAddAcc.Cursor = Cursors.Hand;
            btnAddAcc.FlatAppearance.BorderSize = 0;
            btnAddAcc.FlatStyle = FlatStyle.Flat;
            btnAddAcc.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddAcc.ForeColor = Color.Black;
            btnAddAcc.Image = Properties.Resources.circle_user;
            btnAddAcc.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddAcc.Location = new Point(29, 26);
            btnAddAcc.Margin = new Padding(4, 3, 4, 3);
            btnAddAcc.Name = "btnAddAcc";
            btnAddAcc.Padding = new Padding(10, 0, 0, 0);
            btnAddAcc.Size = new Size(154, 79);
            btnAddAcc.TabIndex = 6;
            btnAddAcc.Text = " New Account";
            btnAddAcc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddAcc.UseVisualStyleBackColor = false;
            btnAddAcc.Click += btnAddAcc_Click;
            // 
            // btnEditAcc
            // 
            btnEditAcc.Anchor = AnchorStyles.Left;
            btnEditAcc.BackColor = Color.Silver;
            btnEditAcc.Cursor = Cursors.Hand;
            btnEditAcc.FlatAppearance.BorderSize = 0;
            btnEditAcc.FlatStyle = FlatStyle.Flat;
            btnEditAcc.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditAcc.ForeColor = Color.Black;
            btnEditAcc.Location = new Point(191, 26);
            btnEditAcc.Margin = new Padding(4, 3, 4, 3);
            btnEditAcc.Name = "btnEditAcc";
            btnEditAcc.Size = new Size(154, 79);
            btnEditAcc.TabIndex = 8;
            btnEditAcc.Text = "Edit Selected";
            btnEditAcc.UseVisualStyleBackColor = false;
            btnEditAcc.Click += btnEditAcc_Click;
            // 
            // pnSelection
            // 
            pnSelection.BackColor = Color.FromArgb(35, 76, 106);
            pnSelection.Controls.Add(lbSelected);
            pnSelection.Controls.Add(txbxSelectedUser);
            pnSelection.Dock = DockStyle.Fill;
            pnSelection.Location = new Point(734, 0);
            pnSelection.Margin = new Padding(0);
            pnSelection.Name = "pnSelection";
            pnSelection.Size = new Size(374, 134);
            pnSelection.TabIndex = 0;
            // 
            // lbSelected
            // 
            lbSelected.AutoSize = true;
            lbSelected.Font = new Font("Microsoft YaHei UI Light", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbSelected.ForeColor = Color.White;
            lbSelected.Location = new Point(26, 10);
            lbSelected.Margin = new Padding(4, 0, 4, 0);
            lbSelected.Name = "lbSelected";
            lbSelected.Size = new Size(111, 19);
            lbSelected.TabIndex = 9;
            lbSelected.Text = "Selected Account";
            // 
            // txbxSelectedUser
            // 
            txbxSelectedUser.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txbxSelectedUser.BackColor = Color.FromArgb(69, 104, 130);
            txbxSelectedUser.BorderStyle = BorderStyle.None;
            txbxSelectedUser.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxSelectedUser.ForeColor = Color.White;
            txbxSelectedUser.Location = new Point(16, 40);
            txbxSelectedUser.Margin = new Padding(4, 3, 4, 3);
            txbxSelectedUser.Multiline = true;
            txbxSelectedUser.Name = "txbxSelectedUser";
            txbxSelectedUser.ReadOnly = true;
            txbxSelectedUser.Size = new Size(340, 78);
            txbxSelectedUser.TabIndex = 9;
            // 
            // UserManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(69, 104, 130);
            Controls.Add(tblpnUserLayout);
            Margin = new Padding(0);
            Name = "UserManager";
            Size = new Size(1108, 710);
            tblpnUserLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgridUserFields).EndInit();
            tblpnHeaderLayout.ResumeLayout(false);
            tblpnHeaderLayout.PerformLayout();
            pnHeader.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            pnControlPanel.ResumeLayout(false);
            pnSelection.ResumeLayout(false);
            pnSelection.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbHeaderTitle;
        private System.Windows.Forms.TableLayoutPanel tblpnUserLayout;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnSearch;
        private UIElements.RoundedTxBx txbxSearch;
        private System.Windows.Forms.Button btnEditAcc;
        private System.Windows.Forms.Button btnArchiveAcc;
        private System.Windows.Forms.Button btnAddAcc;
        private System.Windows.Forms.Panel pnControlPanel;
        private System.Windows.Forms.TextBox txbxSelectedUser;
        private System.Windows.Forms.Label lbSelected;
        private System.Windows.Forms.DataGridView dtgridUserFields;
        private System.Windows.Forms.TableLayoutPanel tblpnHeaderLayout;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pnSelection;
    }
}
