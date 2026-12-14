using System.ComponentModel.DataAnnotations;

namespace LabVault.Models
{
    public class EquipmentItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Equipment name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serial number is required.")]
        [StringLength(40)]
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Quantity must be between 0 and 1000.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Condition is required.")]
        [StringLength(30)]
        public string Condition { get; set; } = "Good";

        [Display(Name = "Available for Use")]
        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
