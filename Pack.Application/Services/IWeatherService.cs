using Pack.Application.DTO.External;
using Pack.Domain.ValueObjects;

namespace Pack.Application.Services;

public interface IWeatherService
{
    Task<WeatherDto> GetWeatherAsync(Localization location);
}