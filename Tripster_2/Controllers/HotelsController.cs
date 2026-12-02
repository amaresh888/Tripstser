using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Tripster_2.Models; 

namespace Tripster_2.Controllers
{
    public class HotelsController : Controller
    {
        private readonly HttpClient _client;

        public HotelsController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CoreApi");
           
        }
        //[AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            List<HotelViewModel> hotelList = new List<HotelViewModel>();
            var response = await _client.GetAsync("api/Hotel");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                hotelList = JsonConvert.DeserializeObject<List<HotelViewModel>>(data)
                    ?? new List<HotelViewModel>();
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
            }

            return View(hotelList);
        }
        [HttpGet]
     // [Authorize]
        public IActionResult Create()
        {
            // Check session for logged-in user
           
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(HotelViewModel model)
        {
            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Hotel", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var errorResponse = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorResponse}");
             
            return View(model);
        }
        [HttpGet]
       
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"api/Hotel/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var hotel = JsonConvert.DeserializeObject<HotelViewModel>(data);
                return View(hotel);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");

            }
        }
        [HttpPost]

        public async Task<IActionResult> Edit(int id, HotelViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (id != model.PropertyId)
            {
                return BadRequest("The hotel ID in the URL does not match the submitted hotel.");
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"api/Hotel/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return View(model);
            }
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"api/Hotel/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _client.GetAsync($"api/Hotel/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var hotel = JsonConvert.DeserializeObject<HotelViewModel>(data);
                return View(hotel);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");
            }
        }
       
        }
    }


