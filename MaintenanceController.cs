using System;
using System.Data;

namespace PrimeMaintenance
{
    public class MaintenanceController
    {
        private readonly DataHandler dh;

        public MaintenanceController(MainSystem sys)
        {
            this.dh = sys.DH;
        }

        public MaintenanceType toMaintenanceType(DataRow r)
        {
            return new MaintenanceType
            {
                TypeId = Convert.ToInt32(r["main_type_Id"]),
                Name = r["name"].ToString(),
                Description = r["description"] as string,
            };
        }

        public MaintenanceType LoadMainType(int mainTypeId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT main_type_Id, Name, Description
                FROM [Main_Type]
                WHERE main_type_Id = @mainTypeId",
                DataHandler.P("@mainTypeId", mainTypeId));

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return toMaintenanceType(row);
        }

        public DataTable GetMaintenanceTypes()
        {
            return dh.GetTable(
                @"SELECT main_type_Id, Name, Description
                FROM [Main_Type]
                WHERE Archived = 0");
        }

        public List<MaintenanceType> GetMaintenanceTypeList()
        {
            DataTable dt = GetMaintenanceTypes();
            List<MaintenanceType> maintenanceTypes = new List<MaintenanceType>();
            foreach (DataRow row in dt.Rows)
            {
                MaintenanceType mt = toMaintenanceType(row);
                maintenanceTypes.Add(mt);
            }
            return maintenanceTypes;
        }

        public DataTable SearchMaintenanceTypes(string search)
        {
            search = (search ?? "").Trim();

            string escaped = search.Replace("\\", "\\\\")
                                   .Replace("%", "\\%")
                                   .Replace("_", "\\_")
                                   .Replace("[", "\\[");

            return dh.GetTable(
                @"SELECT main_type_Id, Name, Description
                FROM [Main_Type]
                WHERE Archived = 0
                AND (   @s = ''
                OR main_type_Id                            LIKE @like ESCAPE '\' 
                OR name                              LIKE @like ESCAPE '\'
                OR description                           LIKE @like ESCAPE '\'
                )",
                DataHandler.P("@s", search),
                DataHandler.P("@like", "%" + escaped + "%"));
        }

        public bool isDuplicate(string name)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [Main_Type]
                WHERE Archived = 0
                AND name = @name",
                DataHandler.P("@name", name));
            return dt.Rows.Count > 0;
        }

        public bool isDuplicate(string name, int mainTypeId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT 1
                FROM [Main_Type]
                WHERE Archived = 0
                AND name = @name
                AND main_type_Id != @mainTypeId",
                DataHandler.P("@name", name),
                DataHandler.P("@mainTypeId", mainTypeId));
            return dt.Rows.Count > 0;
        }

        public void AddMaintenanceType(string name, string description)
        {
            dh.Execute(
                @"INSERT INTO [Main_Type] (name, description)
                VALUES (@name, @description)",
                DataHandler.P("@name", name),
                DataHandler.P("@description", description));
        }

        public void UpdateMaintenanceType(int mainTypeId, string name, string description)
        {
            dh.Execute(
                @"UPDATE [Main_Type]
                SET name = @name,
                    description = @description
                WHERE main_type_Id = @mainTypeId",
                DataHandler.P("@mainTypeId", mainTypeId),
                DataHandler.P("@name", name),
                DataHandler.P("@description", description));
        }

        public void ArchiveMaintenanceType(int mainTypeId)
        {
            dh.Execute(
                @"UPDATE [Main_Type]
                SET Archived = 1
                WHERE main_type_Id = @mainTypeId",
                DataHandler.P("@mainTypeId", mainTypeId));
        }
    }

    public class MaintenanceType
    {
        public int TypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IDNameDisplay { get { return $"MT ID: {this.TypeId} - {this.Name}"; } }
    }
}