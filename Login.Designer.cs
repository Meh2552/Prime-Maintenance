namespace PrimeMaintenance
{
    partial class Login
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
            pnUserAuth = new Panel();
            tblpnUserAuthSplit = new TableLayoutPanel();
            tblpnUserAuth = new TableLayoutPanel();
            lbProjTitle = new Label();
            pnUserForm = new Panel();
            tblpnUserForm = new TableLayoutPanel();
            pcBxUALogo = new PictureBox();
            lbUserFormErr = new Label();
            btnLogin = new Button();
            lbPassw = new Label();
            lbUsername = new Label();
            lbUALogo = new Label();
            pnPassword = new Panel();
            btnHidePass = new Button();
            txbxPassword = new PrimeMaintenance.UIElements.RoundedTxBx();
            txbxUsername = new PrimeMaintenance.UIElements.RoundedTxBx();
            pnUserAuthBackground = new Panel();
            pcBxUserAuthBackground = new PictureBox();
            tblpnUATransition = new TableLayoutPanel();
            lbTransition = new Label();
            pcbxLoading = new PictureBox();
            pnUserAuth.SuspendLayout();
            tblpnUserAuthSplit.SuspendLayout();
            tblpnUserAuth.SuspendLayout();
            pnUserForm.SuspendLayout();
            tblpnUserForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcBxUALogo).BeginInit();
            pnPassword.SuspendLayout();
            pnUserAuthBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcBxUserAuthBackground).BeginInit();
            tblpnUATransition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbxLoading).BeginInit();
            SuspendLayout();
            // 
            // pnUserAuth
            // 
            pnUserAuth.BackColor = Color.FromArgb(254, 182, 66);
            pnUserAuth.Controls.Add(tblpnUserAuthSplit);
            pnUserAuth.Controls.Add(tblpnUATransition);
            pnUserAuth.Dock = DockStyle.Fill;
            pnUserAuth.Location = new Point(0, 0);
            pnUserAuth.Margin = new Padding(0);
            pnUserAuth.Name = "pnUserAuth";
            pnUserAuth.Size = new Size(1400, 779);
            pnUserAuth.TabIndex = 1;
            // 
            // tblpnUserAuthSplit
            // 
            tblpnUserAuthSplit.BackColor = Color.FromArgb(238, 238, 238);
            tblpnUserAuthSplit.ColumnCount = 2;
            tblpnUserAuthSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57.65306F));
            tblpnUserAuthSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.34694F));
            tblpnUserAuthSplit.Controls.Add(tblpnUserAuth, 0, 0);
            tblpnUserAuthSplit.Controls.Add(pnUserAuthBackground, 1, 0);
            tblpnUserAuthSplit.Dock = DockStyle.Fill;
            tblpnUserAuthSplit.Location = new Point(0, 0);
            tblpnUserAuthSplit.Margin = new Padding(0);
            tblpnUserAuthSplit.Name = "tblpnUserAuthSplit";
            tblpnUserAuthSplit.RowCount = 1;
            tblpnUserAuthSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpnUserAuthSplit.Size = new Size(1400, 779);
            tblpnUserAuthSplit.TabIndex = 3;
            // 
            // tblpnUserAuth
            // 
            tblpnUserAuth.BackColor = Color.FromArgb(22, 35, 26);
            tblpnUserAuth.ColumnCount = 3;
            tblpnUserAuth.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.16716F));
            tblpnUserAuth.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53.66569F));
            tblpnUserAuth.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.16716F));
            tblpnUserAuth.Controls.Add(lbProjTitle, 1, 0);
            tblpnUserAuth.Controls.Add(pnUserForm, 1, 1);
            tblpnUserAuth.Dock = DockStyle.Fill;
            tblpnUserAuth.Location = new Point(0, 0);
            tblpnUserAuth.Margin = new Padding(0);
            tblpnUserAuth.Name = "tblpnUserAuth";
            tblpnUserAuth.RowCount = 3;
            tblpnUserAuth.RowStyles.Add(new RowStyle(SizeType.Percent, 25.78616F));
            tblpnUserAuth.RowStyles.Add(new RowStyle(SizeType.Percent, 61.47799F));
            tblpnUserAuth.RowStyles.Add(new RowStyle(SizeType.Percent, 12.57862F));
            tblpnUserAuth.Size = new Size(807, 779);
            tblpnUserAuth.TabIndex = 2;
            // 
            // lbProjTitle
            // 
            lbProjTitle.BackColor = Color.Transparent;
            lbProjTitle.Dock = DockStyle.Fill;
            lbProjTitle.Font = new Font("Coolvetica Rg", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbProjTitle.ForeColor = Color.FromArgb(210, 193, 182);
            lbProjTitle.ImageAlign = ContentAlignment.BottomCenter;
            lbProjTitle.Location = new Point(190, 0);
            lbProjTitle.Margin = new Padding(4, 0, 4, 0);
            lbProjTitle.Name = "lbProjTitle";
            lbProjTitle.Size = new Size(425, 201);
            lbProjTitle.TabIndex = 1;
            lbProjTitle.Text = "Prime Co. Maintenance";
            lbProjTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnUserForm
            // 
            pnUserForm.BackColor = Color.FromArgb(238, 238, 238);
            pnUserForm.Controls.Add(tblpnUserForm);
            pnUserForm.Dock = DockStyle.Fill;
            pnUserForm.Location = new Point(186, 201);
            pnUserForm.Margin = new Padding(0);
            pnUserForm.Name = "pnUserForm";
            pnUserForm.Size = new Size(433, 479);
            pnUserForm.TabIndex = 4;
            // 
            // tblpnUserForm
            // 
            tblpnUserForm.BackColor = Color.FromArgb(69, 104, 130);
            tblpnUserForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblpnUserForm.Controls.Add(pcBxUALogo, 0, 0);
            tblpnUserForm.Controls.Add(lbUserFormErr, 0, 6);
            tblpnUserForm.Controls.Add(btnLogin, 0, 7);
            tblpnUserForm.Controls.Add(lbPassw, 0, 4);
            tblpnUserForm.Controls.Add(lbUsername, 0, 2);
            tblpnUserForm.Controls.Add(lbUALogo, 0, 1);
            tblpnUserForm.Controls.Add(pnPassword, 0, 5);
            tblpnUserForm.Controls.Add(txbxUsername, 0, 3);
            tblpnUserForm.Dock = DockStyle.Fill;
            tblpnUserForm.Location = new Point(0, 0);
            tblpnUserForm.Margin = new Padding(0);
            tblpnUserForm.Name = "tblpnUserForm";
            tblpnUserForm.RowCount = 8;
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Percent, 63.5659027F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Percent, 17.0542622F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Percent, 19.3798447F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tblpnUserForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tblpnUserForm.Size = new Size(433, 479);
            tblpnUserForm.TabIndex = 2;
            // 
            // pcBxUALogo
            // 
            pcBxUALogo.Anchor = AnchorStyles.Bottom;
            pcBxUALogo.BackColor = Color.White;
            pcBxUALogo.ErrorImage = null;
            pcBxUALogo.Image = Properties.Resources.PMlogo;
            pcBxUALogo.Location = new Point(168, 65);
            pcBxUALogo.Margin = new Padding(0);
            pcBxUALogo.MaximumSize = new Size(140, 138);
            pcBxUALogo.Name = "pcBxUALogo";
            pcBxUALogo.Size = new Size(97, 97);
            pcBxUALogo.SizeMode = PictureBoxSizeMode.Zoom;
            pcBxUALogo.TabIndex = 6;
            pcBxUALogo.TabStop = false;
            // 
            // lbUserFormErr
            // 
            lbUserFormErr.Dock = DockStyle.Fill;
            lbUserFormErr.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbUserFormErr.ForeColor = Color.FromArgb(255, 150, 150);
            lbUserFormErr.Location = new Point(12, 385);
            lbUserFormErr.Margin = new Padding(12, 0, 0, 3);
            lbUserFormErr.Name = "lbUserFormErr";
            lbUserFormErr.Size = new Size(421, 25);
            lbUserFormErr.TabIndex = 5;
            lbUserFormErr.Text = "Password";
            lbUserFormErr.TextAlign = ContentAlignment.BottomLeft;
            lbUserFormErr.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Black;
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.Window;
            btnLogin.Location = new Point(12, 419);
            btnLogin.Margin = new Padding(12, 6, 12, 12);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(409, 48);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lbPassw
            // 
            lbPassw.Dock = DockStyle.Fill;
            lbPassw.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbPassw.ForeColor = Color.White;
            lbPassw.Location = new Point(12, 313);
            lbPassw.Margin = new Padding(12, 12, 0, 3);
            lbPassw.Name = "lbPassw";
            lbPassw.Size = new Size(421, 22);
            lbPassw.TabIndex = 3;
            lbPassw.Text = "Password";
            lbPassw.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lbUsername
            // 
            lbUsername.Dock = DockStyle.Fill;
            lbUsername.Font = new Font("Microsoft YaHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbUsername.ForeColor = Color.White;
            lbUsername.Location = new Point(12, 217);
            lbUsername.Margin = new Padding(12, 12, 0, 3);
            lbUsername.Name = "lbUsername";
            lbUsername.Size = new Size(421, 34);
            lbUsername.TabIndex = 0;
            lbUsername.Text = "Username";
            lbUsername.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lbUALogo
            // 
            lbUALogo.AutoSize = true;
            lbUALogo.Dock = DockStyle.Fill;
            lbUALogo.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbUALogo.ForeColor = Color.White;
            lbUALogo.Location = new Point(0, 168);
            lbUALogo.Margin = new Padding(0, 6, 0, 0);
            lbUALogo.Name = "lbUALogo";
            lbUALogo.Size = new Size(433, 37);
            lbUALogo.TabIndex = 7;
            lbUALogo.Text = "Prime Maintenance Login";
            lbUALogo.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnPassword
            // 
            pnPassword.Controls.Add(btnHidePass);
            pnPassword.Controls.Add(txbxPassword);
            pnPassword.Dock = DockStyle.Fill;
            pnPassword.Location = new Point(0, 338);
            pnPassword.Margin = new Padding(0);
            pnPassword.Name = "pnPassword";
            pnPassword.Padding = new Padding(12, 0, 12, 12);
            pnPassword.Size = new Size(433, 47);
            pnPassword.TabIndex = 2;
            // 
            // btnHidePass
            // 
            btnHidePass.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHidePass.BackColor = SystemColors.Window;
            btnHidePass.Cursor = Cursors.Hand;
            btnHidePass.FlatAppearance.BorderSize = 0;
            btnHidePass.FlatAppearance.MouseDownBackColor = Color.White;
            btnHidePass.FlatAppearance.MouseOverBackColor = Color.White;
            btnHidePass.FlatStyle = FlatStyle.Flat;
            btnHidePass.Image = Properties.Resources.hideeye;
            btnHidePass.Location = new Point(377, 5);
            btnHidePass.Margin = new Padding(0);
            btnHidePass.Name = "btnHidePass";
            btnHidePass.Size = new Size(35, 29);
            btnHidePass.TabIndex = 4;
            btnHidePass.UseVisualStyleBackColor = false;
            btnHidePass.Visible = false;
            btnHidePass.Click += btnHidePass_Click;
            // 
            // txbxPassword
            // 
            txbxPassword.BackColor = SystemColors.Window;
            txbxPassword.BorderColor = Color.DarkGray;
            txbxPassword.BorderRadius = 5;
            txbxPassword.Dock = DockStyle.Fill;
            txbxPassword.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxPassword.ForeColor = Color.FromArgb(64, 64, 64);
            txbxPassword.Location = new Point(12, 0);
            txbxPassword.Margin = new Padding(10, 4, 10, 4);
            txbxPassword.MaxLength = 20;
            txbxPassword.Name = "txbxPassword";
            txbxPassword.Padding = new Padding(10, 7, 10, 7);
            txbxPassword.PasswordChar = true;
            txbxPassword.PlaceholderText = "Password";
            txbxPassword.Size = new Size(409, 36);
            txbxPassword.TabIndex = 9;
            txbxPassword.Enter += txbxPassword_Enter;
            txbxPassword.Leave += txbxPassword_Leave;
            // 
            // txbxUsername
            // 
            txbxUsername.BackColor = SystemColors.Window;
            txbxUsername.BorderColor = Color.DarkGray;
            txbxUsername.BorderRadius = 5;
            txbxUsername.Dock = DockStyle.Fill;
            txbxUsername.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbxUsername.ForeColor = Color.FromArgb(64, 64, 64);
            txbxUsername.Location = new Point(10, 258);
            txbxUsername.Margin = new Padding(10, 4, 10, 4);
            txbxUsername.MaxLength = 20;
            txbxUsername.Name = "txbxUsername";
            txbxUsername.Padding = new Padding(10, 7, 10, 7);
            txbxUsername.PlaceholderText = "Username";
            txbxUsername.Size = new Size(413, 36);
            txbxUsername.TabIndex = 8;
            // 
            // pnUserAuthBackground
            // 
            pnUserAuthBackground.BackColor = Color.FromArgb(22, 35, 26);
            pnUserAuthBackground.Controls.Add(pcBxUserAuthBackground);
            pnUserAuthBackground.Dock = DockStyle.Fill;
            pnUserAuthBackground.Location = new Point(807, 0);
            pnUserAuthBackground.Margin = new Padding(0);
            pnUserAuthBackground.Name = "pnUserAuthBackground";
            pnUserAuthBackground.Size = new Size(593, 779);
            pnUserAuthBackground.TabIndex = 5;
            // 
            // pcBxUserAuthBackground
            // 
            pcBxUserAuthBackground.BackColor = Color.FromArgb(22, 35, 26);
            pcBxUserAuthBackground.Dock = DockStyle.Fill;
            pcBxUserAuthBackground.Image = Properties.Resources.building_stock;
            pcBxUserAuthBackground.Location = new Point(0, 0);
            pcBxUserAuthBackground.Margin = new Padding(0);
            pcBxUserAuthBackground.Name = "pcBxUserAuthBackground";
            pcBxUserAuthBackground.Size = new Size(593, 779);
            pcBxUserAuthBackground.SizeMode = PictureBoxSizeMode.CenterImage;
            pcBxUserAuthBackground.TabIndex = 0;
            pcBxUserAuthBackground.TabStop = false;
            // 
            // tblpnUATransition
            // 
            tblpnUATransition.BackColor = Color.White;
            tblpnUATransition.ColumnCount = 3;
            tblpnUATransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblpnUATransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblpnUATransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblpnUATransition.Controls.Add(lbTransition, 1, 1);
            tblpnUATransition.Controls.Add(pcbxLoading, 1, 2);
            tblpnUATransition.Dock = DockStyle.Fill;
            tblpnUATransition.Location = new Point(0, 0);
            tblpnUATransition.Margin = new Padding(0);
            tblpnUATransition.Name = "tblpnUATransition";
            tblpnUATransition.RowCount = 4;
            tblpnUATransition.RowStyles.Add(new RowStyle(SizeType.Percent, 19.81132F));
            tblpnUATransition.RowStyles.Add(new RowStyle(SizeType.Percent, 30.03145F));
            tblpnUATransition.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tblpnUATransition.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblpnUATransition.Size = new Size(1400, 779);
            tblpnUATransition.TabIndex = 4;
            tblpnUATransition.Visible = false;
            // 
            // lbTransition
            // 
            lbTransition.AutoSize = true;
            lbTransition.BackColor = Color.Transparent;
            lbTransition.Dock = DockStyle.Fill;
            lbTransition.Font = new Font("Coolvetica Rg", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTransition.ForeColor = Color.Black;
            lbTransition.Location = new Point(284, 154);
            lbTransition.Margin = new Padding(4, 0, 4, 0);
            lbTransition.Name = "lbTransition";
            lbTransition.Padding = new Padding(0, 0, 0, 23);
            lbTransition.Size = new Size(832, 234);
            lbTransition.TabIndex = 0;
            lbTransition.Text = "Login Successful, now loading...";
            lbTransition.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pcbxLoading
            // 
            pcbxLoading.BackgroundImageLayout = ImageLayout.Zoom;
            pcbxLoading.Dock = DockStyle.Fill;
            pcbxLoading.Image = Properties.Resources.load_gif;
            pcbxLoading.Location = new Point(284, 391);
            pcbxLoading.Margin = new Padding(4, 3, 4, 3);
            pcbxLoading.Name = "pcbxLoading";
            pcbxLoading.Size = new Size(832, 228);
            pcbxLoading.SizeMode = PictureBoxSizeMode.Zoom;
            pcbxLoading.TabIndex = 1;
            pcbxLoading.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnUserAuth);
            Margin = new Padding(0);
            Name = "Login";
            Size = new Size(1400, 779);
            pnUserAuth.ResumeLayout(false);
            tblpnUserAuthSplit.ResumeLayout(false);
            tblpnUserAuth.ResumeLayout(false);
            pnUserForm.ResumeLayout(false);
            tblpnUserForm.ResumeLayout(false);
            tblpnUserForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcBxUALogo).EndInit();
            pnPassword.ResumeLayout(false);
            pnUserAuthBackground.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pcBxUserAuthBackground).EndInit();
            tblpnUATransition.ResumeLayout(false);
            tblpnUATransition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbxLoading).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnUserAuth;
        private System.Windows.Forms.TableLayoutPanel tblpnUserAuthSplit;
        private System.Windows.Forms.TableLayoutPanel tblpnUserAuth;
        private System.Windows.Forms.Label lbProjTitle;
        private System.Windows.Forms.Panel pnUserForm;
        private System.Windows.Forms.TableLayoutPanel tblpnUserForm;
        private System.Windows.Forms.Label lbUserFormErr;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lbPassw;
        private System.Windows.Forms.Label lbUsername;
        private System.Windows.Forms.PictureBox pcBxUALogo;
        private System.Windows.Forms.Label lbUALogo;
        private System.Windows.Forms.Panel pnUserAuthBackground;
        private System.Windows.Forms.PictureBox pcBxUserAuthBackground;
        private System.Windows.Forms.TableLayoutPanel tblpnUATransition;
        private System.Windows.Forms.Label lbTransition;
        private System.Windows.Forms.PictureBox pcbxLoading;
        private System.Windows.Forms.Panel pnPassword;
        private System.Windows.Forms.Button btnHidePass;
        private UIElements.RoundedTxBx txbxUsername;
        private UIElements.RoundedTxBx txbxPassword;
    }
}
