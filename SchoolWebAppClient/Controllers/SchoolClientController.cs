using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Text.Json;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl = "https://localhost:7086/api/SchoolsRepo";

        public SchoolClientController(HttpClient client)
        {
            _client = client;
        }

        // GET: SchoolClient/GetAllSchools
        public async Task<IActionResult> GetAllSchools()
        {
            try
            {
                HttpResponseMessage response = await _client
                    .GetAsync($"{_baseUrl}/get-all-schools");

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    List<SchoolClient> schools =
     JsonSerializer.Deserialize<List<SchoolClient>>(jsonResponse,
     new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
     ?? new List<SchoolClient>();
                    return View("Index", schools);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur : {ex.Message}");
            }

            return View("Index", new List<SchoolClient>());
        }

        // GET: SchoolClient/GetSchoolById/5
        public async Task<IActionResult> GetSchoolById(int id)
        {
            try
            {
                HttpResponseMessage response = await _client
                    .GetAsync($"{_baseUrl}/get-school-by-id/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    SchoolClient? school =
    JsonSerializer.Deserialize<SchoolClient>(jsonResponse,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (school == null)
                        return NotFound();

                    return View("Details", school);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur : {ex.Message}");
            }

            return NotFound();
        }

        // GET: SchoolClient/GetSchoolByName
        public async Task<IActionResult> GetSchoolByName(string name)
        {
            try
            {
                HttpResponseMessage response = await _client
                    .GetAsync($"{_baseUrl}/search-by-name?name={name}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    List<SchoolClient> schools = JsonSerializer.Deserialize<List<SchoolClient>>(
    jsonResponse,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                    return View("Index", schools);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur : {ex.Message}");
            }

            return View("Index", new List<SchoolClient>());
        }

        // GET: SchoolClient/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SchoolClient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SchoolClient school)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var json = JsonSerializer.Serialize(school);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await _client
                        .PostAsync($"{_baseUrl}/create-school", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("GetAllSchools");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erreur : {ex.Message}");
                }
            }

            return View(school);
        }

        // GET: SchoolClient/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"{_baseUrl}/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                SchoolClient school = JsonSerializer.Deserialize<SchoolClient>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

                return View(school);
            }

            return NotFound();
        }

        // POST: SchoolClient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SchoolClient school)
        {
            if (id != school.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var json = JsonSerializer.Serialize(school);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await _client
                        .PutAsync($"{_baseUrl}/edit-school/{id}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("GetAllSchools");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erreur : {ex.Message}");
                }
            }

            return View(school);
        }



        
        // POST: SchoolClient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                HttpResponseMessage response = await _client
                    .GetAsync($"{_baseUrl}/get-school-by-id/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    SchoolClient? school =
                        JsonSerializer.Deserialize<SchoolClient>(
                            jsonResponse,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (school == null)
                        return NotFound();

                    return View(school);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur : {ex.Message}");
            }

            return NotFound();
        } } }