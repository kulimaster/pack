using Pack.Application.DTO;

namespace Pack.Application.Services;

public interface IPackingListReadService
{
    Task<IEnumerable<PackingListDto>> SearchAsync(string searchPhrase);
    Task<bool> ExistByNameAsync(string name);
}