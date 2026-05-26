using System.ComponentModel.DataAnnotations;

namespace Simulation1.Areas.Admin.ViewModels.Product
{
    public record UpdateProductVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad teleb olunur")]
        [StringLength(30, ErrorMessage = "30 simvoldan cox ola bilmez")]
        [MinLength(3, ErrorMessage = "3 simvoldan az ola bilmez")]
        public string Name { get; set; }


        [Required(ErrorMessage = "qiymet teleb olunur")]
        [Range(0, 1000, ErrorMessage = "duzgun daxil edin")]
        public decimal Price { get; set; }


        [Required(ErrorMessage = "Description lazimdir")]
        [StringLength(300, ErrorMessage = "Description  300 simvoldan chox ola bilmez")]
        [MinLength(10, ErrorMessage = "Description  10 simvoldan az ola bilmez")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Ad qeyd etmek lazimdir")]
        public int CategoryId { get; set; }


        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
