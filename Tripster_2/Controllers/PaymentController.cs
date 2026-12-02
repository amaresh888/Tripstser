using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Tripster_2.Models;

namespace Tripster_2.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly HttpClient _client;

        public PaymentsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CoreApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _client.GetAsync("api/Payment");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return View("~/Views/Payment/Index.cshtml", new List<PaymentViewModel>());
            }

            var data = await response.Content.ReadAsStringAsync();
            var payments = JsonConvert.DeserializeObject<List<PaymentViewModel>>(data)
                ?? new List<PaymentViewModel>();
            return View("~/Views/Payment/Index.cshtml", payments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("~/Views/Payment/Create.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Payment/Create.cshtml", model);
            }

            var content = new StringContent(
                JsonConvert.SerializeObject(model),
                Encoding.UTF8,
                "application/json");
            var response = await _client.PostAsync("api/Payment", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var errorResponse = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorResponse}");
            return View("~/Views/Payment/Create.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var payment = await GetPaymentAsync(id);
            return payment == null ? RedirectToAction(nameof(Index)) : View("~/Views/Payment/Edit.cshtml", payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaymentViewModel model)
        {
            if (id != model.PaymentId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Payment/Edit.cshtml", model);
            }

            var content = new StringContent(
                JsonConvert.SerializeObject(model),
                Encoding.UTF8,
                "application/json");
            var response = await _client.PutAsync($"api/Payment/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var errorResponse = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorResponse}");
            return View("~/Views/Payment/Edit.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var payment = await GetPaymentAsync(id);
            return payment == null ? RedirectToAction(nameof(Index)) : View("~/Views/Payment/Details.cshtml", payment);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await GetPaymentAsync(id);
            return payment == null ? RedirectToAction(nameof(Index)) : View("~/Views/Payment/Delete.cshtml", payment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _client.DeleteAsync($"api/Payment/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                var payment = await GetPaymentAsync(id);
                return payment == null
                    ? RedirectToAction(nameof(Index))
                    : View("~/Views/Payment/Delete.cshtml", payment);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<PaymentViewModel?> GetPaymentAsync(int id)
        {
            var response = await _client.GetAsync($"api/Payment/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return null;
            }

            var data = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<PaymentViewModel>(data);
        }
    }
}
