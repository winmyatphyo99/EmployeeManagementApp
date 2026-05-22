using EmployeeManagementApp.Models;
using System.ComponentModel;

namespace EmployeeManagementApp.ViewModels
{
    public class ProfileViewModel
    {
        //ICollection<T>=>to hold multiple profiles in one object
        public ICollection<SystemProfile> Profiles { get; set; }

        public ICollection<int> RolesRightsIds { get; set; }

        public int[] Ids { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }//A dropdown to select a role

        [DisplayName("System Task")]
        public int TaskId { get; set; }

    }
}
