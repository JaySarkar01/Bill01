using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bill01.Data;
using Bill01.Models;

namespace Bill01.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // Employee List
        // =========================
        [HttpGet]
        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.SalarySetup)
                .ToList();

            return View(employees);
        }

        // =========================
        // Open Add Employee Page
        // =========================
        [HttpGet]
        public IActionResult AddEmployee()
        {
            ViewBag.SalarySetups = _context.SalarySetups.OrderBy(s => s.Name).ToList();
            return View(new Employee());
        }

        // =========================
        // Save Employee
        // =========================
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (employee.SalarySetupId == null)
            {
                ModelState.AddModelError("SalarySetupId", "Please select a salary setup.");
            }

            if (employee.BasicSalary <= 0)
            {
                ModelState.AddModelError("BasicSalary", "Basic salary must be greater than 0.");
            }

            if (ModelState.IsValid)
            {
                var salarySetupExists = _context.SalarySetups.Any(s => s.Id == employee.SalarySetupId);
                if (!salarySetupExists)
                {
                    ModelState.AddModelError("SalarySetupId", "Selected salary setup was not found.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Employee added successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.SalarySetups = _context.SalarySetups.OrderBy(s => s.Name).ToList();
            ViewBag.ErrorMessage = "Please enter valid employee details.";
            return View(employee);
        }

        // =========================
        // Edit Employee (GET)
        // =========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees
                .Include(e => e.SalarySetup)
                .FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }

            ViewBag.SalarySetups = _context.SalarySetups.OrderBy(s => s.Name).ToList();
            return View(employee);
        }

        // =========================
        // Edit Employee (POST)
        // =========================
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (employee.SalarySetupId == null)
            {
                ModelState.AddModelError("SalarySetupId", "Please select a salary setup.");
            }

            if (employee.BasicSalary <= 0)
            {
                ModelState.AddModelError("BasicSalary", "Basic salary must be greater than 0.");
            }

            if (ModelState.IsValid)
            {
                var salarySetupExists = _context.SalarySetups.Any(s => s.Id == employee.SalarySetupId);
                if (!salarySetupExists)
                {
                    ModelState.AddModelError("SalarySetupId", "Selected salary setup was not found.");
                }
            }

            if (ModelState.IsValid)
            {
                var existingEmployee = _context.Employees.Find(employee.Id);
                if (existingEmployee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction("Index");
                }

                existingEmployee.Name = employee.Name;
                existingEmployee.Email = employee.Email;
                existingEmployee.Phone = employee.Phone;
                existingEmployee.SalarySetupId = employee.SalarySetupId;
                existingEmployee.BasicSalary = employee.BasicSalary;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "Employee updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.SalarySetups = _context.SalarySetups.OrderBy(s => s.Name).ToList();
            ViewBag.ErrorMessage = "Please correct the errors and try again.";
            return View(employee);
        }

        // =========================
        // Delete Employee (GET - Confirmation)
        // =========================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees
                .Include(e => e.SalarySetup)
                .FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // =========================
        // Delete Employee (POST - Confirmed)
        // =========================
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }

            // Check if employee has any salary slips
            var hasSalarySlips = _context.SalarySlips.Any(s => s.EmployeeId == id);
            if (hasSalarySlips)
            {
                TempData["ErrorMessage"] = "Cannot delete this employee because they have associated salary slips. Please delete the salary slips first.";
                return RedirectToAction("Index");
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Employee deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
