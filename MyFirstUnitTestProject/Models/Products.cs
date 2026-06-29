using System.ComponentModel.DataAnnotations;

namespace MyFirstUnitTestProject.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }

        public string? ProductName { get; set; }

        public string? ProductDescription { get; set; }
    }
}
