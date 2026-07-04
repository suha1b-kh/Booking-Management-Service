using BookingManagement.Domain.Common;
using BookingManagement.Domain.Enums;

namespace BookingManagement.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string EntityType { get; private set; } = null!;
    public Guid EntityId { get; private set; }
    public AuditAction Action { get; private set; }
    public string ActorUserId { get; private set; } = null!;
    public string DataSnapshot { get; private set; } = null!;

    private AuditLog() { }

    public AuditLog(string entityType, Guid entityId, AuditAction action, string actorUserId, string dataSnapshot)
    {
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        ActorUserId = actorUserId;
        DataSnapshot = dataSnapshot;
    }
}
