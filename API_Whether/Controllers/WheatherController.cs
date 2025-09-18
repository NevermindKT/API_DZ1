using API_Whether.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace API_Whether.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public WeatherController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private readonly string _apiKey = "API";
        private static readonly List<City> Cities = new()
        {
            new City { Id = 1, CityName = "Mykolaiv", lat = 5, lon = 15 },
            new City { Id = 2, CityName = "Kyiv", lat = 5, lon = 15 }
        };

        [HttpGet]
        public async Task<IActionResult> GetWeather(string? searchCity)
        {
            var city = Cities.FirstOrDefault(c =>
                    c.CityName.Equals(searchCity, StringComparison.OrdinalIgnoreCase));

            if (city == null)
                return NotFound("Такого города нет.");

            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={city.lat}&lon={city.lon}&appid={_apiKey}";

            var responce = await _httpClient.GetAsync(url);

            if (!responce.IsSuccessStatusCode)
                return StatusCode((int)responce.StatusCode, "Ошибка запроса погоды.");

            var json = await responce.Content.ReadAsStringAsync();

            return Content(json);
        }
    }
}
