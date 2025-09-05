using APIPokemon.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIPokemon.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokemonService _pokemonService;

        public PokemonController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            if (page < 1) page = 1;

            var viewModel = await _pokemonService.GetPokemonsAsync(page);
            return View(viewModel);
        }
    }
}