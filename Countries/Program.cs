using Countries;

var httpClient = new HttpClient();
var service = new CountriesService(httpClient);

await service.GenerateCountryDataFiles("./Countries/txt");