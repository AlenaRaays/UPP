using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UPP.Models
{
    public class Recipe
    {
        [Key, Required] public int IdRecipe { get; set; }

        [Required] public string? Name { get; set; }
        [Required] public string? Description { get; set; }
        [Required] public int IdCategory { get; set; }
        [Required] public int AuthorID { get; set; }
        [Required] public int CookingTime { get; set; }
        [Required] public string? Image {  get; set; }

        public virtual Category? Catigory { get; set; }
        public virtual Author? Author { get; set; }

        public ICollection<CookingStep>? CookingSteps { get; set; }
        public ICollection<RecipeImage>? RecipeImages { get; set; }
        public ICollection<RecipeTag>? RecipeTags { get; set; }
        public ICollection<RecipeIngredient>? RecipeIngredients { get; set; }


        public Recipe() { }
        public Recipe(
            string name, string descrip, int categoryID, 
            int authorID, int cookingtime, string image
            )
        {
            Name = name;
            Description = descrip;
            IdCategory = categoryID;
            AuthorID = authorID;
            CookingTime = cookingtime;
            Image = image;
        }
    }
}
