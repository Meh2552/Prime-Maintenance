using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PrimeMaintenance
{
    public partial class frmMaintenance : Form
    {
        private MainSystem sys;

        public frmMaintenance()
        {
            InitializeComponent();
            MainSystem sys = new MainSystem();
            initialize();
        }

        private void initialize()
        {
            
        }
    }

    // Holds all classes used interchangeably by the system.
    public class MainSystem
    {
        public MainSystem()
        {
            this.val = new Validator(this);
            this.dh = new DataHandler();
            this.ua = new UserAuth();
            this.uc = new UserController(this.dh, this.ua);

            dh.initialize();
        }

        private Validator val;
        private DataHandler dh;
        private UserAuth ua;
        private UserController uc;

        public Validator VAL { get { return this.val; } }
        public DataHandler DH { get { return this.dh; } }
        public UserController UC { get { return this.uc; } }
    }
}
