using FootballClubClient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FootballClubClient.Controllers
{
    public class TeamController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TeamController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpClient GetClientWithToken()
        {
            var client = _httpClientFactory.CreateClient("API");
            var token = _httpContextAccessor.HttpContext?.Session.GetString("token");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        public async Task<IActionResult> Index(string? name, string? country, int page = 1)
        {
            var client = GetClientWithToken();
            string query = $"api/team/search?page={page}&pageSize=5";

            if (!string.IsNullOrEmpty(name))
            {
                query += $"&name={Uri.EscapeDataString(name)}";
            }

            if (!string.IsNullOrEmpty(country))
            {
                query += $"&country={Uri.EscapeDataString(country)}";
            }

            var response = await client.GetAsync(query);

            if (!response.IsSuccessStatusCode)
                return Content($"Грешка при извличане на отборите: {response.StatusCode}");

            var result = await response.Content.ReadFromJsonAsync<SearchResult<TeamViewModel>>();

            ViewBag.TotalPages = result?.TotalPages ?? 1;
            ViewBag.CurrentPage = page;
            ViewBag.NameFilter = name;
            ViewBag.CountryFilter = country;

            return View(result?.Data ?? new List<TeamViewModel>());
        }

        // GET: Team/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/team/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var team = await response.Content.ReadFromJsonAsync<TeamViewModel>();
            return View(team);
        }

        // GET: Team/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Team/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTeamViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = GetClientWithToken();
            var response = await client.PostAsJsonAsync("api/team", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Грешка при създаване на отбора.");
            return View(model);
        }

        // GET: Team/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/team/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var team = await response.Content.ReadFromJsonAsync<TeamViewModel>();
            var updateModel = new UpdateTeamViewModel
            {
                Id = team.Id,
                Name = team.Name,
                AgeGroup = team.AgeGroup,
                CoachName = team.CoachName,
                Country = team.Country,
                Founded = team.Founded,
                Budget = (decimal)team.Budget
            };

            return View(updateModel);
        }

        // POST: Team/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateTeamViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var client = GetClientWithToken();
            var response = await client.PutAsJsonAsync($"api/team/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Неуспешна редакция.");
            return View(model);
        }

        // GET: Team/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/team/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var team = await response.Content.ReadFromJsonAsync<TeamViewModel>();
            return View(team);
        }

        // POST: Team/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClientWithToken();
            var response = await client.DeleteAsync($"api/team/{id}");

            return RedirectToAction(nameof(Index));
        }
    }
    /*public class SearchResult<T>
    {
        public int TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public List<T> Data { get; set; } = new();
    }*/
}