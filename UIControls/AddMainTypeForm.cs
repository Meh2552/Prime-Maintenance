using System;
using System.Runtime.InteropServices;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace PrimeMaintenance
{
    public partial class AddMainTypeForm : Form
    {
        private MainSystem sys;
        private Validator v;
        private MaintenanceController mc;
        private MaintenanceType selected;
        private string name;
        private string description;
        private bool isEditMode = false;

        public AddMainTypeForm()
        {
            InitializeComponent();
        }

        public AddMainTypeForm(MainSystem system)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.mc = sys.MC;
        }

        public AddMainTypeForm(MainSystem system, MaintenanceType selected) : this(system)
        {
            this.selected = selected;
            txbxName.Texts = selected.Name;
            txbxDescription.Text = selected.Description;
            isEditMode = true;

            lbHeader.Text = "Edit Maintenance Type";
            lbFieldHeader.Text = "Edit Maintenance Type";
            btnAddUser.Text = "Save Maintenance Type Changes";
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
            description = v.readStringNoEnd(txbxDescription.Text);

            bool checkDuplicate = isEditMode ? mc.isDuplicate(name, selected.TypeId) : mc.isDuplicate(name);
            if (checkDuplicate)
            {
                MessageBox.Show("Duplicate maintenance type found.", "Maintenance Type Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            confirmationAddUser();

        }

        private bool validateFields()
        {
            bool valid = true;

            lbNameError.Visible = false;

            string name = v.readString(txbxName.Texts);
            if (name == null)
            {
                lbNameError.Visible = true;
                lbNameError.Text = "The field cannot be blank";
                valid = false;
            }

            return valid;
        }

        private void confirmationAddUser()
        {   
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            if (isEditMode)
            {
                confirm.Header = "Edit Maintenance Type Prompt";
                confirm.Prompt = $"Edit maintenance type \"{name}\"?";
            }
            else
            {
                confirm.Header = "Create Maintenance Type Prompt";
                confirm.Prompt = $"Add new maintenance type \"{name}\"?";
            }

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                this.DialogResult = results;
                loadMaintenanceType();
                this.Close();
            }
        }

        private void loadMaintenanceType()
        {
            try
            {
                if (isEditMode)
                {
                    mc.UpdateMaintenanceType(selected.TypeId, name, description);
                }
                else
                {
                    mc.AddMaintenanceType(name, description);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
