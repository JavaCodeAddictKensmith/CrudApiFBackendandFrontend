using CrudWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace CrudWeb.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "https://localhost:7239/api/task"; // ; // adjust to your API port

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // ✅ Get All Products
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/all");
            if (!response.IsSuccessStatusCode)
                return View(new List<Product>());

            var content = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<ResponseDto<List<Product>>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(responseDto?.Result ?? new List<Product>());
        }

        // ✅ Get Product Details
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<ResponseDto<Product>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(responseDto?.Result);
        }

        // ✅ Create - GET
        public IActionResult Create() => View();

        // ✅ Create - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/create", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(product);
        }

        // ✅ Edit - GET
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<ResponseDto<Product>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(responseDto?.Result);
        }

        // ✅ Edit - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_apiBaseUrl}/update/{product.ProductId}", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(product);
        }

        // ✅ Delete - GET
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<ResponseDto<Product>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(responseDto?.Result);
        }

        // ✅ Delete - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/delete/{id}");
            return RedirectToAction(nameof(Index));
        }
    }

    // ✅ Response Wrapper (same as API ResponseDto)
    public class ResponseDto<T>
    {
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T Result { get; set; }
    }
}
