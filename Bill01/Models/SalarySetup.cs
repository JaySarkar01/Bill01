using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bill01.Models
{
    public class SalarySetup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Setup name must not exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0, 100, ErrorMessage = "TA percentage must be between 0 and 100")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TravelAllowancePercentage { get; set; } // TA %

        [Required]
        [Range(0, 100, ErrorMessage = "DA percentage must be between 0 and 100")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DearnessAllowancePercentage { get; set; } // DA %

        [Required]
        [Range(0, 100, ErrorMessage = "HRA percentage must be between 0 and 100")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal HouseRentAllowancePercentage { get; set; } // HRA %

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        public virtual ICollection<SalarySlip>? SalarySlips { get; set; }
    }
}
