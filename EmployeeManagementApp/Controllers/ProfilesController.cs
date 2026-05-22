using EmployeeManagement.Services;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    
    public class ProfilesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProfilesController(ApplicationDbContext context)
        {   
            _context = context; 
        }

        public async Task<ActionResult> Index() 
        {
            var tasks = new ProfileViewModel();
            
            //Fetching roles from database
            var roles = await _context.Roles.OrderBy(x => x.Name).ToListAsync();//sort roles alphabetically by Name

            //Creating a dropdown list
            ViewBag.Roles = new SelectList(roles, "Id","Name");

            //_context.SystemProfiles → fetches from the SystemProfiles table
            //.Include("Children.Children.Children") → eager loads nested children up to 3 levels
            //.OrderBy(x => x.Order) → sorts the profiles by some Order property
            //.Where(t => t.ProfileId == null) → only fetches root profiles (those without a parent).
            //.ToListAsync() → executes query asynchronously and stores results in tasks.Profiles.
            var systemtasks =  await _context.SystemProfiles
                .Include("Children.Children.Children")
                .OrderBy(x=>x.Order)
                 
                 .ToListAsync();

            ViewBag.Tasks = new SelectList(systemtasks, "Id", "Name");

            return View(tasks);
        
        
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AssignRights(ProfileViewModel vm)
        {
            try
            {
                var userid = User.GetUserId();
                var role = new RoleProfile
                {
                    TaskId = vm.TaskId,
                    RoleId = vm.RoleId,

                };
                _context.RoleProfiles.Add(role);
                await _context.SaveChangesAsync(userid);
                TempData["Message"] = "Role Assigned Successfully";
                return RedirectToAction("Index");


            }
            catch(Exception ex)
            {
                TempData["Error"] = "Error Assigning Role " + ex.Message;
                return View(vm);
            }
            
        }

        [HttpGet]
        public async Task<ActionResult> UserRights(string id)
        {
            var tasks = new ProfileViewModel();
            var allroles = await _context.Roles.OrderByDescending(x => x.Name).ToListAsync();
            ViewBag.RoleId = new SelectList(allroles, "Id","Name", id);

            tasks.RoleId = id;
            var systemtasks = await _context.SystemProfiles
                .Include(s=>s.Profile)
                .Include("Children.Children.Children")
                .OrderBy(x => x.Order)
                .ToListAsync();

            tasks.Profiles = systemtasks;
            tasks.RolesRightsIds = await _context.RoleProfiles.Where(x => x.RoleId == id).Select(r => r.TaskId).ToListAsync();

            return View(tasks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UserGroupRights(ProfileViewModel vm)
        {
            try
            {
                var Userid = User.GetUserId();
                var allrights = await _context.RoleProfiles.Where(x => x.RoleId == vm.RoleId).ToListAsync();
                _context.RoleProfiles.RemoveRange(allrights);
                await _context.SaveChangesAsync(Userid);

                foreach (var taskId in vm.Ids.Distinct())
                {
                    var role = new RoleProfile
                    {
                        TaskId = taskId,
                        RoleId = vm.RoleId,
                    };

                    _context.RoleProfiles.Add(role);
                    await _context.SaveChangesAsync(Userid);
                }
                TempData["Message"] = "Rights Assigned Successfully";
                return RedirectToAction("Index");

            }
            catch(Exception ex)
            {
                TempData["Error"] = "Rights could not be assigned successfully " + ex.Message;
                return RedirectToAction(nameof(UserRights));
            }
            
            
           


        }
    }
    
    }
