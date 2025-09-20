using System.Collections.Generic;

namespace Cooking.Data
{
    public class Recipe
    {
        public int RecipeId { get; set; }  
        public string Name { get; set; }
        public string Description { get; set; }

        public List<Ingredient> Ingredients { get; set; }
    }
}
