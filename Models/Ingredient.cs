using System.ComponentModel.DataAnnotations;

namespace UPP.Models
{
    public class Ingredient
    {
        [Key] public int IdIngredient { get; set; }
        [Required] public string? IngredientName { get; set; }

        public ICollection<RecipeIngredient>? RecipeIngredients { get; set; }

        public Ingredient() { }
        public Ingredient(string ingredientname) 
        { 
            IngredientName = ingredientname;
        }
    }
}
