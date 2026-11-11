namespace PrimeMaintenance
{
    public partial class MainDashboard : UserControl
    {
        private MainSystem sys;

        public MainDashboard()
        {
            InitializeComponent();
        }

        public void initialize(MainSystem system)
        {
            this.sys = system;

            persManager1.initialize(sys);
            userManager1.initialize(sys);
            deptManager1.initialize(sys);
            mainTypeManager1.initialize(sys);
            requestManager1.initialize(sys);
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {

        }

        public void start()
        {
            checkRole();
        }

        // Checks the role of the user and enables/disables buttons accordingly
        private void checkRole()
        {
            Personnel pers = UserAuth.CurrentUser.Person;
            lbUsersName.Text = pers.FullName;

            if (pers is MaintenancePersonnel mp) lbUserRole.Text = mp.JobTitle;
            else lbUserRole.Text = pers.Department.Name;

            if (UserAuth.CurrentUser.IsAdmin)
            {
                btnUsersSB.Visible = true;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UIControls.ConfirmationPrompt confirm = new UIControls.ConfirmationPrompt();
            confirm.Header = "Logout";
            confirm.Prompt = $"Are you sure you want to logout?";

            DialogResult results = confirm.ShowDialog();

            if (results == DialogResult.OK)
            {
                UserAuth.CurrentUser = null;
                sys.LOGIN.Logout(this);
            }
        }

        UserControl active;
        Color darken = Color.FromArgb(35, 76, 106);
        Color sbColor = Color.FromArgb(69, 104, 130);

        public void btnPersSB_Click(object sender, EventArgs e)
        {
            selectedColorBtn(btnPersSB);
            WindowHandler.switchControl(active, persManager1);
            active = persManager1;
            persManager1.reset();
            persManager1.reloadGrid();
        }

        private void btnMainSB_Click(object sender, EventArgs e)
        {
            selectedColorBtn(btnMainSB);
            WindowHandler.switchControl(active, mainTypeManager1);
            active = mainTypeManager1;
            mainTypeManager1.reset();
            mainTypeManager1.reloadGrid();
        }

        public void btnRequestsSB_Click(object sender, EventArgs e)
        {
            selectedColorBtn(btnRequestsSB);
            WindowHandler.switchControl(active, requestManager1);
            active = requestManager1;
            requestManager1.reset();
            requestManager1.reloadGrid();
        }

        private void btnUsersSB_Click(object sender, EventArgs e)
        {
            selectedColorBtn(btnUsersSB);
            WindowHandler.switchControl(active, userManager1);
            active = userManager1;
            userManager1.reset();
            userManager1.reloadGrid();
        }

        private void btnDeptSB_Click(object sender, EventArgs e)
        {
            selectedColorBtn(btnDeptSB);
            WindowHandler.switchControl(active, deptManager1);
            active = deptManager1;
            deptManager1.reset();
            deptManager1.reloadGrid();
        }

        private void selectedColorBtn(Button selectedBtn)
        {
            btnPersSB.BackColor = sbColor;
            btnMainSB.BackColor = sbColor;
            btnRequestsSB.BackColor = sbColor;
            btnUsersSB.BackColor = sbColor;
            btnDeptSB.BackColor = sbColor;
            selectedBtn.BackColor = darken;
        }

        private bool expandSB = true;
        private void btnBurgerBarSB_Click(object sender, EventArgs e)
        {
            expandSB = !expandSB;
            tblpnSTMenu.ColumnStyles[0].Width = expandSB ? 327 : 65;
            if (expandSB) btnTitleSB.Text = "Prime Co. Maintenance";
            else btnTitleSB.Text = "";
        }

        public RequestManager RMAN { get { return this.requestManager1; } }
        public PersManager PMAN { get { return this.persManager1; } }
    }
}
