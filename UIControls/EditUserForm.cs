using PrimeMaintenance.UIControls;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PrimeMaintenance
{
    public partial class EditUserForm : Form
    {

        private MainSystem sys;
        private Validator v;
        private UserController uc;

        UserAuth.User inUser;
        private string username;
        private string password;

        public EditUserForm()
        {
            InitializeComponent();
        }

        public EditUserForm(MainSystem system, UserAuth.User user)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.uc = sys.UC;
            this.inUser = user;

            initialize();
        }

        private void initialize()
        {
            txbxUsername.Texts = inUser.Username;
            cbAdmin.Checked = inUser.IsAdmin;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void pnHeader_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (!validateFields())
            {
                MessageBox.Show("Unexpected error occurred.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            username = v.readStringNoEnd(txbxUsername.Texts);
            password = v.readStringNoEnd(txbxPassword.Texts);

            if (uc.isDuplicate(username, inUser.UserID))
            {
                MessageBox.Show("Duplicate user found.", "User Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            confirmationAddUser();
        }

        private bool validateFields()
        {
            bool valid = true;

            lbUsernameError.Visible = false;
            lbPasswordError.Visible = false;

            string username = v.readStringNoEnd(txbxUsername.Texts);
            if (username == null)
            {
                lbUsernameError.Visible = true;
                lbUsernameError.Text = "The field cannot be blank";
                valid = false;
            }

            else if (!v.validateCharacters(username))
            {
                lbUsernameError.Visible = true;
                lbUsernameError.Text = "Invalid characters";
                valid = false;
            }

            else if (username.Length < 4)
            {
                lbUsernameError.Visible = true;
                lbUsernameError.Text = "Minimum of 4 characters";
                valid = false;
            }

            string password = v.readStringNoEnd(txbxPassword.Texts);
            if (password == null)
            {
                lbPasswordError.Visible = true;
                lbPasswordError.Text = "The field cannot be blank";
                valid = false;
            }

            else if (!v.validateCharacters(password))
            {
                lbPasswordError.Visible = true;
                lbPasswordError.Text = "Invalid characters";
                valid = false;
            }

            else if (password.Length < 4)
            {
                lbPasswordError.Visible = true;
                lbPasswordError.Text = "Minimum of 4 characters";
                valid = false;
            }

            return valid;
        }

        private void confirmationAddUser()
        {
            ConfirmationPrompt confirm = new ConfirmationPrompt();
            confirm.Header = "Edit User Prompt";
            confirm.Prompt = $"Confirm changes made?";

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                this.DialogResult = results;
                loadUser();
                this.Close();
            }
        }

        private void loadUser()
        {
            try
            {
                uc.UpdateUser(inUser.UserID, username, password, cbAdmin.Checked);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHidePass_Click(object sender, EventArgs e)
        {
            txbxPassword.PasswordChar = !txbxPassword.PasswordChar;
            btnHidePass.Image = txbxPassword.PasswordChar ? Properties.Resources.hideeye : Properties.Resources.openeye;
        }
    }
}
