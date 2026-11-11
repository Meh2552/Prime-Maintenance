using PrimeMaintenance.UIControls;
using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace PrimeMaintenance
{
    public partial class AddRequestForm : Form
    {
        private MainSystem sys;
        private Validator v;
        private RequestController rc;
        private PersonnelController pc;
        private int requester;
        private UserAuth.User user;
        private Request selected;
        private BindingList<MaintenancePersonnel> mainPersList;
        private bool isEditMode = false;

        public AddRequestForm()
        {
            InitializeComponent();
        }

        public AddRequestForm(MainSystem system, UserAuth.User user)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;
            this.rc = sys.RC;
            this.pc = sys.PC;
            this.user = user;

            initialize();
        }

        public AddRequestForm(MainSystem system, UserAuth.User user, Request request) : this(system, user)
        {
            this.isEditMode = true;
            selected = request;

            initializeEdit();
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
            cmbxDepartment.DataSource = sys.DC.GetDepartmentList();

            cmbxMainType.DisplayMember = "IDNameDisplay";
            cmbxMainType.ValueMember = "TypeID";
            cmbxMainType.DataSource = sys.MC.GetMaintenanceTypeList();

            Dictionary<string, string> statusSource = new Dictionary<string, string>();
            statusSource.Add("C", "Completed");
            statusSource.Add("P", "Pending");
            statusSource.Add("O", "Ongoing");
            cmbxStatus.DataSource = new BindingSource(statusSource, null);
            cmbxStatus.DisplayMember = "Value";
            cmbxStatus.ValueMember = "Key";

            Personnel person = user.Person;
            cmbxDepartment.SelectedValue = person.Department.DeptID;
            cmbxStatus.SelectedValue = "P";
            txbxRequester.Texts = $"{person.IDNameDisplay}";
            requester = person.Id;
        }

        private void initializeEdit()
        {
            lbHeader.Text = "Edit Request";
            btnCreateRequest.Text = "Confirm Changes";

            txbxTitle.Texts = selected.Name;
            txbxLocation.Texts = selected.Location;
            cmbxDepartment.SelectedValue = selected.Dept.DeptID;
            cmbxMainType.SelectedValue = selected.MainType.TypeId;
            cmbxStatus.SelectedValue = selected.Status;
            txbxRequester.Texts = $"{selected.Requester.IDNameDisplay}";
            requester = selected.Requester.Id;
            mainPersList = selected.MainPers == null
                ? new BindingList<MaintenancePersonnel>()
                : new BindingList<MaintenancePersonnel>(selected.MainPers);
            loadMPGrid();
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

            lbTitleError.Visible = false;
            lbLocationError.Visible = false;
            lbDepartmentError.Visible = false;
            lbMainTypeError.Visible = false;
            lbStatusError.Visible = false;

            if (cmbxDepartment.SelectedItem == null || cmbxDepartment.SelectedIndex == -1)
            {
                lbDepartmentError.Visible = true;
                lbDepartmentError.Text = "The field cannot be blank";
                valid = false;
            }

            if (cmbxMainType.SelectedItem == null || cmbxMainType.SelectedIndex == -1)
            {
                lbMainTypeError.Visible = true;
                lbMainTypeError.Text = "The field cannot be blank";
                valid = false;
            }

            if (cmbxStatus.SelectedItem == null || cmbxStatus.SelectedIndex == -1)
            {
                lbStatusError.Visible = true;
                lbStatusError.Text = "The field cannot be blank";
                valid = false;
            }

            string title = v.readString(txbxTitle.Texts);
            if (title == null)
            {
                lbTitleError.Visible = true;
                lbTitleError.Text = "The field cannot be blank";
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

        private void confirmationAddProd()
        {
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            if (isEditMode)
            {
                confirm.Header = "Confirm Edit Request";
                confirm.Prompt = "Are you sure you confirm changes made to this request: \r\n" + txbxTitle.Texts;
            }
            else
            {
                confirm.Header = "Confirm Created Request";
                confirm.Prompt = "Are you sure you want to create this request: \r\n" + txbxTitle.Texts;
            }

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                this.DialogResult = results;
                loadRequest();
                this.Close();
            }
        }

        private void loadRequest()
        {
            try
            {
                string title = v.readString(txbxTitle.Texts);
                string location = v.readString(txbxLocation.Texts);
                int deptId = Convert.ToInt32(cmbxDepartment.SelectedValue);
                int mainTypeId = Convert.ToInt32(cmbxMainType.SelectedValue);
                string status = cmbxStatus.SelectedValue?.ToString() ?? "P";
                List<MaintenancePersonnel> mainPers = mainPersList == null
                    ? new List<MaintenancePersonnel>()
                    : new List<MaintenancePersonnel>(mainPersList);

                if (isEditMode)
                {
                    rc.UpdateRequest(selected.Id, requester, mainTypeId, deptId,
                        location, status, title, mainPers);
                }
                else
                {
                    rc.AddRequest(requester, mainTypeId, deptId,
                        location, status, title, mainPers);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMainPers_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = pc.GetMainPers();
                GridPickerPrompt prompt = new GridPickerPrompt(sys, dt);

                prompt.GetCellFormat = mainpersCellFormat;
                prompt.GetGridFormat = mainpersGridFormat;
                prompt.GetDescribe = mainpersDescribe;

                DialogResult results = prompt.ShowDialog(this);
                if (results == DialogResult.OK)
                {
                    MaintenancePersonnel person = (MaintenancePersonnel)pc.LoadPerson(Convert.ToInt32(prompt.SelectedRow["pers_id"]));
                    if (mainPersList == null) mainPersList = new BindingList<MaintenancePersonnel>();
                    if (mainPersList.Count > 0)
                    {
                        foreach (MaintenancePersonnel mp in mainPersList)
                        {
                            if (mp.MainPersId == person.MainPersId)
                            {
                                MessageBox.Show("This maintenance personnel is already added.");
                                return;
                            }
                        }
                    }

                    mainPersList.Add(person);
                }
                loadMPGrid();
            }

            catch (Exception ex) { }
        }

        private void btnRemoveMainPers_Click(object sender, EventArgs e)
        {
            if (dtgridItemFields.SelectedRows.Count > 0)
            {
                mainPersList.Remove((MaintenancePersonnel)dtgridItemFields.SelectedRows[0].DataBoundItem);
                MessageBox.Show("Maintenance personnel removed from the list.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadMPGrid();
            }
        }

        private void mainpersGridFormat(DataGridView dgv)
        {
            dgv.Columns["mobile_no"].HeaderText = "Mobile No.";
            dgv.Columns["landline_no"].HeaderText = "Landline";
            dgv.Columns["email"].HeaderText = "Email";
            dgv.Columns["dept_name"].HeaderText = "Department";
            dgv.Columns["pers_id"].HeaderText = "Requester ID";
            dgv.Columns["middle_name"].Visible = false;
            dgv.Columns["last_name"].Visible = false;
            dgv.Columns["first_name"].HeaderText = "Name";
            dgv.Columns["pers_id"].Visible = false;
            dgv.Columns["main_pers_id"].HeaderText = "Maintenance Personnel ID";
            dgv.Columns["job_title"].HeaderText = "Job Title";
            dgv.Columns["gender"].HeaderText = "Gender";
            dgv.Columns["civil"].HeaderText = "Civil Status";
            dgv.Columns["birth_date"].HeaderText = "Date of Birth";

            var colAge = new DataGridViewTextBoxColumn
            {
                Name = "colAge",
                HeaderText = "Age"
            };
            dgv.Columns.Add(colAge);
        }

        private string mainpersDescribe(DataGridViewRow row)
        {
            if (row == null) return null;

            string selectString = "";
            MaintenancePersonnel pers = (MaintenancePersonnel)pc.LoadPerson(Convert.ToInt32(row.Cells["pers_id"].Value));
            string mobile = pers.Mobile ?? "N/A";
            string email = pers.Email ?? "N/A";
            string landline = pers.Landline ?? "N/A";

            selectString += $"Maintenance Personnel Info: \r\n" +
                            $"ID: {pers.MainPersId} - {pers.FullName}\r\n" +
                            $"Title: {pers.JobTitle}\r\n\r\n" +
                            $"Birthdate: {pers.DateOfBirth} - Age {pers.Age}\r\n" +
                            $"{pers.toGender} - {pers.toCivilStatus}\r\n\r\n" +
                            $"Department: {pers.Department.Name}\r\n\r\n" +
                            $"Mobile No: {mobile}\r\n" +
                            $"E-mail: {email}\r\n" +
                            $"Landline: {landline}\r\n";

            return selectString;
        }

        public void mainpersCellFormat(object sender, DataGridViewCellFormattingEventArgs e, DataGridView grid)
        {
            if (e.RowIndex < 0) return;
            string col = grid.Columns[e.ColumnIndex].Name;

            if (col == "colAge")
            {
                object dob = grid.Rows[e.RowIndex].Cells["birth_date"].Value;
                if (dob != null && dob != DBNull.Value)
                {
                    DateTime birth = Convert.ToDateTime(dob);
                    int age = DateTime.Today.Year - birth.Year;
                    if (birth.Date > DateTime.Today.AddYears(-age)) age--;
                    e.Value = $"{age}";
                    e.FormattingApplied = true;
                }
            }

            else if (col == "first_name" && e.Value != null)
            {
                string text = "";
                text += grid.Rows[e.RowIndex].Cells["first_name"].Value;
                text += " " + grid.Rows[e.RowIndex].Cells["middle_name"].Value;
                text += " " + grid.Rows[e.RowIndex].Cells["last_name"].Value;
                e.Value = text;
                e.FormattingApplied = true;
            }

            else if (col == "gender" && e.Value != null)
            {
                e.Value = e.Value.ToString() switch
                {
                    "M" => e.Value = "Male",
                    "F" => e.Value = "Female",
                    "O" => e.Value = "Other",
                    _ => "Other"
                };
                e.FormattingApplied = true;
            }

            else if (col == "civil" && e.Value != null)
            {
                e.Value = e.Value.ToString() switch
                {
                    "S" => "Single",
                    "M" => "Married",
                    "W" => "Widowed",
                    "D" => "Divorced",
                    "E" => "Separated",
                    _ => "Single"
                };
                e.FormattingApplied = true;
            }
        }

        private void btnRequester_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = pc.GetPersonnel();
                GridPickerPrompt prompt = new GridPickerPrompt(sys, dt);

                prompt.GetCellFormat = requestCellFormat;
                prompt.GetGridFormat = requesterGridFormat;
                prompt.GetDescribe = requesterDescribe;

                DialogResult results = prompt.ShowDialog(this);
                if (results == DialogResult.OK)
                {
                    requester = Convert.ToInt32(prompt.SelectedRow["pers_id"]);
                    Personnel person = pc.LoadPerson(requester);
                    txbxRequester.Texts = person.IDNameDisplay;
                }
            }

            catch (Exception ex) { }
        }

        private void requesterGridFormat(DataGridView dgv)
        {
            dgv.Columns["mobile_no"].HeaderText = "Mobile No.";
            dgv.Columns["landline_no"].HeaderText = "Landline";
            dgv.Columns["email"].HeaderText = "Email";
            dgv.Columns["dept_name"].HeaderText = "Department";
            dgv.Columns["pers_id"].HeaderText = "Requester ID";
            dgv.Columns["middle_name"].Visible = false;
            dgv.Columns["last_name"].Visible = false;
            dgv.Columns["first_name"].HeaderText = "Name";
        }

        private string requesterDescribe(DataGridViewRow row)
        {
            if (row == null) return null;

            string selectString = "";
            Personnel pers = pc.LoadPerson(Convert.ToInt32(row.Cells["pers_id"].Value));
            string mobile = pers.Mobile ?? "N/A";
            string email = pers.Email ?? "N/A";
            string landline = pers.Landline ?? "N/A";

            selectString += $"Requester Info: \r\n" +
                            $"ID: {pers.Id} - {pers.FullName}\r\n" +
                            $"Department: {pers.Department.Name}\r\n\r\n" +
                            $"Mobile No: {mobile}\r\n" +
                            $"E-mail: {email}\r\n" +
                            $"Landline: {landline}\r\n";

            return selectString;
        }

        public void requestCellFormat(object sender, DataGridViewCellFormattingEventArgs e, DataGridView grid)
        {
            if (e.RowIndex < 0) return;
            string col = grid.Columns[e.ColumnIndex].Name;

            if (col == "first_name" && e.Value != null)
            {
                string text = "";
                text += grid.Rows[e.RowIndex].Cells["first_name"].Value;
                text += " " + grid.Rows[e.RowIndex].Cells["middle_name"].Value;
                text += " " + grid.Rows[e.RowIndex].Cells["last_name"].Value;
                e.Value = text;
                e.FormattingApplied = true;
            }
        }

        public void loadMPGrid()
        {
            if (mainPersList == null || mainPersList.Count <= 0) return;
            dtgridItemFields.AutoGenerateColumns = false;
            dtgridItemFields.DataSource = mainPersList;

            foreach(DataGridViewColumn c in dtgridItemFields.Columns)
            {
                if (!c.HeaderText.Equals("MainPersId") || !c.HeaderText.Equals("FullName")) c.Visible = false;
            }

            dtgridItemFields.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MainPersId",
                HeaderText = "Maintenance Personnel ID",
                Name = "colMPID"
            });

            dtgridItemFields.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FullName",
                HeaderText = "Name",
                Name = "colName"
            });

            dtgridItemFields.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "JobTitle",
                HeaderText = "Job Title",
                Name = "colJob"
            });
        }
    }
}
