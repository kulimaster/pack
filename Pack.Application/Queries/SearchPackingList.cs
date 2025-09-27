using Pack.Application.DTO;
using Pack.Shared.Abstractions.Queries;

namespace Pack.Application.Queries;

public class SearchPackingList : IQuery<IEnumerable<PackingListDto>>
{
    public string? SearchPrase { get; set; }
}