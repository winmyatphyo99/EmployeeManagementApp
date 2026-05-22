using EmployeeManagement.Services;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    public class LeaveTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaveTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LeaveTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.LeaveTpyes.ToListAsync());
        }

        // GET: LeaveTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveType = await _context.LeaveTpyes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (leaveType == null)
            {
                return NotFound();
            }

            return View(leaveType);
        }

        // GET: LeaveTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveType leaveType)
        {
            try
            {
                // 🔥 Remove ALL problematic validation fields
                ModelState.Remove("CreatedBy");
                ModelState.Remove("CreatedOn");
                ModelState.Remove("ModifiedBy");
                ModelState.Remove("ModifiedOn");

                ModelState.Remove("CreatedBy.Id");
                ModelState.Remove("CreatedBy.UserName");
                ModelState.Remove("ModifiedBy.Id");
                ModelState.Remove("ModifiedBy.UserName");

                if (ModelState.IsValid)
                {
                    var UserId = User.GetUserId();

                    leaveType.CreatedById = UserId;
                    leaveType.CreatedOn = DateTime.Now;
                    leaveType.ModifiedOn = DateTime.Now;
                    _context.Add(leaveType);

                    // 🔥 use default first to confirm saving works
                    await _context.SaveChangesAsync(UserId);

                    TempData["Message"] = "Leave Type Created Successfully";

                    return RedirectToAction(nameof(Index));
                }

                return View(leaveType);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating leave type " + ex.Message;
                return View(leaveType);
            }
        }

        // GET: LeaveTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveType = await _context.LeaveTpyes.FindAsync(id);
            if (leaveType == null)
            {
                return NotFound();
            }
            return View(leaveType);
        }

        // POST: LeaveTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LeaveType leaveType)
        {
            if (id != leaveType.Id)
            {
                return NotFound();
            }
            ModelState.Remove("CreatedBy");
            ModelState.Remove("ModifiedBy");


            if (ModelState.IsValid)
            {
                try
                {
                    var UserId = User.GetUserId();

                    //Get Old Values
                    var oldleavetype = await _context.LeaveTpyes.FindAsync(id);
                    leaveType.ModifiedOn = DateTime.Now;
                    leaveType.ModifiedById = UserId;
                    _context.Entry(oldleavetype).CurrentValues.SetValues(leaveType);
                    await _context.SaveChangesAsync(UserId);
                    TempData["Message"] = "Leave Type Updated Successfully";
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!LeaveTypeExists(leaveType.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                    TempData["Error"] = "Leave type could not be updated successfully" + ex.Message;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(leaveType);
        }

        // GET: LeaveTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveType = await _context.LeaveTpyes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (leaveType == null)
            {
                return NotFound();
            }

            return View(leaveType);
        }

        // POST: LeaveTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leaveType = await _context.LeaveTpyes.FindAsync(id);
            if (leaveType != null)
            {
                _context.LeaveTpyes.Remove(leaveType);
            }

            var UserId = User.GetUserId();
            await _context.SaveChangesAsync(UserId);
            return RedirectToAction(nameof(Index));
        }

        private bool LeaveTypeExists(int id)
        {
            return _context.LeaveTpyes.Any(e => e.Id == id);
        }
    }
}
