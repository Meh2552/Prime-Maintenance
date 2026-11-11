using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PrimeMaintenance
{
    public class DeptController
    {
        private readonly DataHandler dh;

        public DeptController(MainSystem sys)
        {
            this.dh = sys.DH;
        }

        public Department toDepartment(DataRow r)
        {
            return new Department
            (
                Convert.ToInt32(r["dept_id"]),
                r["name"].ToString(),
                r["description"] as string,
                r["location"] as string
            );
        }

        public Department LoadDepartment(int deptId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT dept_id, Name, Description, Location
                FROM [Department]
                WHERE dept_id = @deptId",
                DataHandler.P("@deptId", deptId));

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return toDepartment(row);
        }

        public DataTable GetDepartments()
        {
            return dh.GetTable(
                @"SELECT dept_id, Name, Description, Location
                FROM [Department]
                WHERE Archived = 0");
        }

        public List<Department> GetDepartmentList()
        {
            DataTable dt = GetDepartments();
            List<Department> departments = new List<Department>();
            foreach (DataRow row in dt.Rows)
            {
                Department dept = toDepartment(row);
                departments.Add(dept);
            }
            return departments;
        }

        public DataTable SearchDepartments(string search)
        {
            search = (search ?? "").Trim();

            string escaped = search.Replace("\\", "\\\\")
                                   .Replace("%", "\\%")
                                   .Replace("_", "\\_")
                                   .Replace("[", "\\[");

            return dh.GetTable(
                @"SELECT dept_id, Name, Description, Location
                FROM [Department]
                WHERE Archived = 0
                AND (   @s = ''
                OR dept_id                            LIKE @like ESCAPE '\' 
                OR name                              LIKE @like ESCAPE '\'
                OR description                           LIKE @like ESCAPE '\'
                OR location                             LIKE @like ESCAPE '\'
                )",
                DataHandler.P("@s", search),
                DataHandler.P("@like", "%" + escaped + "%"));
        }

        public bool isDuplicate(string name)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [Department]
                WHERE Archived = 0
                AND name = @name",
                DataHandler.P("@name", name));
            return dt.Rows.Count > 0;
        }

        public bool isDuplicate(string name, int deptId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [Department]
                WHERE Archived = 0
                AND name = @name
                AND dept_id != @deptId",
                DataHandler.P("@name", name),
                DataHandler.P("@deptId", deptId));
            return dt.Rows.Count > 0;
        }

        public void AddDepartment(string name, string location, string description)
        {
            dh.Execute(
                @"INSERT INTO [Department] (name, location, description)
                VALUES (@name, @location, @description)",
                DataHandler.P("@name", name),
                DataHandler.P("@location", location),
                DataHandler.P("@description", description));
        }

        public void UpdateDepartment(int deptId, string name, string location, string description)
        {
            dh.Execute(
                @"UPDATE [Department]
                SET name = @name,
                    location = @location,
                    description = @description
                WHERE dept_id = @deptId",
                DataHandler.P("@deptId", deptId),
                DataHandler.P("@name", name),
                DataHandler.P("@location", location),
                DataHandler.P("@description", description));
        }

        public void ArchiveDepartment(int deptId)
        {
            dh.Execute(
                @"UPDATE [Department]
                SET Archived = 1
                WHERE dept_id = @deptId",
                DataHandler.P("@deptId", deptId));
        }
    }


    public class Department
    {
        private int deptId;
        private string name;
        private string description;
        private string location;

        public Department(int deptId, string deptName, string description, string location)
        {
            this.deptId = deptId;
            this.name = deptName;
            this.description = description;
            this.location = location;
        }

        public int DeptID { get { return this.deptId; } }
        public string Name { get { return this.name; } }
        public string Description { get { return this.description; } }
        public string Location { get { return this.location; } }
        public string IDNameDisplay { get { return $"Department ID: {this.deptId} - {this.name}"; } }
    }
}
