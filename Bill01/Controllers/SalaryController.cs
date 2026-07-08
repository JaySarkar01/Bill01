using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bill01.Data;
using Bill01.Models;
using Bill01.Services;

namespace Bill01.Controllers
{
    public class SalaryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SalaryCalculationService _salaryService;

        public SalaryController(AppDbContext context, SalaryCalculationService salaryService)
        {
            _context = context;
            _salaryService = salaryService;
        }

        // =========================
        // Salary Setup
        // =========================

        [HttpGet]
        public IActionResult SalarySetup()
        {
            // Get all salary setups
            var salarySetups = _context.SalarySetups
                .OrderByDescending(s => s.CreatedDate)
                .ToList();

            // Create view model to render list and form
            ViewBag.SalarySetups = salarySetups;

            // Create a new empty setup for the form
            var newSetup = new SalarySetup();

            return View(newSetup);
        }

        [HttpPost]
        public IActionResult SalarySetup(SalarySetup salarySetup)
        {
            if (ModelState.IsValid)
            {
                // Validate that name is not empty
                if (string.IsNullOrWhiteSpace(salarySetup.Name))
                {
                    ModelState.AddModelError("Name", "Setup name is required.");
                    ViewBag.SalarySetups = _context.SalarySetups.OrderByDescending(s => s.CreatedDate).ToList();
                    return View(salarySetup);
                }

                // Check if name already exists
                var existingSetup = _context.SalarySetups.FirstOrDefault(s => s.Name == salarySetup.Name.Trim());
                if (existingSetup != null)
                {
                    ModelState.AddModelError("Name", "Setup with this name already exists.");
                    ViewBag.SalarySetups = _context.SalarySetups.OrderByDescending(s => s.CreatedDate).ToList();
                    return View(salarySetup);
                }

                salarySetup.CreatedDate = DateTime.Now;
                salarySetup.Name = salarySetup.Name.Trim();
                _context.SalarySetups.Add(salarySetup);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Salary setup created successfully!";
                return RedirectToAction("SalarySetup");
            }

            ViewBag.SalarySetups = _context.SalarySetups.OrderByDescending(s => s.CreatedDate).ToList();
            ViewBag.ErrorMessage = "Please enter valid salary setup values.";
            return View(salarySetup);
        }

        [HttpGet]
        public IActionResult EditSetup(int id)
        {
            var salarySetup = _context.SalarySetups.FirstOrDefault(s => s.Id == id);
            if (salarySetup == null)
            {
                return NotFound();
            }

            ViewBag.SalarySetups = _context.SalarySetups.Where(s => s.Id != id).OrderByDescending(s => s.CreatedDate).ToList();
            return View(salarySetup);
        }

        [HttpPost]
        public IActionResult EditSetup(int id, SalarySetup salarySetup)
        {
            var existingSetup = _context.SalarySetups.FirstOrDefault(s => s.Id == id);
            if (existingSetup == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Check if name already exists (excluding current record)
                var nameExists = _context.SalarySetups.FirstOrDefault(s => s.Name == salarySetup.Name.Trim() && s.Id != id);
                if (nameExists != null)
                {
                    ModelState.AddModelError("Name", "Setup with this name already exists.");
                    ViewBag.SalarySetups = _context.SalarySetups.Where(s => s.Id != id).ToList();
                    return View(salarySetup);
                }

                existingSetup.Name = salarySetup.Name.Trim();
                existingSetup.TravelAllowancePercentage = salarySetup.TravelAllowancePercentage;
                existingSetup.DearnessAllowancePercentage = salarySetup.DearnessAllowancePercentage;
                existingSetup.HouseRentAllowancePercentage = salarySetup.HouseRentAllowancePercentage;
                existingSetup.UpdatedDate = DateTime.Now;

                _context.SalarySetups.Update(existingSetup);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Salary setup updated successfully!";
                return RedirectToAction("SalarySetup");
            }

            ViewBag.SalarySetups = _context.SalarySetups.Where(s => s.Id != id).OrderByDescending(s => s.CreatedDate).ToList();
            return View(salarySetup);
        }

        [HttpPost]
        public IActionResult DeleteSetup(int id)
        {
            var salarySetup = _context.SalarySetups.FirstOrDefault(s => s.Id == id);
            if (salarySetup == null)
            {
                return NotFound();
            }

            // Check if this setup is being used in any salary slips
            var isInUse = _context.SalarySlips.Any(s => s.SalarySetupId == id);
            if (isInUse)
            {
                TempData["ErrorMessage"] = "Cannot delete this salary setup as it's being used in salary slips.";
                return RedirectToAction("SalarySetup");
            }

            _context.SalarySetups.Remove(salarySetup);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Salary setup deleted successfully!";
            return RedirectToAction("SalarySetup");
        }

        // =========================
        // Salary Generation
        // =========================

        [HttpGet]
        public IActionResult SalaryGeneration()
        {
            // Get all employees for dropdown
            var employees = _context.Employees.ToList();

            // Get all salary setups
            var salarySetups = _context.SalarySetups
                .OrderByDescending(s => s.CreatedDate)
                .ToList();

            // Get all salary slips (ordered by generated date descending - newest first)
            var salarySlips = _context.SalarySlips
                .Include(s => s.Employee)
                .Include(s => s.SalarySetup)
                .OrderByDescending(s => s.GeneratedDate)
                .ToList();

            ViewBag.Employees = employees;
            ViewBag.SalarySetups = salarySetups;
            ViewBag.SalarySlips = salarySlips;

            return View();
        }

        [HttpPost]
        public IActionResult GenerateSalarySlip(int employeeId, int salarySetupId, decimal basicSalary)
        {
            try
            {
                // Validate employee exists
                var employee = _context.Employees.FirstOrDefault(e => e.Id == employeeId);
                if (employee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction("SalaryGeneration");
                }

                // Get salary setup
                var salarySetup = _context.SalarySetups.FirstOrDefault(s => s.Id == salarySetupId);
                if (salarySetup == null)
                {
                    TempData["ErrorMessage"] = "Selected salary setup not found.";
                    return RedirectToAction("SalaryGeneration");
                }

                // Validate basic salary
                if (basicSalary <= 0)
                {
                    TempData["ErrorMessage"] = "Basic salary must be greater than 0.";
                    return RedirectToAction("SalaryGeneration");
                }

                // Calculate salary using service
                var salarySlip = _salaryService.CalculateSalary(employee, basicSalary, salarySetup);

                // Save salary slip to database
                _context.SalarySlips.Add(salarySlip);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Salary slip generated successfully!";
                TempData["GeneratedSlipId"] = salarySlip.Id;

                return RedirectToAction("SalaryGeneration");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error generating salary slip: {ex.Message}";
                return RedirectToAction("SalaryGeneration");
            }
        }

        // =========================
        // View Salary Slip Report
        // =========================

        [HttpGet]
        public IActionResult ViewReport(int id)
        {
            var salarySlip = _context.SalarySlips
                .Include(s => s.Employee)
                .Include(s => s.SalarySetup)
                .FirstOrDefault(s => s.Id == id);

            if (salarySlip == null)
            {
                return NotFound();
            }

            return View(salarySlip);
        }

        // =========================
        // Print Salary Slip
        // =========================

        [HttpGet]
        public IActionResult PrintSlip(int id)
        {
            var salarySlip = _context.SalarySlips
                .Include(s => s.Employee)
                .Include(s => s.SalarySetup)
                .FirstOrDefault(s => s.Id == id);

            if (salarySlip == null)
            {
                return NotFound();
            }

            return View(salarySlip);
        }
    }
}
