using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagement.Services;

namespace EmployeeManagementApp.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Clients
        public async Task<IActionResult> Index()
        {
            var data = _context.Clients
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.Status);

            return View(await data.ToListAsync());
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (client == null) return NotFound();

            return View(client);
        }

        // ================= CREATE =================

        // GET: Clients/Create
        public IActionResult Create()
        {
            LoadStatusDropdown();
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            try
            {
                var status = await _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .FirstOrDefaultAsync(x =>
                        x.SystemCode.Code == "CLIENTSTATUS" &&
                        x.Code == "Active");

                if (status == null)
                    throw new Exception("Active status not found");

                var userId = User.GetUserId();

                client.StatusId = status.Id;
                client.CreatedOn = DateTime.UtcNow;
                client.CreatedById = userId;

                _context.Add(client);
                await _context.SaveChangesAsync(userId);

                TempData["Message"] = "Client Details Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Client could not be created - " + ex.Message;
                LoadStatusDropdown();
                return View(client);
            }
        }

        // ================= EDIT =================

        // GET: Clients/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();

            LoadStatusDropdown(client.StatusId);
            return View(client);
        }

        // POST: Clients/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Client client)
        {
            try
            {
                var existingClient = await _context.Clients.FindAsync(client.Id);

                if (existingClient == null)
                    throw new Exception("Client not found");

                ModelState.Remove("CreatedById");
                ModelState.Remove("CreatedOn");
                ModelState.Remove("ModifiedById");
                ModelState.Remove("ModifiedOn");

                ModelState.Remove("CreatedBy");
                ModelState.Remove("ModifiedBy");
                ModelState.Remove("Status");

                if (ModelState.IsValid)
                {
                    existingClient.Code = client.Code;
                    existingClient.Name = client.Name;
                    existingClient.Address = client.Address;
                    existingClient.PhoneNumber = client.PhoneNumber;
                    existingClient.Email = client.Email;
                    existingClient.StatusId = client.StatusId;

                    var userId = User.GetUserId();

                    existingClient.ModifiedOn = DateTime.UtcNow;
                    existingClient.ModifiedById = userId;

                    await _context.SaveChangesAsync(userId);

                    TempData["Message"] = "Client Details Updated Successfully";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Invalid data. Please check again.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Client could not be updated - " + ex.Message;
            }

            LoadStatusDropdown(client.StatusId);
            return View(client);
        }

        // ================= DELETE =================

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (client == null) return NotFound();

            return View(client);
        }

        // POST: Clients/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client != null)
                _context.Clients.Remove(client);

            await _context.SaveChangesAsync();
            TempData["Message"] = "Client deleted successfully";

            return RedirectToAction(nameof(Index));
        }

        // ================= HELPERS =================

        private void LoadStatusDropdown(int? selectedId = null)
        {
            ViewBag.StatusList = new SelectList(
                _context.SystemCodeDetails
                    .Include(x => x.SystemCode)
                    .Where(x => x.SystemCode.Code == "CLIENTSTATUS"),
                "Id",
                "Code",
                selectedId
            );
        }

        private bool ClientExists(int id)
        {
            return _context.Clients.Any(e => e.Id == id);
        }
    }
}