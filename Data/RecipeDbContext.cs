using Microsoft.EntityFrameworkCore;

namespace Cooking.Data
{
    public class RecipeDbContext : DbContext
    {
   
        public RecipeDbContext(DbContextOptions<RecipeDbContext> options)
            : base(options) { }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=recipes.db");
            }
        }
    }
}
