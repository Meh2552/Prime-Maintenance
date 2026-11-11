using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrimeMaintenance
{
    public class WindowHandler
    {
        public static void switchControl(Control from, Control to)
        {
            if (from == null || from == to)
            {
                to.Visible = true;
                to.BringToFront();
            }

            else
            {
                to.SendToBack();
                to.Visible = true;
                from.Visible = false;
                to.BringToFront();
            }
        }

        public static void changeLbTxt(Label label, string txt)
        {
            label.Visible = true;
            label.Text = txt;
        }


        /* 
         *    Removes the rows of a TableLayoutPanel after the specified index number in afterRow
         */

        public static void clearRows(TableLayoutPanel tablePanel, int clearFromRow)
        {
            tablePanel.SuspendLayout();

            for (int i = tablePanel.Controls.Count - 1; i >= 0; i--)
            {
                Control control = tablePanel.Controls[i];
                if (tablePanel.GetRow(control) >= clearFromRow)
                {
                    tablePanel.Controls.Remove(control);
                    control.Dispose();
                }
            }

            for (int i = tablePanel.RowCount - 1; i >= clearFromRow; i--)
            {
                if (i >= clearFromRow) tablePanel.RowStyles.RemoveAt(i);
            }

            tablePanel.ResumeLayout(true);
        }
    }
}
