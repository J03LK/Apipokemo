using APIPokemon.Models;
using System.Text.Json;

namespace APIPokemon.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;
        private const int PageSize = 20; // Pokémon por página

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        public async Task<PokemonListViewModel> GetPokemonsAsync(int page = 1)
        {
            try
            {
                var offset = (page - 1) * PageSize;
                var response = await _httpClient.GetAsync($"pokemon?limit={PageSize}&offset={offset}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<PokemonApiResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var pokemons = apiResponse.Results.Select(p => new Pokemon
                    {
                        Name = p.Name,
                        Url = p.Url,
                        Id = ExtractIdFromUrl(p.Url)
                    }).ToList();

                    // Calculamos el total de páginas basado en el count total
                    var totalPages = (int)Math.Ceiling((double)apiResponse.Count / PageSize);

                    return new PokemonListViewModel
                    {
                        Pokemons = pokemons,
                        CurrentPage = page,
                        TotalPages = totalPages
                    };
                }
            }
            catch (Exception ex)
            {
                // Log del error - en producción usarías un logger real
                Console.WriteLine($"Error fetching Pokemon: {ex.Message}");
            }

            return new PokemonListViewModel
            {
                Pokemons = new List<Pokemon>(),
                CurrentPage = 1,
                TotalPages = 1
            };
        }

        private int ExtractIdFromUrl(string url)
        {
            // Extraer ID de la URL: https://pokeapi.co/api/v2/pokemon/1/
            var segments = url.TrimEnd('/').Split('/');
            return int.Parse(segments.Last());
        }
    }
}