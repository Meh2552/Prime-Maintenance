using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace PrimeMaintenance
{
    public partial class UserManager : UserControl
    {
        private MainSystem sys;
        private Validator v;
        private UserController uc;
        private UserAuth.User selected;
        private string search;
        private DataTable userTable;

        public UserManager()
        {
            InitializeComponent();
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            this.v = sys.VAL;
            this.uc = sys.UC;
        }

        private void dtgridUserFields_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow row = dtgridUserFields.CurrentRow;
            if (row == null) return;
            selected = uc.GetUser(row.Cells["Username"].Value.ToString(), true);

            string selectString = "";
            Personnel pers = selected.Person;

            selectString += $"{pers.FullName} - ";
            if (pers is MaintenancePersonnel mp && !mp.IsArchived) selectString += $"{mp.JobTitle}\r\n";
            else selectString += $"{pers.Department.Name}\r\n";

            selectString += $"Username: {selected.Username}\r\n" +
                            $"Account Created: {selected.DateCreated}";
            txbxSelectedUser.Text = selectString;
        }

        private void btnArchiveAcc_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("No selected user.");
                return;
            }

            if (selected.UserID.Equals(UserAuth.CurrentUser.UserID))
            {
                MessageBox.Show("You cannot archive current user.");
                return;
            }

            try
            {
                UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
                confirm.Header = "Archive Account";
                confirm.Prompt = $"Are you sure you want to archive the user \"{selected.Username}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    uc.ArchiveUser(selected.UserID);
                    selected = null;
                    reloadUser();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reloadUser()
        {
            reloadGrid();
        }

        private void reloadUser(string query)
        {
            reloadGrid(query);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            search = null;
            txbxSearch.Texts = "";
            reloadUser();
        }

        private void btnAddAcc_Click(object sender, EventArgs e)
        {
            try
            {
                AddUserForm addForm = new AddUserForm(sys);
                DialogResult result = addForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadUser();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (search == null) reloadUser();
            else reloadUser(search);
        }

        private void btnEditAcc_Click(object sender, EventArgs e)
        {
            try
            {
                EditUserForm editForm = new EditUserForm(sys, selected);
                DialogResult result = editForm.ShowDialog(this);
                if (result == DialogResult.OK) reloadUser();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string textbox = txbxSearch.Texts;

            if (textbox == null) return;
            search = textbox;
            reloadUser(v.readString(textbox));
        }

        private void loadDataGrid()
        {
            dtgridUserFields.DataSource = userTable;
            dtgridUserFields.Columns["Pers_ID"].HeaderText = "Name";
            dtgridUserFields.Columns["Date_Created"].HeaderText = "Date Created";
            dtgridUserFields.Columns["User_ID"].HeaderText = "User ID";
        }

        public void reloadGrid()
        {
            userTable = uc.GetAllUsers();
            loadDataGrid();
        }

        private void reloadGrid(string query)
        {
            userTable = uc.SearchUsers(query);
            loadDataGrid();
        }

        public void reset()
        {
            search = null;
            txbxSearch.Texts = "";
        }

        private void dtgridUserFields_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dtgridUserFields.Columns[e.ColumnIndex].Name == "Pers_ID" && e.Value != null)
            {
                Personnel pers = sys.PC.LoadPerson(Convert.ToInt32(e.Value));
                e.Value = pers.FullName;
                e.FormattingApplied = true;
            }
        }

        private void pnHeader_MouseDown(object sender, MouseEventArgs e)
        {

        }
    }
}

