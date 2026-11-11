using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PrimeMaintenance.UIControls
{
    public partial class ConfirmationPrompt : Form
    {
        private string prompt;
        private string header;
        private string button1Txt;
        private string button2Txt;

        public ConfirmationPrompt()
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

        [Category("Prompt Fields")]
        [DefaultValue("Are you sure you want to exit the program?")]
        public string Prompt
        {
            get { return prompt; }
            set 
            { 
                prompt = value;
                lbPrompt.Text = prompt;
            }
        }

        [Category("Prompt Fields")]
        [DefaultValue("Header of Confirm")]
        public string Header
        {
            get { return header; }
            set 
            { 
                header = value;
                lbHeader.Text = header;
            }
        }

        [Category("Prompt Fields")]
        [DefaultValue("Confirm")]
        public string Button1Text
        {
            get { return button1Txt; }
            set 
            { 
                button1Txt = value; 
                btnConfirm.Text = button1Txt;
            }
        }

        [Category("Prompt Fields")]
        [DefaultValue("Cancel")]
        public string Button2Text
        {
            get { return button2Txt; }
            set 
            { 
                button2Txt = value; 
                btnExit.Text = button2Txt;
            }
        }
    }
}
