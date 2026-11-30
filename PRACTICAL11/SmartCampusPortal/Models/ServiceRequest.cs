using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "Other";

        [Required]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your name is required.")]
        [StringLength(80)]
        [Display(Name = "Your name")]
        public string RequesterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campus email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "Campus email")]
        public string RequesterEmail { get; set; } = string.Empty;

        public string Status { get; set; } = "Submitted";
        public string CreatedAt { get; set; } = string.Empty;
    }
}
