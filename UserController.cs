using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace PrimeMaintenance
{
    public class UserController
    {
        private readonly DataHandler dh;
        private readonly PersonnelController pc;

        public UserController(MainSystem sys)
        {
            this.dh = sys.DH;
            this.pc = sys.PC;
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            UserAuth.User account = GetUser(username);
            if (!checkUserAuth(username, password) || account == null)
                return false;

            UserAuth.CurrentUser = account;
            return true;
        }

        public UserAuth.User GetUser(string username, bool checkArchived = false)
        {
            DataTable dt = dh.GetTable(
                $@"SELECT User_ID, Username, Admin, Date_Created,
                Pers_ID 
                FROM [User]
                WHERE Username = @u {(!checkArchived ? "AND Archived = 0" : "")}",
                DataHandler.P("@u", username));

            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];

            // Fill the shared Personnel fields, then pick the derived type (see step 3)
            Personnel person = pc.LoadPerson(Convert.ToInt32(r["Pers_ID"]));

            return new UserAuth.User(
                r["Username"].ToString(),
                person,
                Convert.ToDateTime(r["Date_Created"]).ToString("yyyy-MM-dd"),
                r["User_ID"].ToString(),
                Convert.ToBoolean(r["Admin"]));
        }

        public DataTable GetAllUsers()
        {
            return dh.GetTable(
                @"SELECT User_ID, Username, Admin, Date_Created,
                Pers_ID 
                FROM [User]
                WHERE Archived = 0");
        }

        public DataTable SearchUsers(string search)
        {
            search = (search ?? "").Trim();

            string escaped = search.Replace("\\", "\\\\")
                                   .Replace("%", "\\%")
                                   .Replace("_", "\\_")
                                   .Replace("[", "\\[");

            return dh.GetTable(
                @"SELECT u.user_id, u.username, u.admin, u.date_created,
                p.pers_id,
                CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS full_name
                FROM [User] u
                JOIN Personnel p ON p.pers_id = u.pers_id
                WHERE u.archived = 0
                AND (   @s = ''
                OR u.username                              LIKE @like ESCAPE '\'
                OR CAST(u.user_id AS NVARCHAR(20))         LIKE @like ESCAPE '\'
                OR CONVERT(NVARCHAR(10), u.date_created, 23) LIKE @like ESCAPE '\'
                OR p.first_name                            LIKE @like ESCAPE '\'
                OR p.middle_name                           LIKE @like ESCAPE '\'
                OR p.last_name                             LIKE @like ESCAPE '\'
                OR CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) LIKE @like ESCAPE '\'
                OR CONCAT_WS(' ', p.first_name, p.last_name)                LIKE @like ESCAPE '\'
                )
                ORDER BY u.username",
                DataHandler.P("@s", search),
                DataHandler.P("@like", "%" + escaped + "%"));
        }

        public List<Personnel> GetUnassigned()
        {
            DataTable dt = dh.GetTable(
                @"SELECT p.pers_id, p.first_name, p.middle_name, p.last_name
                FROM Personnel p
                LEFT JOIN [User] u ON u.pers_id = p.pers_id AND u.archived = 0
                WHERE u.pers_id IS NULL AND p.archived = 0");
            List<Personnel> unassigned = new List<Personnel>();
            foreach (DataRow r in dt.Rows)
            {
                unassigned.Add(pc.LoadPerson(Convert.ToInt32(r["pers_id"])));
            }
            return unassigned;
        }

        private bool checkUserAuth(string username, string password)
        {
            DataTable dt = dh.GetTable(
                @"SELECT u.Username, u.Password
                FROM [User] u
                WHERE u.Username = @u AND Archived = 0",
                DataHandler.P("@u", username));

            if (dt.Rows.Count == 0) return false;
            DataRow r = dt.Rows[0];
            if (!r["Username"].ToString().Equals(username)) return false;
            if (r["Password"].ToString().Equals(password)) return true;
            else return false;
        }

        public bool isDuplicate(string username)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [User]
                WHERE Archived = 0
                AND username = @username",
                DataHandler.P("@username", username));
            return dt.Rows.Count > 0;
        }

        public bool isDuplicate(string username, string userId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [User]
                WHERE Archived = 0
                AND username = @username
                AND user_id != @userId",
                DataHandler.P("@username", username),
                DataHandler.P("@userId", userId));
            return dt.Rows.Count > 0;
        }

        public void AddUser(string username, string password, int pers_id, bool isAdmin)
        {
            dh.Execute(
                @"INSERT INTO [User] (Username, Password, Admin, Pers_ID)
                VALUES (@username, @password, @admin, @pers_id)",
                DataHandler.P("@username", username),
                DataHandler.P("@password", password),
                DataHandler.P("@admin", isAdmin ? 1 : 0),
                DataHandler.P("@pers_id", pers_id));
        }

        public void UpdateUser(string userId, string username, string password, bool isAdmin)
        {
            dh.Execute(
                @"UPDATE [User]
                SET Username = @username,
                    Password = @password,
                    Admin = @admin
                WHERE User_ID = @userId",
                DataHandler.P("@userId", userId),
                DataHandler.P("@username", username),
                DataHandler.P("@password", password),
                DataHandler.P("@admin", isAdmin ? 1 : 0));
        }

        public void ArchiveUser(string userId)
        {
            dh.Execute(
                @"UPDATE [User]
                SET Archived = 1
                WHERE User_ID = @userId",
                DataHandler.P("@userId", userId));
        }
    }
}
