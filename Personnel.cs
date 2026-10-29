using PrimeMaintenance;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrimeMaintenance
{
    public enum PersonnelRole
    {
        Requester,
        MaintenancePersonnel
    }

    public abstract class Personnel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string Landline { get; set; }
        public string Email { get; set; }
        public Department Department { get; set; }
        public abstract PersonnelRole Role { get; }
        public string FullName { get { return this.FirstName + " " + this.MiddleName + " " + this.LastName; } }
    }

    public class Requester : Personnel
    {
        public override PersonnelRole Role => PersonnelRole.Requester;
    }

    public class MaintenancePersonnel : Personnel
    {
        public string MainPersId { get; set; }
        public string Gender { get; set; }
        public string CivilStatus { get; set; }
        public string DateOfBirth { get; set; }
        public string JobTitle { get; set; }

        public override PersonnelRole Role => PersonnelRole.MaintenancePersonnel;

        public string toGender
        {
            get
            {
                if (this.Gender == "M")
                    return "Male";
                else if (this.Gender == "F")
                    return "Female";
                else
                    return "Other";
            }
        }

        public string toCivilStatus
        {
            get
            {
                switch(this.CivilStatus)
                {
                    case "S":
                        return "Single";
                    case "M":
                        return "Married";
                    case "W":
                        return "Widowed";
                    case "D":
                        return "Divorced";
                    case "E":
                        return "Separated";
                    default:
                        return "Single";
                }
            }
        }

        public int Age
        {
            get
            {
                DateTime bryr = DateTime.ParseExact(this.DateOfBirth, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var today = DateTime.Today;
                int age = today.Year - bryr.Year;
                if (bryr.Date > today.AddYears(-age)) age--;
                return age;
            }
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
        public string DepartmentName { get { return this.name; } }
        public string Description { get { return this.description; } }
        public string Location { get { return this.location; } }
    }
}
