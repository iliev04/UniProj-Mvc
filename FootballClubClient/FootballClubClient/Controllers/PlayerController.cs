using FootballClubClient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FootballClubClient.Controllers
{
    public class PlayerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PlayerController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpClient GetClientWithToken()
        {
            var client = _httpClientFactory.CreateClient("API");
            var token = _httpContextAccessor.HttpContext?.Session.GetString("token");

            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        public async Task<IActionResult> Index(string? name, string? position, int page = 1, int pageSize = 5)
        {
            var client = GetClientWithToken();
            var query = $"api/player/search?page={page}&pageSize={pageSize}";

            if (!string.IsNullOrEmpty(name))
                query += $"&name={name}";

            if (!string.IsNullOrEmpty(position))
                query += $"&position={position}";

            var response = await client.GetAsync(query);

            if (!response.IsSuccessStatusCode)
                return Content($"Грешка при извличане на играчи: {response.StatusCode}");

            var result = await response.Content.ReadFromJsonAsync<SearchResult<PlayerViewModel>>();

            var teamsResponse = await client.GetAsync("api/team");
            if (teamsResponse.IsSuccessStatusCode)
            {
                var teams = await teamsResponse.Content.ReadFromJsonAsync<List<TeamViewModel>>();
                ViewBag.Teams = teams;
            }
            else
            {
                ViewBag.Teams = new List<TeamViewModel>();
            }

            ViewBag.CurrentPage = result?.Page ?? 1;
            ViewBag.TotalPages = result?.TotalPages ?? 1;
            ViewBag.NameFilter = name;
            ViewBag.PositionFilter = position;

            return View(result?.Data ?? new List<PlayerViewModel>());
        }

        // GET: Player/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = GetClientWithToken();

            var response = await client.GetAsync($"api/player/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var player = await response.Content.ReadFromJsonAsync<PlayerViewModel>();

            var teamResponse = await client.GetAsync("api/team");
            if (teamResponse.IsSuccessStatusCode)
            {
                var teams = await teamResponse.Content.ReadFromJsonAsync<List<TeamViewModel>>();
                ViewBag.Teams = teams;
            }
            else
            {
                ViewBag.Teams = new List<TeamViewModel>();
            }

            return View(player);
        }

        // GET: Player/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Teams = await LoadTeams();
            return View();
        }

        // POST: Player/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePlayerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teams = await LoadTeams();
                return View(model);
            }

            var client = GetClientWithToken();
            var response = await client.PostAsJsonAsync("api/player", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Грешка при създаване на играча.");
            ViewBag.Teams = await LoadTeams();
            return View(model);
        }

        // GET: Player/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/player/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var player = await response.Content.ReadFromJsonAsync<PlayerViewModel>();

            var updateModel = new UpdatePlayerViewModel
            {
                Id = player.Id,
                FirstName = player.FirstName,
                LastName = player.LastName,
                BirthDate = player.BirthDate,
                Position = player.Position,
                JerseyNumber = player.JerseyNumber,
                MarketValue = player.MarketValue,
                TeamId = player.TeamId
            };

            ViewBag.Teams = await LoadTeams();
            return View(updateModel);
        }

        // POST: Player/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlayerViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Teams = await LoadTeams();
                return View(model);
            }

            var client = GetClientWithToken();
            var response = await client.PutAsJsonAsync($"api/player/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Неуспешна редакция.");
            ViewBag.Teams = await LoadTeams();
            return View(model);
        }

        // GET: Player/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/player/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var player = await response.Content.ReadFromJsonAsync<PlayerViewModel>();

            var teamResponse = await client.GetAsync("api/team");
            if (teamResponse.IsSuccessStatusCode)
            {
                var teams = await teamResponse.Content.ReadFromJsonAsync<List<TeamViewModel>>();
                ViewBag.Teams = teams;
            }
            else
            {
                ViewBag.Teams = new List<TeamViewModel>();
            }
            return View(player);
        }

        // POST: Player/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClientWithToken();
            var response = await client.DeleteAsync($"api/player/{id}");

            return RedirectToAction(nameof(Index));
        }

        // Helper method to load teams for dropdowns
        private async Task<List<TeamViewModel>> LoadTeams()
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync("api/team");

            if (!response.IsSuccessStatusCode)
                return new List<TeamViewModel>();

            var teams = await response.Content.ReadFromJsonAsync<List<TeamViewModel>>();
            return teams ?? new List<TeamViewModel>();
        }
    }
}