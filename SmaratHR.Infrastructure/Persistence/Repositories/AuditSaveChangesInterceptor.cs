using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Interceptors;

public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUser2Service _currentUserService;

    private readonly List<AuditEntry> _auditEntries = new();

    public AuditSaveChangesInterceptor(
        ICurrentUser2Service currentUserService)
    {
        _currentUserService = currentUserService;
    }

    // =========================================================
    // Before Save
    // =========================================================

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;

        if (context is null)
            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);

        _auditEntries.Clear();

        var entries = context.ChangeTracker
            .Entries()
            .Where(entry =>
                entry.Entity is not AuditLog &&
                (
                    entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified ||
                    entry.State == EntityState.Deleted
                ))
            .ToList();

        foreach (var entry in entries)
        {
            _auditEntries.Add(new AuditEntry
            {
                Entry = entry,

                UserId = _currentUserService.UserId,

                IpAddress = _currentUserService.IpAddress,

                UserAgent = _currentUserService.UserAgent,

                EntityName = entry.Metadata.ClrType.Name,

                Action = GetAction(entry),

                OldValues = GetOldValues(entry),

                NewValues = GetNewValues(entry)
            });
        }

        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    // =========================================================
    // After Save
    // =========================================================

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;

        if (context is null || _auditEntries.Count == 0)
        {
            return await base.SavedChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

        var auditLogs = new List<AuditLog>();

        foreach (var auditEntry in _auditEntries)
        {
            var auditLog = new AuditLog
            {
                UserId = auditEntry.UserId,
                IpAddress = auditEntry.IpAddress,
                UserAgent = auditEntry.UserAgent,

                EntityName = auditEntry.EntityName,
                Action = auditEntry.Action,

                EntityId = GetEntityId(auditEntry.Entry),

                OldValues = auditEntry.OldValues,

                NewValues = GetNewValues(auditEntry.Entry),

                CreatedAt = DateTime.UtcNow
            };

            auditLogs.Add(auditLog);
        }

        _auditEntries.Clear();

        // مهم:
        // استخدم الـ DbSet مباشرة وأعمل SaveChanges
        // بدون AuditLog جديد يدخل في الـAudit مرة أخرى
        if (auditLogs.Count > 0)
        {
            context.Set<AuditLog>().AddRange(auditLogs);

            await context.SaveChangesAsync(cancellationToken);
        }

        return await base.SavedChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    // =========================================================
    // Helpers
    // =========================================================

    private static string GetAction(EntityEntry entry)
    {
        return entry.State switch
        {
            EntityState.Added => "Create",

            EntityState.Modified => "Update",

            EntityState.Deleted => "Delete",

            _ => "Unknown"
        };
    }

    private static string? GetEntityId(EntityEntry entry)
    {
        var primaryKey = entry.Metadata.FindPrimaryKey();

        if (primaryKey is null)
            return null;

        var keyProperty = primaryKey.Properties.FirstOrDefault();

        if (keyProperty is null)
            return null;

        return entry.Property(keyProperty.Name)
            .CurrentValue?
            .ToString();
    }

    private static string? GetOldValues(EntityEntry entry)
    {
        if (entry.State == EntityState.Added)
            return null;

        var values = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            if (entry.State == EntityState.Modified &&
                !property.IsModified)
            {
                continue;
            }

            values[property.Metadata.Name] =
                property.OriginalValue;
        }

        return values.Count == 0
            ? null
            : JsonSerializer.Serialize(values);
    }

    private static string? GetNewValues(EntityEntry entry)
    {
        if (entry.State == EntityState.Deleted)
            return null;

        var values = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            if (entry.State == EntityState.Modified &&
                !property.IsModified)
            {
                continue;
            }

            values[property.Metadata.Name] =
                property.CurrentValue;
        }

        return values.Count == 0
            ? null
            : JsonSerializer.Serialize(values);
    }

    // =========================================================
    // Internal Audit Entry
    // =========================================================

    private sealed class AuditEntry
    {
        public EntityEntry Entry { get; set; } = null!;

        public string? UserId { get; set; }

        public string? IpAddress { get; set; }

        public string? UserAgent { get; set; }

        public string EntityName { get; set; } = null!;

        public string Action { get; set; } = null!;

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }
    }
}