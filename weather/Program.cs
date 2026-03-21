using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;

namespace TheWeatherApp
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.WriteLine("hey man welcome to the weather app!");
            Console.WriteLine("what's ur zip code?");

            string zipcode = Console.ReadLine();

            Console.WriteLine("thanks, I will get the weather to you in just a sec.");

            string url = $"https://geocoding-api.open-meteo.com/v1/search?name={zipcode}&count=1";

            HttpResponseMessage response = await client.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(json);
            var location = doc.RootElement.GetProperty("results")[0];
            double lat = location.GetProperty("latitude").GetDouble();
            double lon = location.GetProperty("longitude").GetDouble();

            string weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true&temperature_unit=fahrenheit";

            HttpResponseMessage weatherResponse = await client.GetAsync(weatherUrl);
            string weatherJson = await weatherResponse.Content.ReadAsStringAsync();

            using JsonDocument weatherDoc = JsonDocument.Parse(weatherJson);
            double temp = weatherDoc.RootElement.GetProperty("current_weather").GetProperty("temperature").GetDouble();
            Console.WriteLine($"The temperature is {temp}°F");
        }
    }
}