using System.ComponentModel.DataAnnotations;

namespace UPP.Models
{
    public class RecipeTag
    {
        [Key] public int IdRecipeTag { get; set; }
        [Required] public int IdRecipe { get; set; }
        [Required] public int IdTag { get; set; }

        public virtual Recipe? Recipe { get; set; }
        public virtual Tag? Tag { get; set; }


        public RecipeTag() { }
        public RecipeTag(int recipeID, int tagID) 
        { 
            IdRecipe = recipeID;
            IdTag = tagID;
        }

    }
}
