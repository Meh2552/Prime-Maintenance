using System;
using System.Collections.Generic;
using System.Text;

namespace PrimeMaintenance
{
    public class UserController
    {
        private readonly DataHandler dh;
        private readonly UserAuth auth;

        public UserController(DataHandler dh, UserAuth auth)
        {
            this.dh = dh;
            this.auth = auth;
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            UserAuth.User account = dh.CheckUserAuth(username.Trim());

            if (account == null || !BCrypt.Net.BCrypt.Verify(password, account.Password))
                return false;

            auth.CurrentUser = account;
            return true;
        }

        public void Logout()
        {
            auth.CurrentUser = null;
        }

        public UserAuth.User GetCurrentUser()
        {
            return auth.CurrentUser;
        }
    }
}
