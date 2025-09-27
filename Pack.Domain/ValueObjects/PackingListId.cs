using Pack.Domain.Exceptions;

namespace Pack.Domain.ValueObjects;

public record PackingListId
{
    public Guid Value { get; private set; }
    
    public PackingListId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new EmptyPackingListException();
        }
        
        Value = value;
    }
    
    public static implicit operator Guid(PackingListId id) => id.Value;
    public static implicit operator PackingListId(Guid id) => new PackingListId(id);
}