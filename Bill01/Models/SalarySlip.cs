using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bill01.Models
{
    public class SalarySlip
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public int SalarySetupId { get; set; }

        [ForeignKey("SalarySetupId")]
        public virtual SalarySetup? SalarySetup { get; set; }

        // Basic Information
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasicSalary { get; set; }

        // Salary Component Percentages (as used at the time of generation)
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TravelAllowancePercentage { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DearnessAllowancePercentage { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal HouseRentAllowancePercentage { get; set; }

        // Calculated Amounts
        [Column(TypeName = "decimal(18,2)")]
        public decimal TravelAllowanceAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DearnessAllowanceAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HouseRentAllowanceAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAllowances { get; set; }

        // Final Salary
        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossSalary { get; set; }

        // Generation Date and Time
        public DateTime GeneratedDate { get; set; }

        public string? GenerationDay { get; set; } 
        public string? GenerationTime { get; set; } 

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
