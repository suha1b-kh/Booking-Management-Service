using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;

namespace BookingManagement.Application.DTOs;

public record AuditLogDto(
    Guid Id,
    string EntityType,
    Guid EntityId,
    AuditAction Action,
    string ActorUserId,
    DateTime Timestamp,
    string DataSnapshot)
{
    public static AuditLogDto FromEntity(AuditLog log) => new(
        log.Id,
        log.EntityType,
        log.EntityId,
        log.Action,
        log.ActorUserId,
        log.CreatedAt,
        log.DataSnapshot);
}
