using System.Text.Json;
using Countries.Models;

namespace Countries;

public class CountriesService(HttpClient client)
{
    private readonly HttpClient _client = client;
    private readonly string baseUrl = "https://restcountries.com/v3.1";

    public async Task<List<Country>> GetCountries()
    {
        var url = $"{baseUrl}/all?fields=name,region,subregion,latlng,area,population";

        var jsonResponse = await _client.GetStringAsync(url);
        var countries = JsonSerializer.Deserialize<List<Country>>(jsonResponse);

        return countries ?? new List<Country>();
    }

    public async Task GenerateCountryDataFiles(string outputDirectory)
    {
        var countries = await GetCountries();

        Directory.CreateDirectory(outputDirectory);

        foreach (var country in countries)
        {
            var countryName = country.Name.Common.Replace(" ", "_");
            var fileName = Path.Combine(outputDirectory, $"{countryName}.txt");

            var content =
                        $"Region: {country.Region}\n" +
                        $"Subregion: {country.Subregion}\n" +
                        $"Latitude and longitude: {string.Join(", ", country.LatLng)}\n" +
                        $"Area: {country.Area}\n" +
                        $"Population: {country.Population}\n";

            await File.WriteAllTextAsync(fileName, content);
        }
    }
}