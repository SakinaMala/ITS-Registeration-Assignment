using System.ComponentModel.DataAnnotations;

namespace ITSRegistrationSystem.Models
{
    public class UserRegistration
    {
        public int ID { get; set; }
//Check for 8 characters only 
        [Required]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "ITS ID must be exactly 8 digits.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "ITS ID must contain only digits.")]
        public string ITSID { get; set; }

        [Required]
        [StringLength(75)]
        public string Name { get; set; }
//Chech for valid age
        [Required]
        [Range(0, 100, ErrorMessage = "Age must be between 0 and 100.")]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }
//Check To get the valid country code
        [Required]
        [RegularExpression(@"^\+\d{10,15}$", ErrorMessage = "Mobile number must include international code e.g. +919800000010.")]
        public string Mobile { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [Required]
        public string MaritalStatus { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }
    }
}
