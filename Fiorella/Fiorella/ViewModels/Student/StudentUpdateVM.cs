using System.ComponentModel.DataAnnotations;

namespace Fiorella.ViewModels.Student
{
    public class StudentUpdateVM
    {
        
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(15)]
        public string Name { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(15)]
        public string Surname { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public decimal Grade { get; set; }
        [Required]
        public string Group { get; set; }
        [Required]
        public string Faculty { get; set; }
        [Required]
        public string Phone { get; set; }
    }
}
