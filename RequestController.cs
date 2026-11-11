using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PrimeMaintenance
{
    public class RequestController
    {
        private readonly DataHandler dh;
        private readonly PersonnelController pc;
        private readonly MaintenanceController mc;
        private readonly DeptController dc;

        public RequestController(MainSystem sys)
        {
            this.dh = sys.DH;
            this.pc = sys.PC;
            this.mc = sys.MC;
            this.dc = sys.DC;
        }

        public DataTable GetRequests(string status = null)
        {
            return dh.GetTable(
                $@"SELECT r.request_id, r.Name, r.main_type_id, mt.Name AS main_type_name, 
                 r.Status, r.pers_id, 
                 CONCAT(p.first_name, ' ', p.middle_name, ' ', p.last_name) AS requester_name,
                 r.Location, r.dept_id, d.Name AS dept_name, r.date_created
                 FROM [Request] r
                 JOIN [Department] d ON r.dept_id = d.dept_id
                 LEFT JOIN [Personnel] p ON r.pers_id = p.pers_id
                 LEFT JOIN [Main_Type] mt ON r.main_type_id = mt.main_type_id
                 WHERE Status != 'X' { (status != null ? $" AND Status = '{status}'" : "") }");
        }

        public Request LoadRequest(int requestId)
        {
            try
            {
                DataTable dt = dh.GetTable(
                    @"SELECT request_id, Name, main_type_id, Status, pers_id, Location, dept_id, date_created
                    FROM [Request] WHERE request_id = @requestId",
                    DataHandler.P("@requestId", requestId.ToString()));

                if (dt.Rows.Count == 0)
                    return null;

                DataRow row = dt.Rows[0];

                Department dept = dc.LoadDepartment(Convert.ToInt32(row["dept_id"]));
                Personnel person = pc.LoadPerson(Convert.ToInt32(row["pers_id"]));
                MaintenanceType mainType = mc.LoadMainType(Convert.ToInt32(row["main_type_id"]));
                if (person is MaintenancePersonnel) person = pc.MainPersToRequester((MaintenancePersonnel)person);

                Request r = new Request(
                    Convert.ToInt32(row["request_Id"]),
                    row["Location"].ToString(),
                    row["date_created"].ToString(),
                    row["Status"].ToString(),
                    row["Name"].ToString(),
                    dept,
                    mainType,
                    (Requester)person
                );

                GetRequestMainPers(r);
                return r;
            }

            catch (Exception ex)
            {
                return null;
            }
        }

        public void GetRequestMainPers(Request request)
        {
            try
            {
                DataTable dt = dh.GetTable(
                 @"SELECT m.pers_id AS id
                 FROM [Request_Main_Pers] r
                 JOIN [Main_Pers] m ON r.main_pers_id = m.main_pers_id
                 WHERE request_id = @requestId",
                DataHandler.P("@requestId", request.Id));

                foreach (DataRow row in dt.Rows)
                {
                    MaintenancePersonnel mp = (MaintenancePersonnel)pc.LoadPerson(Convert.ToInt32(row["id"]));
                    request.AddMaintenancePersonnel(mp);
                }
            }

            catch (Exception ex) { }
        }

        public DataTable SearchRequests(string search, string status = null)
        {
            try
            {
                search = (search ?? "").Trim();

                string escaped = search.Replace("\\", "\\\\")
                                       .Replace("%", "\\%")
                                       .Replace("_", "\\_")
                                       .Replace("[", "\\[");

                return dh.GetTable(
                     $@"SELECT r.request_id, r.Name, r.main_type_id, mt.Name AS main_type_name, 
                     r.Status, r.pers_id, 
                     CONCAT(p.first_name, ' ', p.middle_name, ' ', p.last_name) AS requester_name,
                     r.Location, r.dept_id, d.Name AS dept_name, r.date_created
                     FROM [Request] r
                     JOIN [Department] d ON r.dept_id = d.dept_id
                     JOIN [Personnel] p ON r.pers_id = p.pers_id
                     LEFT JOIN [Main_Type] mt ON r.main_type_id = mt.main_type_id
                     CROSS APPLY (SELECT CASE r.status
                     WHEN 'P' THEN 'Pending'
                     WHEN 'O' THEN 'Ongoing'
                     WHEN 'C' THEN 'Completed'
                     ELSE r.status END AS status_name) s
                     OUTER APPLY (SELECT STRING_AGG(CONCAT_WS(' ', ap.first_name, ap.middle_name, ap.last_name), ', ') AS assigned_names
                     FROM [Request_Main_Pers] rmp
                     JOIN [Main_Pers] mp ON mp.main_pers_id = rmp.main_pers_id
                     JOIN [Personnel] ap ON ap.pers_id = mp.pers_id
                     WHERE rmp.request_id = r.request_id) mp
                 WHERE Status != 'X' {(status != null ? $" AND r.Status = '{status}'" : "")}
                 AND (  @s = ' '
                 OR r.Name LIKE @like ESCAPE '\'
                 OR r.request_id LIKE @like ESCAPE '\'
                 OR s.status_name LIKE @like ESCAPE '\'
                 OR r.Location LIKE @like ESCAPE '\'
                 OR d.Name LIKE @like ESCAPE '\'
                 OR mt.Name LIKE @like ESCAPE '\'
                 OR CONCAT(p.first_name, ' ', p.middle_name, ' ', p.last_name) LIKE @like ESCAPE '\'
                 OR CONCAT(p.first_name, ' ', p.last_name) LIKE @like ESCAPE '\'
                 OR mp.assigned_names LIKE @like ESCAPE '\'
                 OR r.date_created LIKE @like ESCAPE '\')",
                     DataHandler.P("@s", search),
                     DataHandler.P("@like", "%" + escaped + "%"));
            }

            catch (Exception ex)
            {
                return null;
            }
        }

        public void AddRequest(int pers_id, int main_type_id, int dept_id, 
                              string location, string status, string name, List<MaintenancePersonnel> main_pers)
        {
            dh.InTransaction(s =>
            {
                int id = s.Scalar<int>(
                    @"INSERT INTO [Request] (name, location, status, pers_id, main_type_id, dept_id)
                    VALUES (@name, @location, @status, @pers_id, @main_type_id, @dept_id);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DataHandler.P("@name", name),
                    DataHandler.P("@location", location),
                    DataHandler.P("@status", status),
                    DataHandler.P("@pers_id", pers_id),
                    DataHandler.P("@main_type_id", main_type_id),
                    DataHandler.P("@dept_id", dept_id));

                foreach (MaintenancePersonnel p in main_pers)
                {
                    s.Execute(
                        @"INSERT INTO [Request_Main_Pers] (request_id, main_pers_id)
                        VALUES (@request_id, @main_pers_id)",
                        DataHandler.P("@request_id", id),
                        DataHandler.P("@main_pers_id", Convert.ToInt32(p.MainPersId)));
                }
            });
        }

        public void UpdateRequest(int request_id, int pers_id, int main_type_id, int dept_id, 
                                  string location, string status, string name, List<MaintenancePersonnel> main_pers)
        {
            dh.Execute(
                @"UPDATE [Request]
                SET name = @name,
                location = @location,
                status = @status,
                pers_id = @pers_id,
                main_type_id = @main_type_id,
                dept_id = @dept_id
                WHERE request_id = @request_id",
                DataHandler.P("@request_id", request_id),
                DataHandler.P("@name", name),
                DataHandler.P("@location", location),
                DataHandler.P("@status", status),
                DataHandler.P("@pers_id", pers_id),
                DataHandler.P("@main_type_id", main_type_id),
                DataHandler.P("@dept_id", dept_id));

            dh.Execute(
                @"DELETE FROM [Request_Main_Pers]
                WHERE request_id = @request_id",
                DataHandler.P("@request_id", request_id));

            foreach (MaintenancePersonnel p in main_pers)
            {
                dh.Execute(
                    @"INSERT INTO [Request_Main_Pers] (request_id, main_pers_id)
                    VALUES (@request_id, @main_pers_id)",
                    DataHandler.P("@request_id", request_id),
                    DataHandler.P("@main_pers_id", p.MainPersId));
            }
        }

        public void ArchiveRequest(int requestID)
        {
            dh.Execute(
                @"UPDATE [Request]
                SET Status = 'X'
                WHERE request_id = @request_id",
                DataHandler.P("@request_id", requestID));
        }
    }
}
