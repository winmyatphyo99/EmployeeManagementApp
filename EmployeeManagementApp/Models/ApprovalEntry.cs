using System.ComponentModel;

namespace EmployeeManagementApp.Models
{
    public class ApprovalEntry
    {
        public int Id { get; set; }

        [DisplayName("Record Id")]
        public int RecordId { get; set; }

        [DisplayName("Document Type")]
        public int DocumentTypeId { get; set; }
        public SystemCodeDetail? DocumentType { get; set; }

        [DisplayName("Sequence No")]
        public int SequenceNo { get; set; }

        [DisplayName("Approver Name")]
        public string ApproverId { get; set; } = string.Empty;
        public ApplicationUser? Approver { get; set; }

        public int StatusId { get; set; }
        public SystemCodeDetail? Status { get; set; }

        [DisplayName("Date Sent for Approval")]
        public DateTime DateSentForApproval { get; set; }

        [DisplayName("Last Modified On")]
        public DateTime LastModifiedOn { get; set; }

        [DisplayName("Last Modified By")]
        public string LastModifiedById { get; set; }

        public ApplicationUser LastModifiedBy { get; set; }

        [DisplayName("Comments")]
        public string Comments { get; set; } = string.Empty;

        [DisplayName("Controller Name")]
        public string ControllerName { get; set; }
    }
}
