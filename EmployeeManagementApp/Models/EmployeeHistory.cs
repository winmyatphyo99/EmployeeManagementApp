namespace EmployeeManagementApp.Models
{
    public class EmployeeHistory:UserActivity
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int? OldDepartmentId { get; set; }
        public Department OldDepartment { get; set; }
        public int? NewDepartmentId { get; set; }
        public Department NewDepartment { get; set; }
        public int? OldDesignationId { get; set; }
        public Department OldDesignation { get; set; }
        public int? NewDesignationId { get; set; }
        public Department NewDesignation { get; set; }
        public Decimal? OldSalary { get; set; }
        public Decimal? NewSalary { get; set; }
        public int ChangeTypeId { get; set; }
        public SystemCodeDetail ChangeType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Reason { get; set; }
    }
}
