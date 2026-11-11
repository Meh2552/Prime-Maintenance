using System;
using System.Windows.Forms;
using System.Data;
using System.Diagnostics;
using PrimeMaintenance.UIControls;

namespace PrimeMaintenance
{
    public partial class RequestManager : UserControl
    {
        private MainSystem sys;
        private Validator v;
        private RequestController rc;
        private Request selected;
        private string search;
        private DataTable gridTable;
        private DTRangePrompt DTFilter;

        public RequestManager()
        {
            InitializeComponent();
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            this.v = sys.VAL;
            this.rc = sys.RC;
        }

        private void dtgridPersFields_SelectionChanged(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 292;

            DataGridViewRow row = dtgridRequestFields.CurrentRow;
            if (row == null) return;
            selected = rc.LoadRequest(Convert.ToInt32(row.Cells["request_id"].Value));

            string selectString = "";
            Request req = selected;

            selectString += $"Request Info: \r\n" +
                            $"ID: {req.Id} - {req.Name}\r\n" +
                            $"Status: {req.ToStatusDisplay}\r\n" +
                            $"Location: {req.Location}\r\n\r\n" +
                            $"Maintenance Personnel Assigned: \r\n";

            if (req.MainPers == null || req.MainPers.Count == 0) selectString += "No maintenance personnel assigned.\r\n";
            else
            {
                foreach (MaintenancePersonnel mp in req.MainPers)
                {
                    selectString += $"ID: {mp.Id} - {mp.FullName}\r\n";
                }
            }

            selectString += $"\r\nCreated By: \r\n" +
                            $"Requester ID: {req.Requester.Id} - {req.Requester.FullName}\r\n" +
                            $"Created On: {req.DateCreated}\r\n\r\n" +
                            $"Maintenance Type:\r\n" +
                            $"ID: {req.MainType.TypeId} - {req.MainType.Name}\r\n" +
                            $"{req.MainType.Description}\r\n\r\n" +
                            $"Department: \r\n" +
                            $"ID: {req.Dept.DeptID} - {req.Dept.Name}\r\n";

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
                AddRequestForm addForm = new AddRequestForm(sys, UserAuth.CurrentUser);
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
                AddRequestForm addForm = new AddRequestForm(sys, UserAuth.CurrentUser, selected);
                DialogResult result = addForm.ShowDialog(this);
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
                MessageBox.Show("No selected request.");
                return;
            }

            try
            {
                UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
                confirm.Header = "Archive Request";
                confirm.Prompt = $"Are you sure you want to archive the request \n\"{selected.Id} - {selected.Name}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    rc.ArchiveRequest(selected.Id);
                    reloadGrid();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error occurred.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void setSearch(string query) { txbxSearch.Texts = query; }
        private void btnReload_Click(object sender, EventArgs e)
        {
            if (search == null) reloadGrid();
            else reloadGrid(search);
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void btnSearch_Click(object sender, EventArgs e)
        {
            string textbox = txbxSearch.Texts;

            Debug.WriteLine($"Search: {textbox}");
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
            dtgridRequestFields.DataSource = gridTable;

            dtgridRequestFields.Columns["requester_name"].HeaderText = "Requester";
            dtgridRequestFields.Columns["pers_id"].Visible = false;
            dtgridRequestFields.Columns["dept_name"].HeaderText = "Department";
            dtgridRequestFields.Columns["dept_id"].Visible = false;
            dtgridRequestFields.Columns["main_type_name"].HeaderText = "Maintenance Type";
            dtgridRequestFields.Columns["main_type_id"].Visible = false;
            dtgridRequestFields.Columns["date_created"].HeaderText = "Date Created";
            dtgridRequestFields.Columns["Name"].HeaderText = "Request Title";
            dtgridRequestFields.Columns["request_id"].HeaderText = "Request ID";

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
            DataTable dt;

            if (rbtnAll.Checked && query == null) dt = rc.GetRequests();
            else if (rbtnAll.Checked && query != null) dt = rc.SearchRequests(query);

            else if (rbtnPending.Checked && query == null) dt = rc.GetRequests("P");
            else if (rbtnPending.Checked && query != null) dt = rc.SearchRequests(query, "P");

            else if (rbtnOngoing.Checked && query == null) dt = rc.GetRequests("O");
            else if (rbtnOngoing.Checked && query != null) dt = rc.SearchRequests(query, "O");

            else if (rbtnCompleted.Checked && query == null) dt = rc.GetRequests("C");
            else dt = rc.SearchRequests(query, "C");

            if (DTFilter != null && (DTFilter.IsFromChecked || DTFilter.IsToChecked))
            {
                foreach (DataRow row in dt.Rows)
                {
                    DateTime dateCreated = Convert.ToDateTime(row["date_created"]);
                    if (DTFilter.IsFromChecked && dateCreated < Convert.ToDateTime(DTFilter.FromDateTime))
                    {
                        row.Delete();
                        continue;
                    }

                    if (DTFilter.IsToChecked && dateCreated > Convert.ToDateTime(DTFilter.ToDateTime))
                    {
                        row.Delete();
                        continue;
                    }
                }
            }

            return dt;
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

        private void dtgridPersFields_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string col = dtgridRequestFields.Columns[e.ColumnIndex].Name;

            if (col == "Status" && e.Value != null)
            {
                e.Value = e.Value.ToString() switch
                {
                    "C" => "Completed",
                    "P" => "Pending",
                    "O" => "Ongoing",
                    _ => "Pending"
                };
                e.FormattingApplied = true;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            UIControls.DTRangePrompt prompt = new UIControls.DTRangePrompt();
            DialogResult results = prompt.ShowDialog();

            if (results == DialogResult.OK)
            {
                DTFilter = prompt;
                if (search == null) reloadGrid();
                else reloadGrid(search);
            }
        }
    }
}
