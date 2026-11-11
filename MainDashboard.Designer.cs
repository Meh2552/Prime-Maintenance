namespace PrimeMaintenance
{
    partial class MainDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDashboard));
            tblpnSTMenu = new TableLayoutPanel();
            pnSidebar = new Panel();
            tblpnSBLayout = new TableLayoutPanel();
            flpnModulesSB = new FlowLayoutPanel();
            btnDeptSB = new Button();
            btnPersSB = new Button();
            btnMainSB = new Button();
            btnRequestsSB = new Button();
            btnUsersSB = new Button();
            pnSBColor = new Panel();
            btnLogout = new Button();
            lbUsersName = new Label();
            lbUserRole = new Label();
            pcbxUserProf = new PictureBox();
            pnHeaderSB = new Panel();
            btnBurgerBarSB = new Button();
            btnTitleSB = new Button();
            pnModuleFocused = new Panel();
            requestManager1 = new RequestManager();
            userManager1 = new UserManager();
            deptManager1 = new DeptManager();
            mainTypeManager1 = new MainTypeManager();
            persManager1 = new PersManager();
            tblpnSTMenu.SuspendLayout();
            pnSidebar.SuspendLayout();
            tblpnSBLayout.SuspendLayout();
            flpnModulesSB.SuspendLayout();
            pnSBColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbxUserProf).BeginInit();
            pnHeaderSB.SuspendLayout();
            pnModuleFocused.SuspendLayout();
            SuspendLayout();
            // 
            // tblpnSTMenu
            // 
            tblpnSTMenu.ColumnCount = 2;
            tblpnSTMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 327F));
            tblpnSTMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77.0424F));
            tblpnSTMenu.Controls.Add(pnSidebar, 0, 0);
            tblpnSTMenu.Controls.Add(pnModuleFocused, 1, 0);
            tblpnSTMenu.Dock = DockStyle.Fill;
            tblpnSTMenu.Location = new Point(0, 0);
            tblpnSTMenu.Margin = new Padding(0);
            tblpnSTMenu.Name = "tblpnSTMenu";
            tblpnSTMenu.RowCount = 1;
            tblpnSTMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnSTMenu.Size = new Size(1227, 779);
            tblpnSTMenu.TabIndex = 2;
            // 
            // pnSidebar
            // 
            pnSidebar.BackColor = Color.FromArgb(254, 182, 66);
            pnSidebar.Controls.Add(tblpnSBLayout);
            pnSidebar.Dock = DockStyle.Fill;
            pnSidebar.Location = new Point(0, 0);
            pnSidebar.Margin = new Padding(0);
            pnSidebar.Name = "pnSidebar";
            pnSidebar.Size = new Size(327, 779);
            pnSidebar.TabIndex = 0;
            // 
            // tblpnSBLayout
            // 
            tblpnSBLayout.ColumnCount = 1;
            tblpnSBLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblpnSBLayout.Controls.Add(flpnModulesSB, 0, 1);
            tblpnSBLayout.Controls.Add(pnSBColor, 0, 2);
            tblpnSBLayout.Controls.Add(pnHeaderSB, 0, 0);
            tblpnSBLayout.Dock = DockStyle.Fill;
            tblpnSBLayout.Location = new Point(0, 0);
            tblpnSBLayout.Margin = new Padding(0);
            tblpnSBLayout.Name = "tblpnSBLayout";
            tblpnSBLayout.RowCount = 3;
            tblpnSBLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 28.86406F));
            tblpnSBLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 71.13594F));
            tblpnSBLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 113F));
            tblpnSBLayout.Size = new Size(327, 779);
            tblpnSBLayout.TabIndex = 0;
            // 
            // flpnModulesSB
            // 
            flpnModulesSB.BackColor = Color.FromArgb(69, 104, 130);
            flpnModulesSB.Controls.Add(btnDeptSB);
            flpnModulesSB.Controls.Add(btnPersSB);
            flpnModulesSB.Controls.Add(btnMainSB);
            flpnModulesSB.Controls.Add(btnRequestsSB);
            flpnModulesSB.Controls.Add(btnUsersSB);
            flpnModulesSB.Dock = DockStyle.Fill;
            flpnModulesSB.FlowDirection = FlowDirection.TopDown;
            flpnModulesSB.Location = new Point(0, 192);
            flpnModulesSB.Margin = new Padding(0);
            flpnModulesSB.Name = "flpnModulesSB";
            flpnModulesSB.Size = new Size(327, 473);
            flpnModulesSB.TabIndex = 0;
            // 
            // btnDeptSB
            // 
            btnDeptSB.BackColor = Color.FromArgb(69, 104, 130);
            btnDeptSB.Cursor = Cursors.Hand;
            btnDeptSB.FlatAppearance.BorderSize = 0;
            btnDeptSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnDeptSB.FlatStyle = FlatStyle.Flat;
            btnDeptSB.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeptSB.ForeColor = Color.White;
            btnDeptSB.Image = Properties.Resources.diagram;
            btnDeptSB.ImageAlign = ContentAlignment.MiddleLeft;
            btnDeptSB.Location = new Point(0, 0);
            btnDeptSB.Margin = new Padding(0);
            btnDeptSB.Name = "btnDeptSB";
            btnDeptSB.Padding = new Padding(23, 0, 0, 0);
            btnDeptSB.Size = new Size(327, 58);
            btnDeptSB.TabIndex = 4;
            btnDeptSB.Text = "         Departments";
            btnDeptSB.TextAlign = ContentAlignment.MiddleLeft;
            btnDeptSB.UseVisualStyleBackColor = false;
            btnDeptSB.Click += btnDeptSB_Click;
            // 
            // btnPersSB
            // 
            btnPersSB.BackColor = Color.FromArgb(69, 104, 130);
            btnPersSB.Cursor = Cursors.Hand;
            btnPersSB.FlatAppearance.BorderSize = 0;
            btnPersSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnPersSB.FlatStyle = FlatStyle.Flat;
            btnPersSB.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPersSB.ForeColor = Color.White;
            btnPersSB.Image = Properties.Resources.group;
            btnPersSB.ImageAlign = ContentAlignment.MiddleLeft;
            btnPersSB.Location = new Point(0, 58);
            btnPersSB.Margin = new Padding(0);
            btnPersSB.Name = "btnPersSB";
            btnPersSB.Padding = new Padding(23, 0, 0, 0);
            btnPersSB.Size = new Size(329, 58);
            btnPersSB.TabIndex = 0;
            btnPersSB.Text = "         Personnel";
            btnPersSB.TextAlign = ContentAlignment.MiddleLeft;
            btnPersSB.UseVisualStyleBackColor = false;
            btnPersSB.Click += btnPersSB_Click;
            // 
            // btnMainSB
            // 
            btnMainSB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnMainSB.BackColor = Color.FromArgb(69, 104, 130);
            btnMainSB.Cursor = Cursors.Hand;
            btnMainSB.FlatAppearance.BorderSize = 0;
            btnMainSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnMainSB.FlatStyle = FlatStyle.Flat;
            btnMainSB.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMainSB.ForeColor = Color.White;
            btnMainSB.Image = Properties.Resources.settings;
            btnMainSB.ImageAlign = ContentAlignment.MiddleLeft;
            btnMainSB.Location = new Point(0, 116);
            btnMainSB.Margin = new Padding(0);
            btnMainSB.Name = "btnMainSB";
            btnMainSB.Padding = new Padding(23, 0, 0, 0);
            btnMainSB.Size = new Size(329, 58);
            btnMainSB.TabIndex = 1;
            btnMainSB.Text = "         Maintenance Types";
            btnMainSB.TextAlign = ContentAlignment.MiddleLeft;
            btnMainSB.UseVisualStyleBackColor = false;
            btnMainSB.Click += btnMainSB_Click;
            // 
            // btnRequestsSB
            // 
            btnRequestsSB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRequestsSB.BackColor = Color.FromArgb(69, 104, 130);
            btnRequestsSB.Cursor = Cursors.Hand;
            btnRequestsSB.FlatAppearance.BorderSize = 0;
            btnRequestsSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnRequestsSB.FlatStyle = FlatStyle.Flat;
            btnRequestsSB.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRequestsSB.ForeColor = Color.White;
            btnRequestsSB.Image = (Image)resources.GetObject("btnRequestsSB.Image");
            btnRequestsSB.ImageAlign = ContentAlignment.MiddleLeft;
            btnRequestsSB.Location = new Point(0, 174);
            btnRequestsSB.Margin = new Padding(0);
            btnRequestsSB.Name = "btnRequestsSB";
            btnRequestsSB.Padding = new Padding(23, 0, 0, 0);
            btnRequestsSB.Size = new Size(329, 58);
            btnRequestsSB.TabIndex = 2;
            btnRequestsSB.Text = "         Requests";
            btnRequestsSB.TextAlign = ContentAlignment.MiddleLeft;
            btnRequestsSB.UseVisualStyleBackColor = false;
            btnRequestsSB.Click += btnRequestsSB_Click;
            // 
            // btnUsersSB
            // 
            btnUsersSB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnUsersSB.BackColor = Color.FromArgb(69, 104, 130);
            btnUsersSB.Cursor = Cursors.Hand;
            btnUsersSB.FlatAppearance.BorderSize = 0;
            btnUsersSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnUsersSB.FlatStyle = FlatStyle.Flat;
            btnUsersSB.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsersSB.ForeColor = Color.White;
            btnUsersSB.Image = Properties.Resources.user2;
            btnUsersSB.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsersSB.Location = new Point(0, 232);
            btnUsersSB.Margin = new Padding(0);
            btnUsersSB.Name = "btnUsersSB";
            btnUsersSB.Padding = new Padding(23, 0, 0, 0);
            btnUsersSB.Size = new Size(329, 58);
            btnUsersSB.TabIndex = 3;
            btnUsersSB.Text = "         User Management";
            btnUsersSB.TextAlign = ContentAlignment.MiddleLeft;
            btnUsersSB.UseVisualStyleBackColor = false;
            btnUsersSB.Visible = false;
            btnUsersSB.Click += btnUsersSB_Click;
            // 
            // pnSBColor
            // 
            pnSBColor.BackColor = Color.Black;
            pnSBColor.Controls.Add(btnLogout);
            pnSBColor.Controls.Add(lbUsersName);
            pnSBColor.Controls.Add(lbUserRole);
            pnSBColor.Controls.Add(pcbxUserProf);
            pnSBColor.Dock = DockStyle.Fill;
            pnSBColor.Location = new Point(0, 665);
            pnSBColor.Margin = new Padding(0);
            pnSBColor.Name = "pnSBColor";
            pnSBColor.Size = new Size(327, 114);
            pnSBColor.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Right;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Image = Properties.Resources.logout;
            btnLogout.Location = new Point(258, 0);
            btnLogout.Margin = new Padding(0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(69, 114);
            btnLogout.TabIndex = 5;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lbUsersName
            // 
            lbUsersName.AutoEllipsis = true;
            lbUsersName.BackColor = Color.Transparent;
            lbUsersName.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbUsersName.ForeColor = Color.White;
            lbUsersName.Location = new Point(80, 35);
            lbUsersName.Margin = new Padding(4, 0, 4, 0);
            lbUsersName.Name = "lbUsersName";
            lbUsersName.Size = new Size(177, 28);
            lbUsersName.TabIndex = 6;
            lbUsersName.Text = "User User";
            lbUsersName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lbUserRole
            // 
            lbUserRole.AutoEllipsis = true;
            lbUserRole.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbUserRole.ForeColor = Color.White;
            lbUserRole.Location = new Point(82, 60);
            lbUserRole.Margin = new Padding(4, 0, 4, 0);
            lbUserRole.Name = "lbUserRole";
            lbUserRole.Size = new Size(175, 16);
            lbUserRole.TabIndex = 2;
            lbUserRole.Text = "Role";
            // 
            // pcbxUserProf
            // 
            pcbxUserProf.Image = Properties.Resources.user;
            pcbxUserProf.Location = new Point(27, 35);
            pcbxUserProf.Margin = new Padding(4, 3, 4, 3);
            pcbxUserProf.Name = "pcbxUserProf";
            pcbxUserProf.Size = new Size(48, 50);
            pcbxUserProf.SizeMode = PictureBoxSizeMode.Zoom;
            pcbxUserProf.TabIndex = 1;
            pcbxUserProf.TabStop = false;
            // 
            // pnHeaderSB
            // 
            pnHeaderSB.BackColor = Color.FromArgb(22, 35, 26);
            pnHeaderSB.Controls.Add(btnBurgerBarSB);
            pnHeaderSB.Controls.Add(btnTitleSB);
            pnHeaderSB.Dock = DockStyle.Fill;
            pnHeaderSB.Location = new Point(0, 0);
            pnHeaderSB.Margin = new Padding(0);
            pnHeaderSB.Name = "pnHeaderSB";
            pnHeaderSB.Size = new Size(327, 192);
            pnHeaderSB.TabIndex = 3;
            // 
            // btnBurgerBarSB
            // 
            btnBurgerBarSB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBurgerBarSB.BackColor = Color.FromArgb(69, 104, 130);
            btnBurgerBarSB.Cursor = Cursors.Hand;
            btnBurgerBarSB.FlatAppearance.BorderSize = 0;
            btnBurgerBarSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 76, 106);
            btnBurgerBarSB.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 104, 130);
            btnBurgerBarSB.FlatStyle = FlatStyle.Flat;
            btnBurgerBarSB.Image = Properties.Resources.burger_bar;
            btnBurgerBarSB.Location = new Point(264, 3);
            btnBurgerBarSB.Margin = new Padding(4, 3, 4, 3);
            btnBurgerBarSB.Name = "btnBurgerBarSB";
            btnBurgerBarSB.Size = new Size(59, 62);
            btnBurgerBarSB.TabIndex = 3;
            btnBurgerBarSB.UseVisualStyleBackColor = false;
            btnBurgerBarSB.Click += btnBurgerBarSB_Click;
            // 
            // btnTitleSB
            // 
            btnTitleSB.AutoSize = true;
            btnTitleSB.BackColor = Color.FromArgb(69, 104, 130);
            btnTitleSB.Dock = DockStyle.Fill;
            btnTitleSB.FlatAppearance.BorderSize = 0;
            btnTitleSB.FlatAppearance.MouseDownBackColor = Color.FromArgb(69, 104, 130);
            btnTitleSB.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 104, 130);
            btnTitleSB.FlatStyle = FlatStyle.Flat;
            btnTitleSB.Font = new Font("Coolvetica Rg", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTitleSB.ForeColor = Color.FromArgb(210, 193, 182);
            btnTitleSB.Location = new Point(0, 0);
            btnTitleSB.Margin = new Padding(0);
            btnTitleSB.Name = "btnTitleSB";
            btnTitleSB.Size = new Size(327, 192);
            btnTitleSB.TabIndex = 2;
            btnTitleSB.Text = "Prime Co. Maintenance";
            btnTitleSB.UseVisualStyleBackColor = false;
            // 
            // pnModuleFocused
            // 
            pnModuleFocused.BackColor = Color.FromArgb(22, 35, 26);
            pnModuleFocused.Controls.Add(requestManager1);
            pnModuleFocused.Controls.Add(userManager1);
            pnModuleFocused.Controls.Add(deptManager1);
            pnModuleFocused.Controls.Add(mainTypeManager1);
            pnModuleFocused.Controls.Add(persManager1);
            pnModuleFocused.Dock = DockStyle.Fill;
            pnModuleFocused.Location = new Point(327, 0);
            pnModuleFocused.Margin = new Padding(0);
            pnModuleFocused.Name = "pnModuleFocused";
            pnModuleFocused.Size = new Size(900, 779);
            pnModuleFocused.TabIndex = 1;
            // 
            // requestManager1
            // 
            requestManager1.Dock = DockStyle.Fill;
            requestManager1.Location = new Point(0, 0);
            requestManager1.Margin = new Padding(0);
            requestManager1.Name = "requestManager1";
            requestManager1.Size = new Size(900, 779);
            requestManager1.TabIndex = 4;
            requestManager1.Visible = false;
            // 
            // userManager1
            // 
            userManager1.BackColor = Color.FromArgb(69, 104, 130);
            userManager1.Dock = DockStyle.Fill;
            userManager1.Location = new Point(0, 0);
            userManager1.Margin = new Padding(0);
            userManager1.Name = "userManager1";
            userManager1.Size = new Size(900, 779);
            userManager1.TabIndex = 0;
            userManager1.Visible = false;
            // 
            // deptManager1
            // 
            deptManager1.Dock = DockStyle.Fill;
            deptManager1.Location = new Point(0, 0);
            deptManager1.Margin = new Padding(0);
            deptManager1.Name = "deptManager1";
            deptManager1.Size = new Size(900, 779);
            deptManager1.TabIndex = 1;
            deptManager1.Visible = false;
            // 
            // mainTypeManager1
            // 
            mainTypeManager1.Dock = DockStyle.Fill;
            mainTypeManager1.Location = new Point(0, 0);
            mainTypeManager1.Margin = new Padding(0);
            mainTypeManager1.Name = "mainTypeManager1";
            mainTypeManager1.Size = new Size(900, 779);
            mainTypeManager1.TabIndex = 3;
            mainTypeManager1.Visible = false;
            // 
            // persManager1
            // 
            persManager1.Dock = DockStyle.Fill;
            persManager1.Location = new Point(0, 0);
            persManager1.Margin = new Padding(0);
            persManager1.Name = "persManager1";
            persManager1.Size = new Size(900, 779);
            persManager1.TabIndex = 2;
            persManager1.Visible = false;
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblpnSTMenu);
            Margin = new Padding(0);
            Name = "MainDashboard";
            Size = new Size(1227, 779);
            Load += MainDashboard_Load;
            tblpnSTMenu.ResumeLayout(false);
            pnSidebar.ResumeLayout(false);
            tblpnSBLayout.ResumeLayout(false);
            flpnModulesSB.ResumeLayout(false);
            pnSBColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pcbxUserProf).EndInit();
            pnHeaderSB.ResumeLayout(false);
            pnHeaderSB.PerformLayout();
            pnModuleFocused.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblpnSTMenu;
        private System.Windows.Forms.Panel pnSidebar;
        private System.Windows.Forms.TableLayoutPanel tblpnSBLayout;
        private System.Windows.Forms.FlowLayoutPanel flpnModulesSB;
        private System.Windows.Forms.Button btnPersSB;
        private System.Windows.Forms.Button btnMainSB;
        private System.Windows.Forms.Button btnRequestsSB;
        private System.Windows.Forms.Button btnUsersSB;
        private System.Windows.Forms.Panel pnSBColor;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lbUserRole;
        private System.Windows.Forms.PictureBox pcbxUserProf;
        private System.Windows.Forms.Label lbUsersName;
        private System.Windows.Forms.Panel pnModuleFocused;
        private System.Windows.Forms.Button btnTitleSB;
        private System.Windows.Forms.Panel pnHeaderSB;
        private System.Windows.Forms.Button btnBurgerBarSB;
        private UserManager userManager1;
        private Button btnDeptSB;
        private DeptManager deptManager1;
        private PersManager persManager1;
        private MainTypeManager mainTypeManager1;
        private RequestManager requestManager1;
    }
}
