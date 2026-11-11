using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;

namespace PrimeMaintenance
{
    public partial class DeptManager : UserControl
    {
        private MainSystem sys;
        private Validator v;
        private DeptController dc;
        private Department selected;
        private string search;
        private DataTable gridTable;

        public DeptManager()
        {
            InitializeComponent();
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            this.v = sys.VAL;
            this.dc = sys.DC;
        }

        private void dtgridDeptFields_SelectionChanged(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 292;

            DataGridViewRow row = dtgridDeptFields.CurrentRow;
            if (row == null) return;
            selected = dc.toDepartment(((DataRowView)row.DataBoundItem).Row);

            txbxSelectedInfoSI.Text = $"{selected.DeptID} - {selected.Name}\r\n\r\n" +
                                      $"Location: \r\n{selected.Location}\r\n\r\n" +
                                      $"{selected.Description}\r\n";
        }

        private void btnCloseSideInfo_Click(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                AddDepartmentForm addForm = new AddDepartmentForm(sys);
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
                EditDepartmentForm editForm = new EditDepartmentForm(sys, selected);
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
                MessageBox.Show("No selected department.");
                return;
            }

            try
            {
                UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
                confirm.Header = "Archive Department";
                confirm.Prompt = $"Are you sure you want to archive the department \"{selected.Name}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    dc.ArchiveDepartment(selected.DeptID);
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
            sys.DASH.btnPersSB_Click(null, null);
            PersManager p = sys.DASH.PMAN;
            p.setSearch(selected.Name);
            p.btnSearch_Click(null, null);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (search == null) reloadGrid();
            else reloadGrid(search);
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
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
            dtgridDeptFields.DataSource = gridTable;
            dtgridDeptFields.Columns["dept_id"].HeaderText = "Department ID";
            btnCloseSideInfo_Click(null, null);
        }

        public void reloadGrid()
        {
            gridTable = dc.GetDepartments();
            loadDataGrid();
        }

        private void reloadGrid(string query)
        {
            gridTable = dc.SearchDepartments(query);
            loadDataGrid();
        }

        public void reset()
        {
            search = null;
            txbxSearch.Texts = "";
        }
    }
}

