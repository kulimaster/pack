using Pack.Domain.Entities;
using Pack.Domain.ValueObjects;
using Pack.Shared.Abstractions.Domain;

namespace Pack.Domain.Events;

public record PackingItemAdded(PackingList PackingList, PackingItem PackingItem) : IDomainEvent;