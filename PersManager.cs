using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;
using System.Configuration;
using System.Diagnostics;

namespace PrimeMaintenance
{
    public partial class PersManager : UserControl
    {
        private MainSystem sys;
        private Validator v;
        private PersonnelController pc;
        private Personnel selected;
        private string search;
        private DataTable gridTable;

        public PersManager()
        {
            InitializeComponent();
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            this.v = sys.VAL;
            this.pc = sys.PC;
        }

        private void dtgridPersFields_SelectionChanged(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 292;
            btnDeleteMainPers.Visible = false;
            btnEditMainPers.Visible = false;
            btnMainPers.Visible = false;

            DataGridViewRow row = dtgridPersFields.CurrentRow;
            if (row == null) return;
            selected = pc.LoadPerson(Convert.ToInt32(row.Cells["pers_id"].Value));

            string selectString = "";
            Personnel pers = selected;
            string mobile = pers.Mobile ?? "N/A";
            string email = pers.Email ?? "N/A";
            string landline = pers.Landline ?? "N/A";

            selectString += $"Requester ID: {pers.Id}\r\n" +
                            $"First Name: {pers.FirstName}\r\n" +
                            $"Middle Name: {pers.MiddleName}\r\n" +
                            $"Last Name: {pers.LastName}\r\n" +
                            $"{pers.Department.Name}\r\n\r\n" +
                            $"Mobile No: {mobile}\r\n" +
                            $"E-mail: {email}\r\n" +
                            $"Landline: {landline}\r\n";


            if (pers is MaintenancePersonnel mp && mp.IsArchived == false)
            {
                selectString += $"\r\nMaintenance Personnel ID: {mp.MainPersId}\r\n" +
                                $"{mp.JobTitle}\r\n\r\n" +
                                $"Birthdate: {mp.DateOfBirth} - Age {mp.Age}\r\n" +
                                $"{mp.toGender} - {mp.toCivilStatus}\r\n";

                btnDeleteMainPers.Visible = true;
                btnEditMainPers.Visible = true;
            }

            else btnMainPers.Visible = true;

            txbxProductInfoSI.Text = selectString;

        }

        private void btnCloseSideInfo_Click(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                AddRequesterForm addForm = new AddRequesterForm(sys);
                DialogResult result = addForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadGrid();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditSelected_Click(object sender, EventArgs e)
        {
            try
            {
                EditRequesterForm editForm = new EditRequesterForm(sys, (selected is Requester) ? (Requester)selected : 
                                                                         pc.MainPersToRequester((MaintenancePersonnel)selected));
                DialogResult result = editForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadGrid();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("No selected requester.");
                return;
            }

            try
            {
                UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
                confirm.Header = "Archive Requester";
                confirm.Prompt = $"Are you sure you want to archive the requester \"{selected.FirstName} {selected.LastName}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    pc.ArchiveRequester(selected.Id);
                    reloadGrid();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoTo_Click(object sender, EventArgs e)
        {
            try
            {
                AddMainPersForm editForm;
                if (selected is MaintenancePersonnel mp)
                {
                    editForm = new AddMainPersForm(sys, mp);
                    MessageBox.Show($"Preexisting maintenance personnel data found.\n\n" +
                                    $"Maintenance Personnel ID: {mp.Id}\n" +
                                    $"Job Title: {mp.JobTitle}\n\n" +
                                    $"You can edit the maintenance personnel's information in the next window.",
                                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else editForm = new AddMainPersForm(sys, selected.Id);

                DialogResult result = editForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadGrid();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditMainPers_Click(object sender, EventArgs e)
        {
            try
            {
                AddMainPersForm editForm = new AddMainPersForm(sys, (MaintenancePersonnel)selected);
                DialogResult result = editForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadGrid();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteMainPers_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("No selected maintenance personnel.");
                return;
            }

            try
            {
                UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
                confirm.Header = "Archive Maintenance Personnel";
                confirm.Prompt = $"Are you sure you want to archive the maintenance personnel \"{selected.FirstName} {selected.LastName}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    MaintenancePersonnel mp = (MaintenancePersonnel)selected;
                    pc.ArchiveMaintenancePersonnel(mp.MainPersId);
                    reloadGrid();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (search == null) reloadGrid();
            else reloadGrid(search);
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void setSearch(string query) { txbxSearch.Texts = query; }
        public void btnSearch_Click(object sender, EventArgs e)
        {
            string textbox = txbxSearch.Texts;

            if (textbox == null) return;
            search = textbox;
            reloadGrid(v.readString(textbox));
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            search = null;
            txbxSearch.Texts = "";
            reloadGrid();
        }

        private void loadDataGrid()
        {
            dtgridPersFields.DataSource = gridTable;
            bool willRemove = false;

            dtgridPersFields.Columns["mobile_no"].HeaderText = "Mobile No.";
            dtgridPersFields.Columns["landline_no"].HeaderText = "Landline";
            dtgridPersFields.Columns["email"].HeaderText = "Email";
            dtgridPersFields.Columns["dept_name"].HeaderText = "Department";
            dtgridPersFields.Columns["pers_id"].HeaderText = "Requester ID";

            foreach (DataGridViewColumn dc in dtgridPersFields.Columns)
            {
                if (dc.Name == "first_name")
                {
                    dtgridPersFields.Columns["middle_name"].Visible = false;
                    dtgridPersFields.Columns["last_name"].Visible = false;
                    dtgridPersFields.Columns["first_name"].HeaderText = "Name";
                }

                if (dc.Name == "full_name")
                {
                    dtgridPersFields.Columns["full_name"].HeaderText = "Name";
                }

                if (dc.Name == "main_pers_id")
                {
                    dtgridPersFields.Columns["pers_id"].Visible = false;
                    dtgridPersFields.Columns["main_pers_id"].HeaderText = "Maintenance Personnel ID";
                    dtgridPersFields.Columns["job_title"].HeaderText = "Job Title";
                    dtgridPersFields.Columns["gender"].HeaderText = "Gender";
                    dtgridPersFields.Columns["civil"].HeaderText = "Civil Status";
                    dtgridPersFields.Columns["birth_date"].HeaderText = "Date of Birth";
                }

                if (dc.Name == "colAge")
                {
                    willRemove = true;
                }
            }
            if (willRemove) dtgridPersFields.Columns.Remove("colAge");

            if (rbtnMainPers.Checked && search == null)
            {
                var colAge = new DataGridViewTextBoxColumn
                {
                    Name = "colAge",
                    HeaderText = "Age"
                };
                dtgridPersFields.Columns.Add(colAge);
            }


            btnCloseSideInfo_Click(null, null);
        }

        public void reloadGrid()
        {
            gridTable = radioGrid();
            loadDataGrid();
        }

        private void reloadGrid(string query)
        {
            gridTable = radioGrid(query);
            loadDataGrid();
        }

        private DataTable radioGrid(string query = null)
        {
            if (rbtnMainPers.Checked && query == null) return pc.GetMainPers();
            else if (rbtnMainPers.Checked && query != null) return pc.SearchMainPers(query);
            else if (rbtnAll.Checked && query != null) return pc.SearchPersonnel(query);
            else return pc.GetPersonnel();
        }

        public void reset()
        {
            rbtnAll.Checked = true;
            search = null;
            txbxSearch.Texts = "";
        }

        private void rbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (search == null) reloadGrid();
            else reloadGrid(search);
        }

        public void dtgridPersFields_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string col = dtgridPersFields.Columns[e.ColumnIndex].Name;

            if (col == "colAge")
            {
                object dob = dtgridPersFields.Rows[e.RowIndex].Cells["birth_date"].Value;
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
                text += dtgridPersFields.Rows[e.RowIndex].Cells["first_name"].Value;
                text += " " + dtgridPersFields.Rows[e.RowIndex].Cells["middle_name"].Value;
                text += " " + dtgridPersFields.Rows[e.RowIndex].Cells["last_name"].Value;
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
    }
}
