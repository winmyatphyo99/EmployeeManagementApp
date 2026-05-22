using AutoMapper;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.ViewModels;

namespace EmployeeManagementApp.Profiles
{
    public class AutomapperProfiles :Profile
    {
        public AutomapperProfiles()
        {
            CreateMap<Employee,EmployeeViewModel>().ReverseMap();
        }
    }
}
