using EmployeeManagement.Services;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    public class LeaveApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public LeaveApplicationsController(IConfiguration configuration,ApplicationDbContext context)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: LeaveApplications
        public async Task<IActionResult> Index()
        {
            //var awaitingstatus = await _context.SystemCodeDetails
            //   .Include(x => x.SystemCode)
            //   .Where(y => y.SystemCode.Code == "LeaveApprovalStatus" && y.Code == "AwaitingApproval")
            //   .FirstOrDefaultAsync();

            //if (awaitingstatus == null)
            //{
            //    // Handle missing status gracefully
            //    ViewBag.ErrorMessage = "AwaitingApproval status not found.";
            //    return View(new List<LeaveApplication>());
            //}
            var leaveapplications = await _context.LeaveApplications
                    .AsNoTracking()
                   .Include(l => l.Duration)
                   .Include(l => l.Employee)
                   .Include(l => l.LeaveType)
                   .Include(l => l.Status)
                   .Include(l => l.CreatedBy)
                   .OrderByDescending(l=>l.CreatedOn)
                   .ToListAsync(); // ✅ awaited

            return View(leaveapplications); // ✅ correct type
        }

        // GET: ApprovedLeaveApplications lists
        public async Task<IActionResult> ApproveLeaveApplications()
        {
            var approvedstatus = await _context.SystemCodeDetails
               .Include(x => x.SystemCode)
               .Where(y => y.SystemCode.Code == "LeaveApprovalStatus" && y.Code == "Approved")
               .FirstOrDefaultAsync();

            var applicationDbContext = _context.LeaveApplications
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                .Include(l => l.CreatedBy)
                .Where(l => l.StatusId == approvedstatus!.Id);
            return View(await applicationDbContext.ToListAsync());
        }

        

        // GET: RejectedLeaveApplications lists
        public async Task<IActionResult> RejectedLeaveApplications()
        {
            var rejectedstatus = await _context.SystemCodeDetails
               .Include(x => x.SystemCode)
               .Where(y => y.SystemCode.Code == "LeaveApprovalStatus" && y.Code == "Rejected")
               .FirstOrDefaultAsync();

            var applicationDbContext = _context.LeaveApplications
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                .Where(l => l.StatusId == rejectedstatus!.Id);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: LeaveApplications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveApplication = await _context.LeaveApplications
                .AsNoTracking()
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                 .Include(l => l.CreatedOn)
                  .Include(l => l.CreatedBy)
                   .Include(l => l.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (leaveApplication == null)
            {
                return NotFound();
            }

            return View(leaveApplication);
        }

        // GET: LeaveApplications/Create
        public IActionResult Create()
        {
            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.
                Include(x=>x.SystemCode).
                Where(y=>y.SystemCode.Code=="LeaveDuration"),
                "Id", "Description");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name");
       
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveApplication leaveApplication, IFormFile leaveattachment)
        {
            try
            {
                // ---------------------------
                // 1. Handle file upload
                // ---------------------------
                if (leaveattachment != null && leaveattachment.Length > 0)
                {
                    var fileName = "LeaveAttachment_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + leaveattachment.FileName;

                    var path = _configuration["FileSettings:UploadFolder"];
                    if (string.IsNullOrEmpty(path))
                    {
                        ModelState.AddModelError("", "Upload folder is not configured.");
                        return View(leaveApplication);
                    }

                    var filePath = Path.Combine(path, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await leaveattachment.CopyToAsync(stream);
                    }

                    leaveApplication.Attachment = fileName;
                }

                var userid = User.GetUserId();
                leaveApplication.EndDate = leaveApplication
                    .StartDate.AddDays(leaveApplication.NoOfDays);

                // ---------------------------
                // 2. Get Pending Status
                // ---------------------------
                var pendingStatus = await _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .FirstOrDefaultAsync(y =>
                        y.Code == "AwaitingApproval" &&
                        y.SystemCode.Code == "LeaveApprovalStatus");

                if (pendingStatus == null)
                {
                    ModelState.AddModelError("", "AwaitingApproval status not found.");
                    return View(leaveApplication);
                }

                // ---------------------------
                // 3. Set metadata
                // ---------------------------
                leaveApplication.CreatedOn = DateTime.UtcNow;
                leaveApplication.CreatedById = userid;
                leaveApplication.StatusId = pendingStatus.Id;

                _context.Add(leaveApplication);
                await _context.SaveChangesAsync(userid);

                // ======================================================
                // IMPORTANT: Workflow logic MUST be AFTER SaveChanges
                // ======================================================

                // ---------------------------
                // 4. Leave Type
                // ---------------------------
                var documenttype = await _context.SystemCodeDetails
                 .Include(x => x.SystemCode)
                 .Where(x => x.SystemCode.Code == "DocumentTypes" && x.Code == "LeaveApplication")
                 .FirstOrDefaultAsync();


                if (documenttype == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                // ---------------------------
                // 5. User Group
                // ---------------------------
                var usergroup = await _context.ApprovalsUserMatrixs
                .FirstOrDefaultAsync(x =>
                    x.UserId == userid &&
                    x.DocumentTypeId == documenttype.Id &&
                    x.Active);

                if (usergroup == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                // ---------------------------
                // 6. Awaiting Approval Status
                // ---------------------------
                var awaitingapproval = await _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .FirstOrDefaultAsync(y =>
                        y.Code == "AwaitingApproval" &&
                        y.SystemCode.Code == "LeaveApprovalStatus");

                if (awaitingapproval == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                // ---------------------------
                // 7. Workflow Members
                // ---------------------------
                var approvers = await _context.WorkFlowUserGroupMembers
                     .Where(x => x.WorkFlowUserGroupId == usergroup.WorkFlowUserGroupId)
                     .OrderBy(x => x.SequenceNo)
                     .ToListAsync();
                if (usergroup == null)
                {
                    throw new Exception("usergroup is NULL");
                }

                _context.ApprovalEntries.AddRange(approvers.Select(a => new ApprovalEntry
                {
                    ApproverId = a.ApproverId,
                    RecordId = leaveApplication.Id,
                    ControllerName = "LeaveApplications",
                    DocumentTypeId = documenttype.Id,
                    SequenceNo = a.SequenceNo,
                    StatusId = awaitingapproval.Id,
                    DateSentForApproval = DateTime.Now,
                    LastModifiedOn = DateTime.Now,
                    LastModifiedById = userid,
                    Comments = "Sent For Approval"
                }));

                await _context.SaveChangesAsync(userid);
                TempData["Message"] = "Leave Application Created Successfully";
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                TempData["Error"] = "An Error occurs while creating leave application" + ex.Message;
                return RedirectToAction(nameof(Index));
            }
       
        }

        // GET: LeaveApplications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var leaveApplication = await _context.LeaveApplications.FindAsync(id);
            var pendingStatus = await _context.SystemCodeDetails
             .Include(x => x.SystemCode)
             .Where(y => y.Code == "AwaitingApproval" && y.SystemCode.Code == "LeaveApprovalStatus")
             .FirstOrDefaultAsync();
            if (leaveApplication == null)
            {
                return NotFound();
            }
            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(y => y.SystemCode.Code == "LeaveDuration"), "Id", "Description", leaveApplication.DurationId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", leaveApplication.EmployeeId);
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name", leaveApplication.LeaveTypeId);
            return View(leaveApplication);
        }

        // POST: LeaveApplications/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,LeaveApplication leaveApplication)
        {
            if (id != leaveApplication.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var pendingStatus = await _context.SystemCodeDetails.
                    Include(x => x.SystemCode).
                    Where(y => y.Code == "AwaitingApproval" && y.SystemCode.Code == "LeaveApprovalStatus").
                    FirstOrDefaultAsync();

                try
                {
                    leaveApplication.ModifiedOn = DateTime.Now;
                    leaveApplication.ModifiedById = "Macro Code";
                    leaveApplication.StatusId = pendingStatus.Id;
                    _context.Update(leaveApplication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LeaveApplicationExists(leaveApplication.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(y => y.SystemCode.Code == "LeaveDuration"), "Id", "Description", leaveApplication.DurationId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", leaveApplication.EmployeeId);
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name", leaveApplication.LeaveTypeId);
            return View(leaveApplication);
        }

        // GET: LeaveApplications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveApplication = await _context.LeaveApplications
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (leaveApplication == null)
            {
                return NotFound();
            }

            return View(leaveApplication);
        }

        // POST: LeaveApplications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leaveApplication = await _context.LeaveApplications.FindAsync(id);
            if (leaveApplication != null)
            {
                _context.LeaveApplications.Remove(leaveApplication);
            }
                
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LeaveApplicationExists(int id)
        {
            return _context.LeaveApplications.Any(e => e.Id == id);
        }

        // GET: LeaveApplications/ApproveLeave/5
        public async Task<IActionResult> ApproveLeave(int? id)
        {
            var leaveApplication = await _context.LeaveApplications
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (leaveApplication == null)
            {
                return NotFound();
            }
            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(y => y.SystemCode.Code == "LeaveDuration"), "Id", "Description", leaveApplication.DurationId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name");
            return View(leaveApplication); 
        }

        [HttpPost, ActionName("ApproveLeave")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveLeave(LeaveApplication leave)
        {
            try
            {
                var approvedstatus = await _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .Where(y => y.SystemCode.Code == "LeaveApprovalStatus" && y.Code == "Approved")
                    .FirstOrDefaultAsync();

                var adjustmenttype = await _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .Where(y => y.SystemCode.Code == "LeaveAdjustment" && y.Code == "Negative")
                    .FirstOrDefaultAsync();

                var leaveApplication = await _context.LeaveApplications
                    .Include(l => l.Duration)
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveType)
                    .Include(l => l.Status)
                    .FirstOrDefaultAsync(m => m.Id == leave.Id);

                if (leaveApplication == null)
                {
                    return NotFound();
                }

                var userid = User.GetUserId();

                leaveApplication.ApprovedOn = DateTime.Now;
                leaveApplication.ApprobeByIde = userid;
                leaveApplication.StatusId = approvedstatus.Id;
                leaveApplication.ApprovalNotes = leave.ApprovalNotes;

                _context.Update(leaveApplication);
                await _context.SaveChangesAsync(userid);

                var adjustment = new LeaveAdjustmentEntry
                {
                    EmployeeId = leaveApplication.EmployeeId,
                    NoOfDays = leaveApplication.NoOfDays,
                    LeaveStartDate = leaveApplication.StartDate,
                    LeaveEndDate = leaveApplication.EndDate,
                    AdjustmentDescription = "Leave Taken- Negative Adjustment",
                    LeavePeriodId = 1,
                    LeaveAdjustmentDate = DateTime.Now,
                    AdjustmentTypeId = adjustmenttype.Id
                };

                _context.Add(adjustment);
                await _context.SaveChangesAsync(userid);

                var employee = await _context.Employees.FindAsync(leaveApplication.EmployeeId);
                employee.LeaveOutstandingBalance = (employee.AllocatedLeaveDays - leaveApplication.NoOfDays);

                _context.Update(employee);
                await _context.SaveChangesAsync(userid);

                // ✅ FIX: set message BEFORE redirect
                TempData["Message"] = "Leave Application Approved Successfully";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Leave Application could not be approved: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: LeaveApplications/RejectLeave/5
        public async Task<IActionResult> RejectLeave(int? id)
        {
            var leaveApplication = await _context.LeaveApplications
                .Include(l => l.Duration)
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Include(l => l.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (leaveApplication == null)
            {
                return NotFound();
            }

            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(y => y.SystemCode.Code == "LeaveDuration"), "Id", "Description", leaveApplication.DurationId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name");
           return View(leaveApplication); 
        }

        [HttpPost, ActionName("RejectLeave")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectLeave(LeaveApplication leave)
        {
            try
            {
                var rejectstatus = await _context.SystemCodeDetails
                .Include(x => x.SystemCode)
                .Where(y => y.SystemCode.Code == "LeaveApprovalStatus" && y.Code == "Rejected")
                .FirstOrDefaultAsync();

                var leaveApplication = await _context.LeaveApplications
                    .Include(l => l.Duration)
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveType)
                    .Include(l => l.Status)
                    .FirstOrDefaultAsync(m => m.Id == leave.Id);

                if (leaveApplication == null)
                {
                    return NotFound();
                }
                var loggedinuser = User.GetUserId();
                leaveApplication.ApprovedOn = DateTime.Now;
                leaveApplication.ApprobeByIde = loggedinuser;
                leaveApplication.StatusId = rejectstatus.Id;
                leaveApplication.ApprovalNotes = leave.ApprovalNotes;
                _context.Update(leaveApplication);
                await _context.SaveChangesAsync(loggedinuser);
                TempData["Message"] = "Leave Application Rejected Successfully";


               
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                TempData["Error"] = "Leave Application could not be Rejected Successfully" + ex.Message;
                return RedirectToAction(nameof(Index));

            }
            ViewData["DurationId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(y => y.SystemCode.Code == "LeaveDuration"), "Id", "Description", leave.DurationId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName",leave.EmployeeId);
            ViewData["LeaveTypeId"] = new SelectList(_context.LeaveTpyes, "Id", "Name", leave.LeaveTypeId);
            return View(leave);

        }

       

    }
}
