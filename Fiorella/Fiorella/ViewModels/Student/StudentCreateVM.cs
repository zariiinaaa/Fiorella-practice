using System.ComponentModel.DataAnnotations;

namespace Fiorella.ViewModels.Student
{
    public class StudentCreateVM
    {
        [Required(ErrorMessage ="Ad bos qoyula bilmez!")]
        [MaxLength(20, ErrorMessage ="Adin uzunlugu maximum 20 ola biler")]
        [MinLength(3)]
        public string Name { get; set; }
        [Required]
        [MaxLength(25)]
        public string Surname { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MaxLength(25)]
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
