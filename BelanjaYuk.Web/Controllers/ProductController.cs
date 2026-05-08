using BelanjaYuk.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Net.Http.Json;

namespace BelanjaYuk.Web.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            List<Product>? products = new();
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://localhost:7162/api/products";

            var response = await client.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();
                products = await JsonSerializer.DeserializeAsync<List<Product>>(responseStream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return View(products);
        }

        public IActionResult AddProduct()
        {
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();

                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(idUser))
                {
                    ModelState.AddModelError(string.Empty, "Sesi tidak valid, silakan login ulang.");
                    return View("Create", model);
                }

                var getSellerApiUrl = $"https://localhost:7162/api/sellers/user/{idUser}";
                string idUserSeller = string.Empty;

                var sellerResponse = await client.GetAsync(getSellerApiUrl);
                if (sellerResponse.IsSuccessStatusCode)
                {
                    var seller = await sellerResponse.Content.ReadFromJsonAsync<Seller>();
                    if (seller != null)
                    {
                        idUserSeller = seller.IdUserSeller;
                    }
                }

                if (string.IsNullOrEmpty(idUserSeller))
                {
                    ModelState.AddModelError(string.Empty, "Gagal menemukan data seller Anda. Pastikan Anda sudah mendaftar sebagai seller.");
                    return View("Create", model);
                }

                var newProductData = new
                {
                    IdUserSeller = idUserSeller,
                    model.ProductName,
                    model.ProductDesc,
                    model.Price,
                    model.Discount,
                    model.IdCategory,
                    model.Stock,
                    model.IsActive
                };

                var postProductApiUrl = "https://localhost:7162/api/products";
                var response = await client.PostAsJsonAsync(postProductApiUrl, newProductData);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Gagal menyimpan produk. API Response: {errorContent}");
                }
            }

            return View("Create", model);
        }
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = $"https://localhost:7162/api/products/{id}";

            var response = await client.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductViewModel>();
                if (product == null) return NotFound();
                return View(product);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ProductViewModel model)
        {
            if (id != model.IdProduct)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = $"https://localhost:7162/api/products/{id}";

                var productToUpdate = new Product
                {
                    IdProduct = model.IdProduct,
                    IdUserSeller = model.IdUserSeller,
                    ProductName = model.ProductName,
                    ProductDesc = model.ProductDesc,
                    Price = model.Price,
                    Discount = model.Discount,
                    IdCategory = model.IdCategory,
                    Stock = model.Stock,
                    IsActive = model.IsActive
                };

                var response = await client.PutAsJsonAsync(apiUrl, productToUpdate);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Gagal menyimpan perubahan.");
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = $"https://localhost:7162/api/products/{id}";

            var response = await client.DeleteAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Gagal menghapus produk.";
                return RedirectToAction(nameof(Index));
            }
        }

    }
}