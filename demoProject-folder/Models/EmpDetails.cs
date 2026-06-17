using System.ComponentModel.DataAnnotations;

namespace demoProject_folder.Models
{
    public class EmpDetails
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter valid email")]
        public string Emails { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile is required")]
        [MinLength(10, ErrorMessage = "Mobile must be at least 10 digits")]
        [MaxLength(15, ErrorMessage = "Mobile cannot exceed 15 digits")]
        public string Mobile { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid city")]
        public int CityId { get; set; }
    }
}