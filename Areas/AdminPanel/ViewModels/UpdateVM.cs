using System.ComponentModel.DataAnnotations;

namespace Examin.Areas.AdminPanel.ViewModels
{
    public class UpdateVM
    {
        [Required, Range(0, 2000)]
        public decimal price { get; set; }
        public string? imageURL { get; set; }
        [Required, Range(0, 15)]
        public int review { get; set; }
        [Required, MaxLength(30)]
        public string title { get; set; }
        [Required, MaxLength(60)]
        public string description { get; set; }
        public IFormFile? imageFile { get; set; }
        public int id_ { get; set; }
    }
}
