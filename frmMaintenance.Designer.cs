namespace PrimeMaintenance
{
    partial class frmMaintenance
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
            pnPMHub = new Panel();
            login1 = new Login();
            mainDash1 = new MainDashboard();
            pnPMHub.SuspendLayout();
            SuspendLayout();
            // 
            // pnPMHub
            // 
            pnPMHub.BackColor = Color.FromArgb(27, 60, 83);
            pnPMHub.Controls.Add(login1);
            pnPMHub.Controls.Add(mainDash1);
            pnPMHub.Dock = DockStyle.Fill;
            pnPMHub.Location = new Point(0, 0);
            pnPMHub.Margin = new Padding(0);
            pnPMHub.Name = "pnPMHub";
            pnPMHub.Size = new Size(1184, 636);
            pnPMHub.TabIndex = 0;
            // 
            // login1
            // 
            login1.Dock = DockStyle.Fill;
            login1.Location = new Point(0, 0);
            login1.Margin = new Padding(0);
            login1.Name = "login1";
            login1.Size = new Size(1184, 636);
            login1.TabIndex = 0;
            // 
            // mainDash1
            // 
            mainDash1.Dock = DockStyle.Fill;
            mainDash1.Location = new Point(0, 0);
            mainDash1.Margin = new Padding(0);
            mainDash1.Name = "mainDash1";
            mainDash1.Size = new Size(1184, 636);
            mainDash1.TabIndex = 1;
            mainDash1.Visible = false;
            // 
            // frmMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 636);
            Controls.Add(pnPMHub);
            MinimumSize = new Size(1200, 675);
            Name = "frmMaintenance";
            Text = "Prime Co. Maintenance";
            pnPMHub.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnPMHub;
        private Login login1;
        private MainDashboard mainDash1;
    }
}