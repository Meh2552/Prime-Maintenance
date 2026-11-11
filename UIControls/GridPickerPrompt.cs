using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;

namespace PrimeMaintenance
{
    public partial class GridPickerPrompt : Form
    {

        private MainSystem sys;
        private Validator v;
        private string search;
        private DataRow selected;
        private DataTable gridTable;
        private DescribeRow describe;
        private FormatCell format;
        private FormatGrid gridFormat;

        public GridPickerPrompt()
        {
            InitializeComponent();
        }

        public GridPickerPrompt(MainSystem system, DataTable table)
        {
            InitializeComponent();

            this.sys = system;
            this.v = sys.VAL;

            initialize(table);
        }

        private void initialize(DataTable dt)
        {
            gridTable = dt;
            reloadGrid();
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

        public DataRow SelectedRow
        {
            get { return this.selected; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DescribeRow GetDescribe
        {
            get { return this.describe; }
            set { this.describe = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FormatGrid GetGridFormat
        {
            get { return this.gridFormat; }
            set { this.gridFormat = value; loadDataGrid(); }
        }

        public delegate void FormatGrid(DataGridView grid);

        public delegate string DescribeRow(DataGridViewRow row);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FormatCell GetCellFormat
        {
            get { return this.format; }
            set { this.format = value; }
        }

        private void dtgridItemFields_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                DataGridViewRow row = dtgridItemFields.CurrentRow;
                if (row == null || describe == null) return;

                if (dtgridItemFields.CurrentRow != null && dtgridItemFields.CurrentRow.DataBoundItem is DataRowView dataRowView)
                {
                    selected = dataRowView.Row;
                }

                txbxSelected.Text = describe?.Invoke(row);
            }

            catch (Exception ex) { }
        }

        private void confirmation()
        {
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            confirm.Header = "Confirm Selection";
            confirm.Prompt = $"Confirm selected item?";

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                this.DialogResult = results;
                this.Close();
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            confirmation();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (search == null) reloadGrid();
            else reloadGrid(search);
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
            dtgridItemFields.DataSource = gridTable;
            gridFormat?.Invoke(dtgridItemFields);
        }

        public void reloadGrid()
        {
            loadDataGrid();
        }

        private void reloadGrid(string query)
        {
            gridTable = searchTable(query);
            loadDataGrid();
        }

        public void reset()
        {
            search = null;
            txbxSearch.Texts = "";
        }

        private DataTable searchTable(string query)
        {
            DataTable dt = gridTable.Copy();

            foreach (DataRow r in dt.Rows)
            {
                bool found = false;

                foreach (var item in r.ItemArray)
                {
                    if (item != null && item.ToString().Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found) r.Delete();
            }

            return dt;
        }

        public delegate void FormatCell(object sender, DataGridViewCellFormattingEventArgs e, DataGridView grid);

        private void dtgridItemFields_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            format?.Invoke(sender, e, dtgridItemFields);
        }
    }
}
