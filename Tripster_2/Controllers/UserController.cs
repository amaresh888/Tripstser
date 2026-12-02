using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Tripster_2.Models;

namespace Tripster_2.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _client;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("CoreApi");
        }

        [HttpGet]
        public async Task<IActionResult> AllUsers()
        {
            List<UserViewModel> userList = new List<UserViewModel>();
            var response = await _client.GetAsync("api/User");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                userList = JsonConvert.DeserializeObject<List<UserViewModel>>(data)
                    ?? new List<UserViewModel>();
            }
            return View(userList);
        }

        async Task<UserViewModel?> GetUserByEmailAsync(string email)
        {
            var response = await _client.GetAsync($"api/User/UserByEmail/{Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var data = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<UserViewModel>(data);
        }
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(int id, UserViewModel user)
        {
            string data = JsonConvert.SerializeObject(user);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("api/User", content);
            string responseContent = await response.Content.ReadAsStringAsync();


            if (response.IsSuccessStatusCode)
            {
                var userId = JsonConvert.DeserializeObject<int>(responseContent);
                var user1 = await GetUserByEmailAsync(user.Email);
                if (user1 != null)
                {
                    HttpContext.Session.SetInt32("UserId", user1.UserId);
                    HttpContext.Session.SetString("UserName", user1.Name);
                }
                else
                {
                    //  _logger.LogWarning("User not found for email: {Email}", user.Email);
                }
                if (user1 == null)
                {
                    ModelState.AddModelError("", "The account was created, but its profile could not be loaded.");
                    return View(user);
                }

                return RedirectToAction("GetId", "User", new { id = user1.UserId });


            }
            else
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API Error: {errorResponse}");
                return View(user);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var response = await _client.GetAsync($"api/User/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<UserViewModel>(data);
                return View(user);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");

            }

        }
        [HttpPost]
        public async Task<IActionResult> EditUser(int id, UserViewModel user)
        {
            
            string data = JsonConvert.SerializeObject(user);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"api/User/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetId");
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return View(user);
            }
        }
        [HttpGet]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var response = await _client.GetAsync($"api/User/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<UserViewModel>(data);
                return View(user);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetId(int id)
        {
            var response = await _client.GetAsync($"api/User/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<UserViewModel>(data);
                return View(user);
            }
            else
            {
                ViewBag.Error = $"API Error: {response.StatusCode}";
                return RedirectToAction("Index");
            }
        }
    }
}


        
    

