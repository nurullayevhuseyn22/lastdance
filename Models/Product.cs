using System.ComponentModel.DataAnnotations;

namespace Examin.Models
{
    public class Product:BaseModel
    {
        [Required,Range(0,2000)]
        public decimal Price { get; set; }
        public string ImageURL { get; set; }
        [Required,Range(0,15)]
        public int Review {  get; set; }
        [Required,MaxLength(20)]
        public string Title { get; set; }
        [Required,MaxLength(60)]
        public string Description { get; set; }

    }
}
