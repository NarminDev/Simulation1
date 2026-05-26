using System.ComponentModel.DataAnnotations;

namespace Simulation1.Areas.Admin.ViewModels.Category
{
    public record UpdateCategoryVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Ad teleb olunur")]
        [StringLength(40, ErrorMessage = "Ad 40 simvoldan çox ola bilməz")]
        [MinLength(4, ErrorMessage = "Ad 4 simvoldan az ola bilməz")]
        public string Name { get; set; }
    }
}
