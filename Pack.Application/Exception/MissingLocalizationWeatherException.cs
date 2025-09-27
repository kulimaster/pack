using Pack.Domain.ValueObjects;
using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Application.Exception;

public class MissingLocalizationWeatherException(Localization location)
    : PackException("Could not fetch weather data for the specified location: " + location);