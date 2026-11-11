using System;
using System.Runtime.InteropServices;

namespace PrimeMaintenance
{
    public partial class AddMainPersForm : Form
    {

        private MainSystem sys;
        private Validator v;
        private PersonnelController pc;
        private int selectedId;
        private bool isEditMode = false;
        private MaintenancePersonnel selected;

        public AddMainPersForm()
        {
            InitializeComponent();
        }

        public AddMainPersForm(MainSystem system, int pers_id)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.pc = sys.PC;
            this.selectedId = pers_id;

            initialize();
        }
        public AddMainPersForm(MainSystem system, MaintenancePersonnel mainpers) : this(system, 0)
        {
            this.selected = mainpers;
            this.isEditMode = true;

            initializeEdit();
        }

        private void initialize()
        {
            Dictionary<string, string> genderSource = new Dictionary<string, string>();
            genderSource.Add("M", "Male");
            genderSource.Add("F", "Female");
            genderSource.Add("O", "Other");
            cmbxGender.DataSource = new BindingSource(genderSource, null);
            cmbxGender.DisplayMember = "Value";
            cmbxGender.ValueMember = "Key";

            Dictionary<string, string> civilSource = new Dictionary<string, string>();
            civilSource.Add("S", "Single");
            civilSource.Add("M", "Married");
            civilSource.Add("D", "Divorced");
            civilSource.Add("W", "Widowed");
            civilSource.Add("E", "Separated");
            cmbxCivil.DataSource = new BindingSource(civilSource, null);
            cmbxCivil.DisplayMember = "Value";
            cmbxCivil.ValueMember = "Key";
        }

        private void initializeEdit()
        {
            lbHeader.Text = "Edit Maintenance Personnel";
            lbFieldHeader.Text = "Edit Maintenance Personnel";
            btnAddMainPers.Text = "Confirm Personnel Changes";
            txbxJobTitle.Texts = selected.JobTitle;
            cmbxGender.SelectedValue = selected.Gender;
            cmbxCivil.SelectedValue = selected.CivilStatus;
            dtpBirthDate.Value = DateTime.Parse(selected.DateOfBirth);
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

            confirmationEdit();
        }

        private bool validateFields()
        {
            bool valid = true;

            lbJobTitleError.Visible = false;

            string jobtitle = v.readString(txbxJobTitle.Texts);
            if (jobtitle == null)
            {
                lbJobTitleError.Visible = true;
                lbJobTitleError.Text = "The field cannot be blank";
                valid = false;
            }

            if (cmbxCivil.SelectedItem == null || cmbxCivil.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a civil status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }

            if (cmbxGender.SelectedItem == null || cmbxGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }

            return valid;
        }

        private void confirmationEdit()
        {
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            if (isEditMode)
            {
                confirm.Header = "Edit Maintenance Personnel Prompt";
                confirm.Prompt = $"Edit maintenance personnel \"{selected.FullName}\"?";
            }
            else
            {
                confirm.Header = "Add Maintenance Personnel Prompt";
                confirm.Prompt = $"Add maintenance personnel \"{txbxJobTitle.Texts}\"?";
            }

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
                if (isEditMode)
                {
                    pc.UpdateMaintenancePersonnel(selected.MainPersId, txbxJobTitle.Texts, cmbxGender.SelectedValue.ToString(), cmbxCivil.SelectedValue.ToString(), dtpBirthDate.Value);
                }
                else
                {
                    pc.AddMaintenancePersonnel(selectedId.ToString(), txbxJobTitle.Texts, cmbxGender.SelectedValue.ToString(), cmbxCivil.SelectedValue.ToString(), dtpBirthDate.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
