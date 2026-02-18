using System.ComponentModel.DataAnnotations;

namespace UPP.Models
{
    public class Tag
    {
        [Key, Required] public int IdTag { get; set; }
        [Required] public string? Name { get; set; }

        public ICollection<RecipeTag>? RecipeTags { get; set; }

        public Tag() { }
        public Tag(string name)
        {
            Name = name;
        }


    }
}
