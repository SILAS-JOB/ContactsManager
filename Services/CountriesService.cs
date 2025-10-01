using Entities;
using Services;
using ServicesContracts.DTO;

namespace Services;

public class CountriesService : ICountriesService
{

    private readonly List<Country> _countries;

    public CountriesService()
    {
        _countries = new List<Country>();
    }
    public CountryResponse AddCountry(CountryAddRequest? countryRequest)
    {

        if (countryRequest == null)
        {
            throw new ArgumentNullException(nameof(countryRequest), "Country add request cannot be null");
        }

        if (CountryAddRequest.CountryName == null)
        {
            throw new ArgumentException(nameof(CountryAddRequest.CountryName));
        }

        Country country = CountryAddRequest.ToCountry();

        country.CountryId = Guid.NewGuid();

        _countries.Add(country);

        return country.ToCountryResponse();

    }
}
