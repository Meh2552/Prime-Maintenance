using System;
using System.Collections.Generic;
using System.Text;

namespace PrimeMaintenance
{
    public class UserAuth
    {
        public static User CurrentUser { get; set; }

        public class User
        {
            public string UserID { get; }
            public string Username { get; }
            public Personnel Person { get; }
            public string DateCreated { get; }
            public bool IsAdmin { get; }

            public User(string username, Personnel person, string dateCreated, 
                        string userid, bool isAdmin = false)
            {
                Username = username;
                Person = person;
                DateCreated = dateCreated;
                UserID = userid;
                IsAdmin = isAdmin;
            }
        }
    }
}
