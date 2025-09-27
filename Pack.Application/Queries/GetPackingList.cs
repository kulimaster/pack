using Pack.Application.DTO;
using Pack.Shared.Abstractions.Queries;

namespace Pack.Application.Queries;

public class GetPackingList : IQuery<PackingListDto>
{
    public Guid Id { get; set; }
}