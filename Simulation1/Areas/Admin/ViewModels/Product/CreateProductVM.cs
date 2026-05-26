using System.ComponentModel.DataAnnotations;

namespace Simulation1.Areas.Admin.ViewModels.Product
{
    public record CreateProductVM
    {
        [Required(ErrorMessage = "Ad teleb olunur")]
        [StringLength(40, ErrorMessage = "40 simvoldan cox ola bilmez")]
        [MinLength(2, ErrorMessage = "2 smvoldan az ola bilmez")]
        public string Name { get; set; }


        [Required(ErrorMessage = "GameId teleb olunur")]
        [StringLength(20, ErrorMessage = "GameId 20 simvoldan cox ola bilmez")]
        [MinLength(3, ErrorMessage = "GameId 3 simvoldan az ola bilmez")]
        public string GameId { get; set; }


        [Required(ErrorMessage = "qiymet teleb olunur")]
        [Range(0, 1000, ErrorMessage = "duzgun qiymet daxil edin")]
        public decimal Price { get; set; }


        [Required(ErrorMessage = "Description teleb olunur")]
        [StringLength(500, ErrorMessage = "Description 500 simvoldan cox ola bilmez")]
        [MinLength(10, ErrorMessage = "Description 10 simvoldan az ola bilmez")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Ad teleb olunur")]
        public int CategoryId { get; set; }


        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
