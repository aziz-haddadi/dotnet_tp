using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
using TP2.Models;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        var context = eventData.Context;
        if (context == null) return result;

        var logs = new List<AuditLog>();

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog)
                continue;

            if (entry.State == EntityState.Added ||
                entry.State == EntityState.Modified ||
                entry.State == EntityState.Deleted)
            {
                var log = new AuditLog
                {
                    TableName = entry.Metadata.GetTableName(),
                    Action = entry.State.ToString(),
                    EntityKey = entry.Properties
                        .First(p => p.Metadata.IsPrimaryKey())
                        .CurrentValue?.ToString()
                };

                if (entry.State == EntityState.Modified)
                {
                    var modifiedValues = entry.Properties
                        .Where(p => p.IsModified)
                        .ToDictionary(
                            p => p.Metadata.Name,
                            p => p.CurrentValue?.ToString()
                        );

                    log.Changes = JsonSerializer.Serialize(modifiedValues);
                }

                logs.Add(log);
            }
        }

        if (logs.Any())
        {
            context.Set<AuditLog>().AddRange(logs);
        }

        return base.SavingChanges(eventData, result);
    }
}
