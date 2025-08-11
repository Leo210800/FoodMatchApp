using Microsoft.Maui.Controls;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq; // Importar el espacio de nombres de Newtonsoft.Json

namespace FoodMatchApp
{
    public partial class MainPage : ContentPage
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ApiKey = "d5d5b18a491240f28dc2a237aa8c094c"; // Tu clave de API
        private const string ApiBaseUrl = "https://api.spoonacular.com/recipes/random";

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNavigateToRecipeDetailsClicked(object sender, EventArgs e)
        {
            var recipe = await GetRandomRecipeAsync();
            if (recipe != null)
            {
                await Navigation.PushAsync(new RecipeDetailsPage(recipe));
            }
        }

        private async Task<Recipe> GetRandomRecipeAsync()
        {
            try
            {
                var url = $"{ApiBaseUrl}?apiKey={ApiKey}";
                var response = await _httpClient.GetStringAsync(url);
                var data = JObject.Parse(response); // Usa JObject para procesar la respuesta

                // Extraer información relevante de la receta
                var recipeObject = data["recipes"]?[0];
                if (recipeObject != null)
                {
                    return new Recipe
                    {
                        Title = recipeObject["title"]?.ToString(),
                        ImageUrl = recipeObject["image"]?.ToString(),
                        // Añadir más campos según sea necesario
                    };
                }
            }
            catch (Exception ex)
            {
                // Manejar errores
                Console.WriteLine(ex.Message);
            }

            return null;
        }
    }

    public class Recipe
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        // Añadir más campos según sea necesario
    }
}
