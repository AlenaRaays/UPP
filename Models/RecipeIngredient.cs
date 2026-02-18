using System.ComponentModel.DataAnnotations;

namespace UPP.Models
{
    public class RecipeIngredient
    {
        [Key] public int IdRecipeIngredient { get; set; }
        [Required] public int IdRecipe { get; set; }
        [Required] public int IdIngredient { get; set; }
        [Required] public int Quantity { get; set; }

        public virtual Recipe? Recipe { get; set; }
        public virtual Ingredient? Ingredient { get; set; }


        public RecipeIngredient() { }
        public RecipeIngredient(int recipeID, int ingredID, int quantity) 
        { 
            IdRecipe = recipeID;
            IdIngredient = ingredID;
            Quantity = quantity;
        }
    }
}
