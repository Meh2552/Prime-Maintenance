using System;
using System.Diagnostics;

namespace PrimeMaintenance
{
    public partial class Login : UserControl
    {
        // Mostly for ease of reference
        private MainSystem sys;
        private Validator v;
        private UserController uc;

        public Login()
        {
            InitializeComponent();
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            v = sys.VAL;
            uc = sys.UC;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string inuser = v.readStringNoEnd(txbxUsername.Texts), inpass = v.readStringNoEnd(txbxPassword.Texts);

                if (string.IsNullOrEmpty(inuser) || string.IsNullOrEmpty(inpass))
                {
                    loginResult("Please fill in the fields above");
                }

                else if (!v.validateCharacters(inuser) || !v.validateCharacters(inpass))
                {
                    loginResult("Invalid characters (Only letters, numbers, and certain symbols)");
                }

                else if (uc.Login(inuser, inpass))
                {
                    WindowHandler.switchControl(tblpnUserAuthSplit, tblpnUATransition);
                    await Task.Delay(4000);
                    sys.DASH.start();
                    WindowHandler.switchControl(this, sys.DASH);
                    sys.DASH.btnPersSB_Click(null, null);
                }

                else
                {
                    loginResult("Invalid username or password");
                }
            }

            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                MessageBox.Show("Login failed, please try again", "User Authorization has encountered an error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                loginResult("Login failed, please try again");
            }
        }

        private void loginResult(string message)
        {
            WindowHandler.changeLbTxt(lbUserFormErr, message);
            txbxUsername.Focus();
        }

        // Changes the image based on the state of the hide button in the password and hides the inputted data and vice versa
        private void btnHidePass_Click(object sender, EventArgs e)
        { 
            txbxPassword.PasswordChar = !txbxPassword.PasswordChar;
            btnHidePass.Image = txbxPassword.PasswordChar ? Properties.Resources.hideeye : Properties.Resources.openeye;
        }

        // Disables copying the password
        private void txbxPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void txbxPassword_Enter(object sender, EventArgs e)
        {
            btnHidePass.Visible = true;
        }

        private void txbxPassword_Leave(object sender, EventArgs e)
        {
            btnHidePass.Visible = false;
        }

        public void Logout(Control from)
        {
            UserAuth.CurrentUser = null;
            txbxUsername.Texts = "";
            txbxPassword.Texts = "";
            lbUserFormErr.Visible = false;
            WindowHandler.switchControl(tblpnUATransition, tblpnUserAuthSplit);
            WindowHandler.switchControl(from, sys.LOGIN);
        }
    }
}
