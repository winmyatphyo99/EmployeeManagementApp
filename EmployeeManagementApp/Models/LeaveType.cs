using System.ComponentModel;

namespace EmployeeManagementApp.Models
{
    public class LeaveType:UserActivity
    {
        public int Id { get; set; }

        [DisplayName("Leave Type Code")]
        public string Code { get; set; }

        [DisplayName("Leave Type Name")]
        public string Name { get; set; }

        [DisplayName("Number of Days")]
        public decimal Days { get; set; }

    }
}
