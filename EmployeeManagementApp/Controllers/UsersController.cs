using EmployeeManagement.Services;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager) 
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(x=>x.Role).ToListAsync();
            return View(users);
        }


        //Get All Users
        [HttpGet]
        public async Task<IActionResult> Create()
        {   
            
            //ViewData["RoleId"]=>to pass data from controller to view
            //_context.Roles=>table name(Identity)/It returns a collection of roles (e.g., Admin, User, Manager)
            //new SelectList(...)=>dropdown list
            //How it is used in View=><select asp-for="RoleId" asp-items="ViewBag.RoleId"></select>
            //OR <select asp-items="(SelectList)ViewData["RoleId"]"></select>
            ViewData["RoleId"] = new SelectList(_roleManager.Roles, "Id", "Name");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            ViewBag.RoleId = new SelectList(_roleManager.Roles, "Id", "Name", model.RoleId);

            try
            {
                ApplicationUser user = new ApplicationUser
                {
                    UserName = model.UserName,
                    FirstName = model.FirstName,
                    MiddleName = model.MiddleName,
                    LastName = model.LastName,
                    NationalId = model.NationalId,
                    Email = model.Email,
                    EmailConfirmed = true,
                    PhoneNumber = model.PhoneNumber,
                    PhoneNumberConfirmed = true,
                    CreatedOn = DateTime.Today,
                    CreatedById = User.GetUserId(),
                    RoleId = model.RoleId
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    TempData["Error"] = "User creation failed" + result.Errors.ToString();

                    // ✅ RETURN HERE (IMPORTANT)
                    ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Name", model.RoleId);
                    return View(model);
                }

                var role = await _roleManager.FindByIdAsync(model.RoleId);
                if (role != null)
                {
                    await _userManager.AddToRoleAsync(user, role.Name);
                }

                TempData["Message"] = "User Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "User creation failed " + ex.Message;

                // ✅ RETURN HERE
                ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Name", model.RoleId);
                return View(model);
            }
        }
    }
}
