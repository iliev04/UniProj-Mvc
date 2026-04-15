using FootballClubClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace FootballClubClient.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        // Показва формата за регистрация
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Обработва изпратената форма за регистрация
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PostAsJsonAsync("api/auth/register", model);

            if (response.IsSuccessStatusCode)
            {
                // Успешна регистрация – пренасочване към логин
                return RedirectToAction("Login");
            }

            var errorMessage = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Регистрацията се провали: {errorMessage}");
            return View(model);
        }

        // Показва формата за логин
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Обработва изпратената форма за логин
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                HttpContext.Session.SetString("token", result.token);
                HttpContext.Session.SetString("username", model.Username);

                if (!string.IsNullOrEmpty(result.username))
                    HttpContext.Session.SetString("username", result.username);
                else
                    HttpContext.Session.SetString("username", model.Username);

                return RedirectToAction("Index", "Team");
            }

            ModelState.AddModelError(string.Empty, "Невалидни данни за вход.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("token");
            HttpContext.Session.Remove("username");

            return RedirectToAction("Index", "Home");
        }
        private class LoginResponse
        {
            public string token { get; set; }
            public string username { get; set; }

        }
    }
}