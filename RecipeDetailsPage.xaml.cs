using Microsoft.Maui.Controls;

namespace FoodMatchApp
{
    public partial class RecipeDetailsPage : ContentPage
    {
        public RecipeDetailsPage(Recipe recipe)
        {
            InitializeComponent();

            // Actualizar la UI con los detalles de la receta
            recipeTitle.Text = recipe.Title;
            if (!string.IsNullOrEmpty(recipe.ImageUrl))
            {
                recipeImage.Source = recipe.ImageUrl;
            }

            // Puedes añadir más lógica para mostrar otros detalles de la receta
        }
    }
}
