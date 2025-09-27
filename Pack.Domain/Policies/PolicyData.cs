using Pack.Domain.Const;
using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies;

public record PolicyData(TravelDays days, Const.Gender gender, Temperature temperature, Localization localization);