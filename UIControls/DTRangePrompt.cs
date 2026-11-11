using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PrimeMaintenance.UIControls
{
    public partial class DTRangePrompt : Form
    {
        public DTRangePrompt()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void lbHeader_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        public bool IsFromChecked
        {
            get { return cbFrom.Checked; }
        }

        public bool IsToChecked
        {
            get { return cbTo.Checked; }
        }

        public string FromDateTime
        {
            get { return dtpFrom.Value.ToString("yyyy-MM-dd HH:mm:ss"); }
        }

        public string ToDateTime
        {
            get { return dtpTo.Value.ToString("yyyy-MM-dd HH:mm:ss"); }
        }
    }
}
