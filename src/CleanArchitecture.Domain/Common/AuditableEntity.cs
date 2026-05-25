namespace CleanArchitecture.Domain.Common;

/// <summary>
/// Base class for all domain entities.
/// Automatically tracks creation and modification timestamps.
/// </summary>
public abstract class AuditableEntity
{
    /// <summary>
    /// UTC timestamp when the entity was created.
    /// Automatically set by AuditInterceptor.
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was last updated.
    /// Automatically updated by AuditInterceptor.
    /// </summary>
    public DateTime UpdatedOn { get; set; }
}
