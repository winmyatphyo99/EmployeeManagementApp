using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models
{ 
    public class LeaveApplication: ApprovalActivity
    {
        public int Id { get; set; }
        
        [Display(Name="Employee Name")]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        
        [Display(Name = "No Of Leave Days")]

        [Required(ErrorMessage = "Leave Day is required")]
        
        public double NoOfDays { get; set; }

        [Required(ErrorMessage = "Start Date is required")]

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Leave Duration is required")]

        [Display(Name = "Leave Duration")]
        public int DurationId { get; set; }
        public SystemCodeDetail Duration { get; set; }

        [Required(ErrorMessage = "Leave Type is required")]

        [Display(Name = "Leave Type")]
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; }
        
        [Display(Name = "Notes")]
        public string? Attachment { get; set; }
        public string Description { get; set; }
        
        [Display(Name = "Status")]
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [Display(Name = "Approval Notes")]
        public string? ApprovalNotes { get; set; }
    }
}
