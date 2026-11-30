using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student ID is required.")]
        [StringLength(20)]
        public string StudentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [StringLength(60)]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        public string DateOfBirth { get; set; } = string.Empty;
    }
}
