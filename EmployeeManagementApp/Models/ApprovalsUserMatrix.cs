using System.ComponentModel;

namespace EmployeeManagementApp.Models
{
    public class ApprovalsUserMatrix:UserActivity
    {
        public int Id { get; set; }

        [DisplayName("User Name")]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [DisplayName("Document Type")]
        public int DocumentTypeId { get; set; }
        public SystemCodeDetail DocumentType { get; set; }

        [DisplayName("WorkFlow User Group")]
        public int WorkFlowUserGroupId { get; set; }
        public WorkFlowUserGroup WorkFlowUserGroup { get; set; }

        [DisplayName("Is Active")]
        public bool Active { get; set; }

    }
}
