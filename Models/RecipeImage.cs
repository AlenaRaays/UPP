using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UPP.Models
{
    public class RecipeImage
    {
        [Key, Required] public int IdRecipeImage { get; set; }
        [Required] public int IdRecipe { get; set; }
        [Required] public string? ImagePath { get; set; }

        public virtual Recipe? Recipe { get; set; }

        public RecipeImage() { }
        public RecipeImage(int recipeID, string imagepath) 
        { 
            IdRecipe = recipeID;
            ImagePath = imagepath;
        }

    }
}
