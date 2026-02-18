using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UPP.Models
{
    public class CookingStep
    {
        [Key, Required] public int IdCookingTime { get; set; }
        [Required] public int IdRecipe { get; set; }
        [Required] public int StepNumber { get; set; }
        [Required] public int StepDescription { get; set; }

        public virtual Recipe? Recipe { get; set; }

        public CookingStep() { }
        public CookingStep(
            int recipeID, int stepnum, int stepdesc
            )
        {
            IdRecipe = recipeID;
            StepNumber = stepnum;
            StepDescription = stepdesc;
        }
    }
}
