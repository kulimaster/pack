using Pack.Domain.Const;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands;

public record CreatePackingListWithItems(
    Guid Id,
    string Name,
    ushort Days,
    Gender Gender,
    LocalizationWriteModel Localization) : ICommand;


public record LocalizationWriteModel(string City, string Country);
