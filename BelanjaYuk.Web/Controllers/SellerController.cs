using BelanjaYuk.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Security.Claims;

namespace BelanjaYuk.Web.Controllers
{
    [Authorize]
    public class SellerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SellerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterSellerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = "https://localhost:7162/api/sellers";

                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var registerData = new
                {
                    IdUser = idUser,
                    model.StoreName,
                    SellerDesc = model.SellerDesc,
                    model.Address,
                    model.PhoneNumber
                };

                var response = await client.PostAsJsonAsync(apiUrl, registerData);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Gagal mendaftarkan toko. Respons dari API: {errorContent}");
                    Console.WriteLine($"API Error: {errorContent}");
                }
            }
            return View(model);
        }
    }
}