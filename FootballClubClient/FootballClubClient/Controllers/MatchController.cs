using FootballClubClient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FootballClubClient.Controllers
{
    public class MatchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MatchController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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

        // GET: Match
        /*public async Task<IActionResult> Index(DateTime? date, string? stadium)
        {
            var client = GetClientWithToken();
            string query = "api/match/search";

            if (date.HasValue || !string.IsNullOrEmpty(stadium))
            {
                var dateParam = date.HasValue ? $"date={date:yyyy-MM-dd}" : "";
                var stadiumParam = !string.IsNullOrEmpty(stadium) ? $"stadium={stadium}" : "";

                query += "?" + string.Join("&", new[] { dateParam, stadiumParam }.Where(p => !string.IsNullOrEmpty(p)));
            }

            var response = await client.GetAsync(query);

            if (!response.IsSuccessStatusCode)
                return Content($"Грешка при извличане на мачове: {response.StatusCode}");

            var result = await response.Content.ReadFromJsonAsync<SearchResult<MatchViewModel>>();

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
            return View(result?.Data ?? new List<MatchViewModel>());
        }*/
        public async Task<IActionResult> Index(string? stadium, int? homeGoals, int page = 1)
        {
            var client = GetClientWithToken();
            string query = $"api/match/search?sortBy=date&ascending=true&page={page}&pageSize=5";

            if (!string.IsNullOrEmpty(stadium))
                query += $"&stadium={Uri.EscapeDataString(stadium)}";

            if (homeGoals.HasValue)
                query += $"&homeGoals={homeGoals.Value}";

            var response = await client.GetAsync(query);

            if (!response.IsSuccessStatusCode)
                return Content($"Грешка при извличане на мачове: {response.StatusCode}");

            var result = await response.Content.ReadFromJsonAsync<SearchResult<MatchViewModel>>();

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

            ViewBag.Page = page;
            ViewBag.TotalPages = result?.TotalPages;

            return View(result?.Data ?? new List<MatchViewModel>());
        }


        // GET: Match/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/match/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var match = await response.Content.ReadFromJsonAsync<MatchViewModel>();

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

            return View(match);
        }

        // GET: Match/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Teams = await LoadTeams();
            return View();
        }

        // POST: Match/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMatchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teams = await LoadTeams();
                return View(model);
            }

            var client = GetClientWithToken();
            var response = await client.PostAsJsonAsync("api/match", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Грешка при създаване на мача.");
            ViewBag.Teams = await LoadTeams();
            return View(model);
        }

        // GET: Match/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/match/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var match = await response.Content.ReadFromJsonAsync<MatchViewModel>();

            var updateModel = new UpdateMatchViewModel
            {
                Id = match.Id,
                HomeTeamId = match.HomeTeamId,
                AwayTeamId = match.AwayTeamId,
                Date = DateOnly.FromDateTime(match.Date),
                Stadium = match.Stadium,
                HomeGoals = match.HomeGoals,
                AwayGoals = match.AwayGoals
            };

            ViewBag.Teams = await LoadTeams();
            return View(updateModel);
        }

        // POST: Match/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMatchViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Teams = await LoadTeams();
                return View(model);
            }

            var client = GetClientWithToken();
            var response = await client.PutAsJsonAsync($"api/match/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Грешка при редакция на мача.");
            ViewBag.Teams = await LoadTeams();
            return View(model);
        }

        // GET: Match/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClientWithToken();
            var response = await client.GetAsync($"api/match/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var match = await response.Content.ReadFromJsonAsync<MatchViewModel>();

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
            return View(match);
        }

        // POST: Match/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClientWithToken();
            var response = await client.DeleteAsync($"api/match/{id}");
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