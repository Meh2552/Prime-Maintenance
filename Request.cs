using System;
using System.Collections.Generic;
using System.Text;

namespace PrimeMaintenance
{
    public class Request
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string DateCreated { get; set; }
        public string Status { get; set; }
        public Department Dept { get; set; }
        public MaintenanceType MainType { get; set; }
        public Requester Requester { get; set; }
        public List<MaintenancePersonnel> MainPers { get; set; }

        public Request(int id, string location, string dateCreated, string status, string name,
                       Department dept, MaintenanceType mainType, Requester requester)
        {
            Id = id;
            Name = name;
            Location = location;
            DateCreated = dateCreated;
            Status = status;
            Dept = dept;
            MainType = mainType;
            Requester = requester;
        }

        public DateTime ToDTDateCreated
        {
            get
            {
                if (DateTime.TryParse(this.DateCreated, out DateTime dt))
                {
                    return dt;
                }
                else
                {
                    return DateTime.MinValue;
                }
            }
        }

        public string ToStatusDisplay
        {
            get
            {
                switch (this.Status)
                {
                    case "P":
                        return "Pending";
                    case "O":
                        return "Ongoing";
                    case "C":
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }

        public void AddMaintenancePersonnel(MaintenancePersonnel personnel)
        {
            if (MainPers == null)
            {
                MainPers = new List<MaintenancePersonnel>();
            }
            MainPers.Add(personnel);
        }
    }
}
