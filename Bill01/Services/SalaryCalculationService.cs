using Bill01.Models;

namespace Bill01.Services
{
    public class SalaryCalculationService
    {
        /// <summary>
        /// Calculates salary components based on the employee's assigned salary setup and stored basic salary
        /// </summary>
        public SalarySlip CalculateSalary(Employee employee)
        {
            if (employee.SalarySetup == null)
            {
                throw new InvalidOperationException("Employee salary setup is not configured.");
            }

            if (employee.BasicSalary <= 0)
            {
                throw new InvalidOperationException("Employee basic salary must be greater than 0.");
            }

            var salarySetup = employee.SalarySetup;
            decimal basicSalary = employee.BasicSalary;

            // Calculate individual allowances
            decimal taAmount = basicSalary * salarySetup.TravelAllowancePercentage / 100;
            decimal daAmount = basicSalary * salarySetup.DearnessAllowancePercentage / 100;
            decimal hraAmount = basicSalary * salarySetup.HouseRentAllowancePercentage / 100;

            decimal totalAllowances = taAmount + daAmount + hraAmount;
            decimal grossSalary = basicSalary + totalAllowances;

            // Get current date/time information
            DateTime now = DateTime.Now;
            string dayOfWeek = now.ToString("dddd"); // e.g., "Sunday"
            string time = now.ToString("hh:mm tt"); // e.g., "05:30 PM"

            // Create salary slip object
            var salarySlip = new SalarySlip
            {
                EmployeeId = employee.Id,
                Employee = employee,
                SalarySetupId = salarySetup.Id,
                SalarySetup = salarySetup,
                BasicSalary = basicSalary,
                TravelAllowancePercentage = salarySetup.TravelAllowancePercentage,
                DearnessAllowancePercentage = salarySetup.DearnessAllowancePercentage,
                HouseRentAllowancePercentage = salarySetup.HouseRentAllowancePercentage,
                TravelAllowanceAmount = taAmount,
                DearnessAllowanceAmount = daAmount,
                HouseRentAllowanceAmount = hraAmount,
                TotalAllowances = totalAllowances,
                GrossSalary = grossSalary,
                GeneratedDate = now,
                GenerationDay = dayOfWeek,
                GenerationTime = time,
                CreatedDate = now
            };

            return salarySlip;
        }

        /// <summary>
        /// Formats the date in a readable format (e.g., "05 July 2026")
        /// </summary>
        public string FormatDate(DateTime date)
        {
            return date.ToString("dd MMMM yyyy");
        }

        /// <summary>
        /// Formats the time in a readable format (e.g., "05:30 PM")
        /// </summary>
        public string FormatTime(DateTime date)
        {
            return date.ToString("hh:mm tt");
        }

        /// <summary>
        /// Rounds decimal to 2 decimal places for currency display
        /// </summary>
        public decimal RoundAmount(decimal amount)
        {
            return Math.Round(amount, 2);
        }
    }
}
