using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;

namespace PrimeMaintenance
{
    public partial class MainTypeManager : UserControl
    {
        private MainSystem sys;
        private Validator v;
        private MaintenanceController mc;
        private MaintenanceType selected;
        private string search;
        private DataTable gridTable;

        public MainTypeManager()
        {
            InitializeComponent();
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;
            this.v = sys.VAL;
            this.mc = sys.MC;
        }

        private void dtgridMainTypeFields_SelectionChanged(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 292;

            DataGridViewRow row = dtgridMainTypeFields.CurrentRow;
            if (row == null) return;
            selected = mc.toMaintenanceType(((DataRowView)row.DataBoundItem).Row);

            txbxSelectedInfoSI.Text = $"{selected.TypeId} - {selected.Name}\r\n\r\n" +
                                      $"{selected.Description}";
        }

        private void btnCloseSideInfo_Click(object sender, EventArgs e)
        {
            tblpnSideInfo.ColumnStyles[1].Width = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                AddMainTypeForm addForm = new AddMainTypeForm(sys);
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
                AddMainTypeForm editForm = new AddMainTypeForm(sys, selected);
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
                confirm.Header = "Archive Maintenance Type";
                confirm.Prompt = $"Are you sure you want to archive the maintenance type \"{selected.Name}\"?";

                DialogResult results = confirm.ShowDialog();

                if (results == DialogResult.OK)
                {
                    mc.ArchiveMaintenanceType(selected.TypeId);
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
            sys.DASH.btnRequestsSB_Click(null, null);
            RequestManager r = sys.DASH.RMAN;
            r.setSearch(selected.Name);
            r.btnSearch_Click(null, null);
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
            dtgridMainTypeFields.DataSource = gridTable;
            dtgridMainTypeFields.Columns["main_type_id"].HeaderText = "Maintenance Type ID";
            btnCloseSideInfo_Click(null, null);
        }

        public void reloadGrid()
        {
            gridTable = mc.GetMaintenanceTypes();
            loadDataGrid();
        }

        private void reloadGrid(string query)
        {
            gridTable = mc.SearchMaintenanceTypes(query);
            loadDataGrid();
        }

        public void reset()
        {
            search = null;
            txbxSearch.Texts = "";
        }
    }
}

