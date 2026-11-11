using System;
using System.CodeDom;
using System.Data;

namespace PrimeMaintenance
{
    public class PersonnelController
    {
        private readonly DataHandler dh;
        private readonly DeptController dc;
        private static List<Requester> reqPList;
        private static List<MaintenancePersonnel> mainPList;

        public PersonnelController(MainSystem sys)
        {
            this.dh = sys.DH;
            this.dc = sys.DC;
        }

        public static readonly string MobileRegex = "^09\\d{9}$";
        public static readonly string LandlineRegex = "^([0-9]{3,4}\\-[0-9]{4}|[0-9]{7,8})$";
        public static readonly string EmailRegex = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$";

        public Personnel LoadPerson(int persId)
        {
            DataTable dt = dh.GetTable(
                @"SELECT p.pers_id, p.first_name, p.middle_name, p.last_name,
                 p.mobile_no, p.landline_no, p.email,
                 d.dept_id, d.name, d.description, d.location,
                 m.main_pers_id, m.gender, m.civil, m.job_title, m.birth_date, m.archived AS main_archived
                 FROM Personnel p
                 JOIN Department d ON d.dept_id = p.dept_id
                 LEFT JOIN Main_Pers m ON m.pers_id = p.pers_id
                 WHERE p.pers_id = @id",
                DataHandler.P("@id", persId));

            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];

            Personnel person;
            if (r["main_pers_id"] != DBNull.Value)
            {
                person = toMaintenancePersonnel(r);
            }
            else
            {
                person = toRequester(r);
            }

            return person;
        }

        public DataTable GetPersonnel()
        {
            return dh.GetTable(
                @"SELECT p.pers_id, p.first_name, p.middle_name, p.last_name,
                 p.mobile_no, p.landline_no, p.email, d.name AS dept_name
                 FROM Personnel p
                 JOIN Department d ON d.dept_id = p.dept_id
                 WHERE p.archived = 0");
        }

        public DataTable SearchPersonnel(string search)
        {
            search = (search ?? "").Trim();

            return dh.GetTable(
                $@"SELECT p.pers_id,
                  p.first_name, p.middle_name, p.last_name,
                  p.mobile_no, p.landline_no, p.email,
                  d.name AS dept_name
                  FROM Personnel p
                  JOIN Department d ON d.dept_id = p.dept_id
                  WHERE p.archived = 0
                  AND (   @s = ''
                  OR CAST(p.pers_id AS NVARCHAR(20)) LIKE @like ESCAPE '\'
                  OR p.first_name                    LIKE @like ESCAPE '\'
                  OR p.middle_name                   LIKE @like ESCAPE '\'
                  OR p.last_name                     LIKE @like ESCAPE '\'
                  OR CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) LIKE @like ESCAPE '\'
                  OR CONCAT_WS(' ', p.first_name, p.last_name)                LIKE @like ESCAPE '\'
                  OR d.name                          LIKE @like ESCAPE '\'
                  OR p.mobile_no                     LIKE @like ESCAPE '\'
                  OR p.landline_no                   LIKE @like ESCAPE '\'
                  OR p.email                         LIKE @like ESCAPE '\')",
                DataHandler.P("@s", search),
                DataHandler.P("@like", DataHandler.LikePattern(search)));
        }

        public Requester toRequester(DataRow r)
        {
            return new Requester
            {
                Id = Convert.ToInt32(r["pers_id"]),
                FirstName = r["first_name"].ToString(),
                MiddleName = r["middle_name"] as string,
                LastName = r["last_name"].ToString(),
                Mobile = r["mobile_no"] as string,
                Landline = r["landline_no"] as string,
                Email = r["email"] as string,
                Department = dc.toDepartment(r)
            };
        }

        public void AddRequester(string firstName, string middleName, string lastName, 
                                 string mobile, string landline, string email, int deptId)
        {
            dh.Execute(
                @"INSERT INTO Personnel (first_name, middle_name, last_name, mobile_no, landline_no, email, dept_id)
                  VALUES (@first, @middle, @last, @mobile, @landline, @email, @dept)",
                DataHandler.P("@first", firstName),
                DataHandler.P("@middle", middleName),
                DataHandler.P("@last", lastName),
                DataHandler.P("@mobile", mobile),
                DataHandler.P("@landline", landline),
                DataHandler.P("@email", email),
                DataHandler.P("@dept", deptId));
        }

        public void UpdateRequester(int persId, string firstName, string middleName, string lastName,
                                    string mobile, string landline, string email, int deptId)
        {
            dh.Execute(
                @"UPDATE Personnel
                  SET first_name = @first,
                      middle_name = @middle,
                      last_name = @last,
                      mobile_no = @mobile,
                      landline_no = @landline,
                      email = @email,
                      dept_id = @dept
                  WHERE pers_id = @id",
                DataHandler.P("@first", firstName),
                DataHandler.P("@middle", middleName),
                DataHandler.P("@last", lastName),
                DataHandler.P("@mobile", mobile),
                DataHandler.P("@landline", landline),
                DataHandler.P("@email", email),
                DataHandler.P("@dept", deptId),
                DataHandler.P("@id", persId));
        }

        public void ArchiveRequester(int persId)
        {
            dh.Execute(
                @"UPDATE Personnel
                  SET archived = 1
                  WHERE pers_id = @id",
                DataHandler.P("@id", persId));
        }

        public Requester MainPersToRequester(MaintenancePersonnel r)
        {
            return new Requester
            {
                Id = r.Id,
                FirstName = r.FirstName,
                MiddleName = r.MiddleName,
                LastName = r.LastName,
                Mobile = r.Mobile,
                Landline = r.Landline,
                Email = r.Email,
                Department = r.Department
            };
        }

        public MaintenancePersonnel toMaintenancePersonnel(DataRow r)
        {
            return new MaintenancePersonnel
            {
                Id = Convert.ToInt32(r["pers_id"]),
                FirstName = r["first_name"].ToString(),
                MiddleName = r["middle_name"] as string,
                LastName = r["last_name"].ToString(),
                Mobile = r["mobile_no"] as string,
                Landline = r["landline_no"] as string,
                Email = r["email"] as string,
                Department = dc.toDepartment(r),
                MainPersId = r["main_pers_id"].ToString(),
                Gender = r["gender"].ToString(),
                CivilStatus = r["civil"].ToString(),
                JobTitle = r["job_title"].ToString(),
                DateOfBirth = Convert.ToDateTime(r["birth_date"]).ToString("yyyy-MM-dd"),
                IsArchived = (bool)r["main_archived"]
            };
        }

        public DataTable GetMainPers()
        {
            return dh.GetTable(
                @"SELECT m.main_pers_id, p.pers_id, p.first_name, p.middle_name, p.last_name,
                 m.job_title, m.gender, m.civil, m.birth_date,
                 p.mobile_no, p.landline_no, p.email, d.name AS dept_name
                 FROM Main_Pers m
                 JOIN Personnel p ON p.pers_id = m.pers_id
                 LEFT JOIN Department d ON d.dept_id = p.dept_id
                 WHERE p.archived = 0 AND m.archived = 0");
        }

        public DataTable SearchMainPers(string search)
        {
            search = (search ?? "").Trim();

            return dh.GetTable(
                @"SELECT m.main_pers_id, p.pers_id,
                 CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS full_name,
                 m.job_title, m.gender, m.civil,
                 m.birth_date, a.age,
                 p.mobile_no, p.landline_no, p.email,
                 d.name AS dept_name
          FROM Main_Pers m
          JOIN Personnel p ON p.pers_id = m.pers_id
          JOIN Department d ON d.dept_id = p.dept_id
          CROSS APPLY (SELECT DATEDIFF(YEAR, m.birth_date, GETDATE())
                              - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, m.birth_date, GETDATE()), m.birth_date)
                                          > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS age) a
          WHERE p.archived = 0 AND m.archived = 0
            AND (   @s = ''
                 OR CAST(m.main_pers_id AS NVARCHAR(20)) LIKE @like ESCAPE '\'
                 OR p.first_name                         LIKE @like ESCAPE '\'
                 OR p.middle_name                        LIKE @like ESCAPE '\'
                 OR p.last_name                          LIKE @like ESCAPE '\'
                 OR CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) LIKE @like ESCAPE '\'
                 OR CONCAT_WS(' ', p.first_name, p.last_name)                LIKE @like ESCAPE '\'
                 OR m.job_title                          LIKE @like ESCAPE '\'
                 OR d.name                               LIKE @like ESCAPE '\'
                 OR CAST(a.age AS NVARCHAR(10))          = @s)
          ORDER BY p.last_name, p.first_name",
                DataHandler.P("@s", search),
                DataHandler.P("@like", DataHandler.LikePattern(search)));
        }

        public void AddMaintenancePersonnel(string pers_id, string jobTitle, string gender, string civilStatus, DateTime birthDate)
        {
            dh.Execute(
                @"INSERT INTO Main_Pers (pers_id, job_title, gender, civil, birth_date)
                  VALUES (@pers_id, @jobTitle, @gender, @civilStatus, @birthDate)",
                DataHandler.P("@pers_id", pers_id),
                DataHandler.P("@jobTitle", jobTitle),
                DataHandler.P("@gender", gender),
                DataHandler.P("@civilStatus", civilStatus),
                DataHandler.P("@birthDate", birthDate));
        }

        public void UpdateMaintenancePersonnel(string main_pers_id, string jobTitle, string gender, string civilStatus, DateTime birthDate)
        {
            dh.Execute(
                @"UPDATE Main_Pers
                  SET job_title = @jobTitle,
                      gender = @gender,
                      civil = @civilStatus,
                      birth_date = @birthDate,
                      archived = 0
                  WHERE main_pers_id = @main_pers_id",
                DataHandler.P("@main_pers_id", main_pers_id),
                DataHandler.P("@jobTitle", jobTitle),
                DataHandler.P("@gender", gender),
                DataHandler.P("@civilStatus", civilStatus),
                DataHandler.P("@birthDate", birthDate));
        }

        public void ArchiveMaintenancePersonnel(string main_pers_id)
        {
            dh.Execute(
                @"UPDATE Main_Pers
                  SET archived = 1
                  WHERE main_pers_id = @main_pers_id",
                DataHandler.P("@main_pers_id", main_pers_id));
        }
    }
}
