using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // base route 
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet]
        [Route("/hotels")]
        public IActionResult GetHotels()
        {
            var hotels = new[]
                {
                new { Id = 1, Name = "Taj Palace", Location = "New Delhi", Rating = 4.8 },
                new { Id = 2, Name = "Grand Hyatt", Location = "Mumbai", Rating = 4.6 },
                new { Id = 4, Name = "Marriott Resort", Location = "Goa", Rating = 4.7 },
                new { Id = 5, Name = "Sprectrum Mall of Noida", Location = "Noida", Rating = 5.7 },
                new { Id = 6, Name = "Karigari", Location = "Noida Sec-50", Rating = 4.7 },
                new { Id = 6, Name = "DLF mall", Location = "Noida Sec-18", Rating = 4.7 },
                new { Id = 6, Name = "GIP mall", Location = "Noida Sec-18", Rating = 4.7 },
                new { Id = 6, Name = "Garden Galleria", Location = "Noida Sec-18", Rating = 4.7 },
                new { Id = 6, Name = "Dasnac 01", Location = "Gurgaon", Rating = 4.7 },
                };

            return Ok(new
            {
                Message = "Hotel List fetched successfully from new image with Managed Identity!",
                Total = hotels.Length,
                Data = hotels
            });
        }
    }
}
