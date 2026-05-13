using System.ComponentModel.DataAnnotations;

namespace Fiorella.ViewModels.Category
{
    public class CategoryUpdateVM
    {
        [Required]
        public string Name { get; set; }
    }
}
