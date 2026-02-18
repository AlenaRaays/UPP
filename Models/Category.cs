using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UPP.Models
{
    public class Category
    {
        [Key, Required] public int IdCategory { get; set; }
        [Required] public string? Name { get; set; }

        public ICollection<Recipe>? Recipes { get; set; }

        public Category() { }
        public Category(string name)
        {
            Name = name;
        }
    }
}
