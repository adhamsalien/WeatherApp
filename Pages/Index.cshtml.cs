using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace WeatherApp.Pages
{
    public class IndexModel : PageModel
    {
        public WeatherData? Weather { get; set; }
        public string? City { get; set; }
        public string? Error { get; set; }

        public async Task OnGetAsync(string? city)
        {
            if (!string.IsNullOrEmpty(city))
            {
                City = city;
                var apiKey = "2fd7b38cdca6fce9b415fc873e7c4389";
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

                using var client = new HttpClient();
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    Weather = JsonSerializer.Deserialize<WeatherData>(json, options);
                }
                else
                {
                    Error = $"City '{city}' not found. Please check the name.";
                }
            }
        }
    }

    public class WeatherData
    {
        public MainData? Main { get; set; }
        public List<WeatherInfo>? Weather { get; set; }
        public WindData? Wind { get; set; }
        public string? Name { get; set; }
    }

    public class MainData
    {
        public double Temp { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
    }

    public class WeatherInfo
    {
        public string? Description { get; set; }
        public string? Main { get; set; }
        public string? Icon { get; set; }
    }

    public class WindData
    {
        public double Speed { get; set; }
    }
}