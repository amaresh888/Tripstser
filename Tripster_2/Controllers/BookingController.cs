using Azure;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Policy;
using System.Text;
using Tripster_2.Models;
  
namespace Tripster_2.Controllers
{
    public class BookingController : Controller
    {

        private readonly HttpClient _client;
        public BookingController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CoreApi");
        }

        [HttpGet("Profile")]
        public async Task<IActionResult> Index()
        {
            List<BookViewModel> booklist = new List<BookViewModel>();
            var response = await _client.GetAsync("api/Booking");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                booklist = JsonConvert.DeserializeObject<List<BookViewModel>>(data);
            }
            return View(booklist);
        }
        [HttpGet]
        public IActionResult CreateBooking(int PropertyId,string Title)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }
            var model = new BookViewModel
            {
                PropertyId = PropertyId,
                
                Title = Title,
                     
                UserId = userId.Value,

                Name = HttpContext.Session.GetString("UserName") ?? string.Empty


            };
            return View(model);
        }

   
        [HttpPost]
        public async Task<IActionResult> CreateBooking(BookViewModel model)
         {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            model.UserId = userId.Value;
            
            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, System.Text.Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Booking", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("MyBookings");


            }

            var errorResponse = await response.Content.ReadAsStringAsync();
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"api/Booking/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var book = JsonConvert.DeserializeObject<BookViewModel>(data);
                return View(book);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");

            }
        }
        [HttpPost]

        public async Task<IActionResult> Edit(int id, BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"api/Booking/{id}", content);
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
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var response = await _client.DeleteAsync($"api/Booking/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _client.GetAsync($"api/Booking/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var book = JsonConvert.DeserializeObject<BookViewModel>(data);
                return View(book);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");
            }


        }
        //[HttpGet]
        //public async Task<IActionResult> GetById(int id)
        //{

        //    if (response.IsSuccessStatusCode)
        //    {
        //        string data = await response.Content.ReadAsStringAsync();
        //        var book = JsonConvert.DeserializeObject<BookViewModel>(data);

        //        if (book == null)
        //        {
        //            ViewBag.Error = "No booking found for this ID.";
        //            return View("Error"); // optional error view
        //        }

        //        return View(book); // ✅ Sends to Razor View
        //    }

        //    ViewBag.Error = $"API Error: {response.StatusCode}";
        //    return View("Error"); // safer than redirecting
        //}
        [HttpGet("MyBookings")]
        public async Task<IActionResult> MyBookings()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<BookViewModel> myBookings = new List<BookViewModel>();
            var response = await _client.GetAsync($"api/Booking/user/{userId}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                myBookings = JsonConvert.DeserializeObject<List<BookViewModel>>(data)
                    ?? new List<BookViewModel>();
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
            }

            return View(myBookings);


    }
        }
}
