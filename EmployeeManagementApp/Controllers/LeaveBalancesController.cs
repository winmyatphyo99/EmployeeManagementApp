using EmployeeManagement.Services;
using EmployeeManagementApp.Data;

using EmployeeManagementApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    public class LeaveBalancesController : Controller
    {

        private readonly ApplicationDbContext _context;
        

        public LeaveBalancesController(ApplicationDbContext context)
        {
            _context = context;
            
        }


        public async Task<IActionResult> Index()
        {
            var results = await _context.Employees
                .Include(x => x.Status)
                .ToListAsync();
            
            
            
            return View(results);
        }



        [HttpGet]
        public IActionResult AdjustLeaveBalance(int id)
        {
            LeaveAdjustmentEntry leaveadjustment = new();

            leaveadjustment.EmployeeId = id;
            ViewData["AdjustmentTypeId"] = new SelectList(_context.SystemCodeDetails
                .Include(y=>y.SystemCode)
                .Where(x=>x.SystemCode.Code == "LeaveAdjustment"), "Id", "Description");
            
            
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName",id);
            ViewData["LeavePeriodId"] = new SelectList(_context
                .LeavePeriods
                .Where(x=>x.Closed == false), "Id", "Name");
            return View(leaveadjustment);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdjustLeaveBalance(LeaveAdjustmentEntry leaveAdjustmentEntry)
        {
            try
            {
                var adjustmenttype = _context.SystemCodeDetails
           .Include(x => x.SystemCode)
           .Where(y => y.SystemCode.Code == "LeaveAdjustment" && y.Id == leaveAdjustmentEntry.AdjustmentTypeId)
           .FirstOrDefault();

                leaveAdjustmentEntry.AdjustmentDescription = leaveAdjustmentEntry.AdjustmentDescription + "-" + adjustmenttype.Description;
                leaveAdjustmentEntry.Id = 0;
                var UserId = User.GetUserId();

                _context.Add(leaveAdjustmentEntry);
                await _context.SaveChangesAsync(UserId);


                var employee = await _context.Employees.FindAsync(leaveAdjustmentEntry.EmployeeId);
                // Use the ?? operator to treat NULL as 0 during calculation
                var currentAllocated = employee.AllocatedLeaveDays ?? 0;
                var adjustmentAmount = leaveAdjustmentEntry.NoOfDays;

                if (adjustmenttype.Code == "Positive")
                {
                    employee.LeaveOutstandingBalance = currentAllocated + adjustmentAmount;
                }
                else
                {
                    employee.LeaveOutstandingBalance = currentAllocated - adjustmentAmount;
                }

                _context.Update(employee);
                await _context.SaveChangesAsync(UserId);
                TempData["Message"] = "Leave Balance Adjust Successfully";
                return RedirectToAction(nameof(Index));


            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error Adjusting Leave Balance" + ex.Message;
                return View(leaveAdjustmentEntry);
            }
            ViewData["LeavePeriodId"] = new SelectList(_context.LeavePeriods
                .Where(x => x.Closed == false), "Id", "Name",leaveAdjustmentEntry.LeavePeriodId);
            ViewData["AdjustmentTypeId"] = new SelectList(_context.SystemCodeDetails, "Id", "Description", leaveAdjustmentEntry.AdjustmentTypeId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "id", "FullName", leaveAdjustmentEntry.EmployeeId);
            
        }
    }
}
