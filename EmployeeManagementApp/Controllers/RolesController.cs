using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace EmployeeManagementApp.Controllers
{
    public class RolesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        //Get All Roles
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }


        //Create Role
        [HttpPost]
        public async Task<IActionResult> Create(RolesViewModel model)
        {
            try
            {
                IdentityRole role = new IdentityRole();
                role.Name = model.RoleName;
                var result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    TempData["Message"] = "Role Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Error creating Role ";
                    return View(model);
                }

            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating System Code Details " + ex.Message;
                return View(model);
            }
        }


        //Edit Role
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = new RolesViewModel();
            var result = await _roleManager.FindByIdAsync(id);
            role.RoleName = result.Name;
            role.Id = result.Id;

            return View(role);
        }


        //Edit Role
        [HttpPost]
        public async Task<IActionResult> Edit(string id,RolesViewModel model)
        {
            
            var result = await _roleManager.FindByIdAsync(id);
            result.Name = model.RoleName;


            var finalresult = await _roleManager.UpdateAsync(result);
            if (finalresult.Succeeded)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(model);
            }
        }
    }
}