using AutoMapper;
using EmployeeManagement.Services;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;
using EmployeeManagementApp.ViewModels;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace EmployeeManagementApp.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IExtensionService _extensionservice;

        public EmployeesController(IMapper mapper, IConfiguration configuration, IExtensionService extensionService, ApplicationDbContext context)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
            _extensionservice = extensionService;
        }

        // GET: Employees
        public async Task<IActionResult> Index(EmployeeViewModel employees)
        {
            Expression<Func<Employee, bool>> filter = x => x.Id > 0;
            Expression<Func<Employee, bool>> filters;


            //load employee data with status
           


            if (!string.IsNullOrEmpty(employees.FullName?.Trim()))
            {
                filters = x => x.FullName.Contains(employees.FullName);
                filter = filter.And(filters);

            }
            if (employees.PhoneNumber > 0)
            {
                filters = x => x.PhoneNumber == employees.PhoneNumber;
                filter = filter.And(filters);

            }
            if (!string.IsNullOrEmpty(employees.EmailAddress))
            {
                filters = x => x.EmailAddress == employees.EmailAddress;
                filter = filter.And(filters);


            }
            if (!string.IsNullOrEmpty(employees.EmpNo))
            {
                filters = x => x.EmpNo == employees.EmpNo;
                filter = filter.And(filters);

            }
            ViewData["CountryId"] = new SelectList(_context.Countries, "Id", "Name");
            ViewData["BankId"] = new SelectList(_context.Banks, "Id", "Name");
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode)
            .Where(x => x.SystemCode.Code == "Gender"), "Id", "Description");


            employees.Employees = await _context.Employees
                .Include(x => x.Status)
                .Include(x => x.Bank)
              .Where(filter).OrderBy(x=>x.Id).ToListAsync();//Assign to ViewModel

            return View(employees); 
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
             .Include(x => x.Status)
             .Include(x => x.Country)
             .Include(x => x.Department)
             .Include(x => x.Destination)
             .Include(x => x.Gender)
             .Include(x => x.EmploymentTerms)
             .Include(x => x.Bank)
             .Include(x => x.Disability)
             .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }



        // GET: Employees/Create
        public IActionResult Create()
        {
           
            ViewData["BankId"] = new SelectList(_context.Banks, "Id", "Name");
            ViewData["EmploymentTermsId"] = new SelectList(_context.SystemCodeDetails.Include(x=>x.SystemCode).Where(x=>x.SystemCode.Code == "EmploymentTerms"), "Id", "Description");
            ViewData["DisabilityId"] = new SelectList(_context.SystemCodeDetails.Include(x=>x.SystemCode).Where(x=>x.SystemCode.Code == "DisabilityTypes"), "Id", "Description");
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x=>x.SystemCode).Where(x=>x.SystemCode.Code == "Gender"), "Id", "Description");
            ViewData["CountryId"] = new SelectList(_context.Countries, "Id", "Name");
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "Name");
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
           
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel newemployee, IFormFile employeephoto)
        {
            try {
                var employee = new Employee();
                _mapper.Map(newemployee, employee);
                employee.EmpNo = await _extensionservice.GenerateEmployeeNumber();

                employee.AllocatedLeaveDays = 0;
                employee.LeaveOutstandingBalance = 0;

                if (employeephoto != null && employeephoto.Length > 0)
                {
                    var fileName = "EmployeePhoto_" + DateTime.Now.ToString("yyyymmddhhmmss") + "_" + employeephoto.FileName;

                    var path = _configuration["FileSettings:UploadFolder"]!;
                    var filepath = Path.Combine(path, fileName);
                    var stream = new FileStream(filepath, FileMode.Create);
                    await employeephoto.CopyToAsync(stream);
                    employee.Photo = fileName;
                }

                var statusId = await _context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "EmployeesStatus" && x.Code == "Active").FirstOrDefaultAsync();
                var userid = User.GetUserId();
                employee.CreatedById = userid;
                employee.CreatedOn = DateTime.Now;
                employee.StatusId = statusId?.Id;

                _context.Add(employee);
                await _context.SaveChangesAsync(userid);

                TempData["Message"] = "Employee Created Successfully";
                return RedirectToAction(nameof(Index));


                ViewData["DisabilityId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "DisabilityTypes"), "Id", "Description", employee.DisabilityId);
                ViewData["BankId"] = new SelectList(_context.Banks, "Id", "Name", employee.BankId);
                ViewData["EmploymentTermsId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "EmploymentTerms"), "Id", "Description", employee.EmploymentTermsId);
                ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender"), "Id", "Description", employee.GenderId);
                ViewData["CountryId"] = new SelectList(_context.Countries, "Id", "Name", employee.CountryId);
                ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "Name", employee.DestinationId);
                ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
                return View(employee);
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Employee Could not be Created Successfully-" + ex.Message;
                return View(newemployee);

            }
            
            
            
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var newemployee = new EmployeeViewModel();
            _mapper.Map(employee, newemployee);

            ViewData["DisabilityId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "DisabilityTypes"), "Id", "Description");
            ViewData["BankId"] = new SelectList(_context.Banks, "Id", "Name");
            ViewData["EmploymentTermsId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "EmploymentTerms"), "Id", "Description");
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender"), "Id", "Description");
            ViewData["CountryId"] = new SelectList(_context.Countries, "Id", "Name");
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "Name");
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
            return View(newemployee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeViewModel newemployee)
        {
            
            
            if (id != newemployee.Id)
            {
                return NotFound();
            }
            var employee = new Employee();
            _mapper.Map(newemployee, employee);

           

            var userId = User.GetUserId();

            employee.ModifiedById = userId;
            employee.ModifiedOn = DateTime.Now;

            try
            {
                employee.ModifiedById = userId;
                employee.ModifiedOn = DateTime.Now;
                _context.Update(employee);
                await _context.SaveChangesAsync(userId);
                TempData["Message"] = "Employee Details Updated Successfully";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
                TempData["Error"] = "Employee Details could not be Updated Successfully";
            }

            return RedirectToAction(nameof(Index));

            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender"), "Id", "Description", employee.GenderId);
            ViewData["CountryId"] = new SelectList(_context.Countries, "Id", "Name", employee.CountryId);
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "Name", employee.DestinationId);
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            ViewData["BankId"] = new SelectList(_context.Banks, "Id", "Name", employee.BankId);
            ViewData["EmploymentTermsId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "EmploymentTerms"), "Id", "Description", employee.EmploymentTermsId);
            ViewData["DisabilityId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "DisabilityTypes"), "Id", "Description", employee.DisabilityId);

            return View(employee);
        }



        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _context.SaveChangesAsync(userid);
            return RedirectToAction(nameof(Index));
        }

        // GET: Employees/EmployeeDocuments/5
        public async Task<IActionResult> EmployeeDocuments(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Initialize the ViewModel
            var vm = new EmployeeViewModel();
            vm.Id = id.Value;

            // Fetch the documents for this specific employee
            vm.EmployeeDocuments = await _context.EmployeeDocuments
                .Include(x => x.DocumentType)
                .Include(x => x.CreatedBy)
                .Include(x => x.Employee)
                .Where(m => m.EmployeeId == id)
                .ToListAsync();

            if (vm.EmployeeDocuments == null)
            {
                return NotFound();
            }

            return View(vm);
        }


        // GET: AddEmployeeDocument/Create
        [HttpGet]
        public async Task<IActionResult> AddEmployeeDocument(int id)
        {
            var employee = await _context.Employees.Where(x=>x.Id == id)
                .FirstOrDefaultAsync();
            if (id == null)
            {
                return NotFound();
            }

            var vm = new EmployeeViewModel();
            vm.Id = employee.Id; 
            vm.EmpNo = employee.EmpNo;

            ViewData["DocumentTypeId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "EmployeeDocumentsTypes"), "Id", "Description");
            

            return View(vm);
        }

        // POST: SubmitEmployeeDocument/Create
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitEmployeeDocument(EmployeeViewModel vm, IFormFile employeeattachment)
        {
            try
            {
                

                if (employeeattachment != null && employeeattachment.Length > 0)
                {
                    var fileName = "EmployeeAttachment_" + DateTime.Now.ToString("yyyymmddhhmmss") + "_" + vm.DocumentName + "_" + employeeattachment.FileName;

                    var path = _configuration["FileSettings:UploadFolder"]!;
                    var filepath = Path.Combine(path, fileName);
                    var stream = new FileStream(filepath, FileMode.Create);
                    await employeeattachment.CopyToAsync(stream);
                    vm.DocumentName = fileName;
                }

                var empdocument = new EmployeeDocument
                {
                    DocumentName = vm.DocumentName,
                    DocumentTypeId = vm.DocumentTypeId, // FIXED
                    EmployeeId = vm.Id,                 // FIXED
                    FileExtension = Path.GetExtension(vm.DocumentName),
                    FileSize = employeeattachment.Length,
                    FileType = employeeattachment.ContentType,
                    FilePath = Path.Combine(_configuration["FileSettings:UploadFolder"]!, vm.DocumentName),
                    UploadDate = DateTime.Now,
                    ExpiryDate = vm.ExpiryDate,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.Now
                };
                var userid = User.GetUserId();
               
                _context.Add(empdocument);
                await _context.SaveChangesAsync(userid);

                TempData["Message"] = "Employee Document Attached Successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Employee Document Could not be Created Successfully-" + ex.Message;
                return RedirectToAction(nameof(Index));

            }



        }
        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
