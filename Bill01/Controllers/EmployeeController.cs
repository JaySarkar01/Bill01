using Microsoft.AspNetCore.Mvc;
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
            var employees = _context.Employees.ToList();

            return View(employees);
        }


        // =========================
        // Open Add Employee Page
        // =========================
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }


        // =========================
        // Save Employee
        // =========================
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);

                _context.SaveChanges();  //commit

                TempData["SuccessMessage"] =
                    "Employee added successfully!";

                return RedirectToAction("Index");
            }

            ViewBag.ErrorMessage =
                "Please enter valid employee details.";

            return View(employee);
        }
    }
}