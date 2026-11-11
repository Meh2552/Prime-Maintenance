using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace PrimeMaintenance
{
    public partial class EditRequesterForm : Form
    {
        private MainSystem sys;
        private Validator v;
        private PersonnelController pc;
        private Requester requester;

        public EditRequesterForm()
        {
            InitializeComponent();
        }

        public EditRequesterForm(MainSystem system, Requester requester)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.pc = sys.PC;
            this.requester = requester;

            initialize();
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

        private void initialize()
        {
            cmbxDepartment.DisplayMember = "IDNameDisplay";
            cmbxDepartment.ValueMember = "DeptID";

            List<Department> deptList = sys.DC.GetDepartmentList();
            bool found = false;
            foreach (Department dept in deptList)
            {
                if (dept.DeptID == requester.Department.DeptID)
                {
                    cmbxDepartment.SelectedItem = dept;
                    found = true;
                    break;
                }
            }

            if (!found && deptList.Count > 0)
            {
                deptList.Insert(0, requester.Department);
                cmbxDepartment.SelectedItem = requester.Department;
            }
            cmbxDepartment.DataSource = deptList;

            txbxFirstName.Texts = requester.FirstName;
            txbxMiddleName.Texts = requester.MiddleName;
            txbxLastName.Texts = requester.LastName;
            txbxMobileNo.Texts = requester.Mobile;
            txbxLandlineNo.Texts = requester.Landline;
            txbxEmail.Texts = requester.Email;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!validateFields())
            {
                MessageBox.Show("Process has been cancelled due to unexpected errors.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            confirmationAddProd();
        }

        private bool validateFields()
        {
            bool valid = true;

            lbFirstNameError.Visible = false;
            lbMiddleNameError.Visible = false;
            lbLastNameError.Visible = false;
            lbDepartmentError.Visible = false;
            lbContactInfoError.Visible = false;

            if (cmbxDepartment.SelectedItem == null || cmbxDepartment.SelectedIndex == -1)
            {
                lbDepartmentError.Visible = true;
                lbDepartmentError.Text = "The field cannot be blank";
                valid = false;
            }

            string fname = v.readString(txbxFirstName.Texts);
            if (fname == null)
            {
                lbFirstNameError.Visible = true;
                lbFirstNameError.Text = "The field cannot be blank";
                valid = false;
            }

            string mname = v.readString(txbxMiddleName.Texts);
            if (mname == null)
            {
                lbMiddleNameError.Visible = true;
                lbMiddleNameError.Text = "The field cannot be blank";
                valid = false;
            }

            string lname = v.readString(txbxLastName.Texts);
            if (lname == null)
            {
                lbLastNameError.Visible = true;
                lbLastNameError.Text = "The field cannot be blank";
                valid = false;
            }

            string mobile = v.readString(txbxMobileNo.Texts);
            if (mobile != null && !Regex.IsMatch(mobile, PersonnelController.MobileRegex))
            {
                lbContactInfoError.Visible = true;
                lbContactInfoError.Text = "Invalid mobile number format";
                valid = false;
            }
            
            string landline = v.readString(txbxLandlineNo.Texts);
            if (landline != null && !Regex.IsMatch(landline, PersonnelController.LandlineRegex))
            {
                lbContactInfoError.Visible = true;
                lbContactInfoError.Text = "Invalid landline number format";
                valid = false;
            }
            
            string email = v.readString(txbxEmail.Texts);
            if (email != null && !Regex.IsMatch(email, PersonnelController.EmailRegex))
            {
                lbContactInfoError.Visible = true;
                lbContactInfoError.Text = "Invalid email format";
                valid = false;
            }

            if (mobile == null && landline == null && email == null)
            {
                lbContactInfoError.Visible = true;
                lbContactInfoError.Text = "At least one field must be provided";
                valid = false;
            }

            return valid;
        }

        private void confirmationAddProd()
        {
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            confirm.Header = "Confirm Created Requester";
            confirm.Prompt = "Are you sure you want to create this requester: \r\n" + txbxFirstName.Texts + " "+ txbxMiddleName.Texts + " " + txbxLastName.Texts;
            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK) { 
                this.DialogResult = results;
                loadRequester();
                this.Close();
            }
        }
       
        private void loadRequester()
        {
            try
            {
                string fname = v.readString(txbxFirstName.Texts);
                string mname = v.readString(txbxMiddleName.Texts);
                string lname = v.readString(txbxLastName.Texts);
                string mobile = v.readString(txbxMobileNo.Texts);
                string landline = v.readString(txbxLandlineNo.Texts);
                string email = v.readString(txbxEmail.Texts);
                int deptId = Convert.ToInt32(cmbxDepartment.SelectedValue);

                pc.UpdateRequester(requester.Id, fname, mname, lname, mobile, landline, email, deptId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.");
            }
        }
    }
}
