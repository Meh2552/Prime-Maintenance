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
        private UserController uc;

        public frmMaintenance()
        {
            InitializeComponent();
            this.sys = new MainSystem();
            initialize();
            //this.uc = sys.UC; //TODO: remove (for testing)
            //skipLogin(true); 
        }

        private void initialize()
        {
            sys.DASH = mainDash1;
            sys.LOGIN = login1;
            login1.initialize(sys);
            mainDash1.initialize(sys);
        }

        // For Testing TODO: remove
        private void skipLogin(bool admin)
        {
            UserAuth.CurrentUser = uc.GetUser(admin ? "admin1" : "user1");
            sys.DASH.start();
            WindowHandler.switchControl(sys.LOGIN, sys.DASH);
        }
    }

    // Holds all classes used interchangeably by the system.
    public class MainSystem
    {
        public MainSystem()
        {
            this.val = new Validator();
            this.dh = new DataHandler();
            this.dc = new DeptController(this);
            this.pc = new PersonnelController(this);
            this.uc = new UserController(this);
            this.mc = new MaintenanceController(this);
            this.rc = new RequestController(this);
        }

        private Validator val;
        private DataHandler dh;
        private UserController uc;
        private PersonnelController pc;
        private MaintenanceController mc;
        private DeptController dc;
        private RequestController rc;
        private static MainDashboard dash;
        private static Login login;

        public Validator VAL { get { return this.val; } }
        public DataHandler DH { get { return this.dh; } }
        public UserController UC { get { return this.uc; } }
        public PersonnelController PC { get { return this.pc; } }
        public DeptController DC { get { return this.dc; } }
        public MaintenanceController MC { get { return this.mc; } }
        public MainDashboard DASH { get { return dash; } set { dash = value; } }
        public RequestController RC { get { return rc; } set { rc = value; } }
        public Login LOGIN { get { return login; } set { login = value; } }
    }
}
