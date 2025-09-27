using Pack.Application.DTO.External;
using Pack.Application.Services;
using Pack.Domain.ValueObjects;

namespace Pack.Infrastructure.Services;

public class DumbWeatherServices : IWeatherService
{
    public Task<WeatherDto> GetWeatherAsync(Localization location) => Task.FromResult(new WeatherDto(25));
}