using ServiceContracts.DTO;


namespace ServicesContracts;

/// <summary>
///
/// <summary>

public interface ICountriesService
{
    /// <summary>
    /// Adds a country object to the list of countries 
    /// <summary>
    CountryResponse AddCountry(CountryRequest? countryRequest);

}
