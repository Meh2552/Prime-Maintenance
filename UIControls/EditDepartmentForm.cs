using System;
using System.Runtime.InteropServices;

namespace PrimeMaintenance
{
    public partial class EditDepartmentForm : Form
    {

        private MainSystem sys;
        private Validator v;
        private DeptController dc;
        private Department dept;
        private string name;
        private string location;
        private string description;

        public EditDepartmentForm()
        {
            InitializeComponent();
        }

        public EditDepartmentForm(MainSystem system, Department dept)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.dc = sys.DC;
            this.dept = dept;

            initialize(dept);
        }

        private void initialize(Department dept)
        {
            txbxName.Texts = dept.Name;
            txbxLocation.Texts = dept.Location;
            txbxDescription.Text = dept.Description;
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

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!validateFields())
            {
                MessageBox.Show("Unexpected error occurred.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               return;
            }

            name = v.readString(txbxName.Texts);
            location = v.readString(txbxLocation.Texts);
            description = v.readStringNoEnd(txbxDescription.Text);

            bool checkDuplicate = dc.isDuplicate(name, dept.DeptID);
            if (checkDuplicate)
            {
                MessageBox.Show("Duplicate department found.", "Department Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            confirmationEdit();

        }

        private bool validateFields()
        {
            bool valid = true;

            lbNameError.Visible = false;
            lbLocationError.Visible = false;

            string name = v.readString(txbxName.Texts);
            if (name == null)
            {
                lbNameError.Visible = true;
                lbNameError.Text = "The field cannot be blank";
                valid = false;
            }

            string location = v.readString(txbxLocation.Texts);
            if (location == null)
            {
                lbLocationError.Visible = true;
                lbLocationError.Text = "The field cannot be blank";
                valid = false;
            }

            return valid;
        }

        private void confirmationEdit()
        {   
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            confirm.Header = "Edit Department Prompt";
            confirm.Prompt = $"Edit department \"{name}\"?";

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                this.DialogResult = results;
                loadDepartment();
                this.Close();
            }
        }

        private void loadDepartment()
        {
            try
            {
                dc.UpdateDepartment(dept.DeptID, name, location, description);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
