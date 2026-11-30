using OpsPilot.Domain.Common;
using OpsPilot.Domain.Enums;
using OpsPilot.Domain.Exceptions;

namespace OpsPilot.Domain.Entities;

public class Incident : Entity
{
    private Incident()
    {
    }

    public Incident(
        string title,
        string description,
        IncidentSeverity severity,
        DateTimeOffset createdAt)
    {

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("title must not be empty.");
        }

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Severity = severity;
        Status = IncidentStatus.Open;
        CreatedAt = createdAt;
    }

    private readonly List<Investigation> _investigations = [];

    public Guid ApplicationId { get; private set; }

    public List<string> ResourceIds { get; private set; } = new List<string>(); 

    public string? ExternalId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public IncidentSeverity Severity { get; private set; }

    public IncidentStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    /// <summary>The investigations run for this incident (one incident can have many).</summary>
    public IReadOnlyCollection<Investigation> Investigations => _investigations.AsReadOnly();

    public Investigation StartInvestigation(DateTime startedAt)
    {
        var investigation = new Investigation(Id, startedAt);
        _investigations.Add(investigation);
        return investigation;
    }

    // Allowed lifecycle (strictly linear, no skipping, no going back):
    // Open -> Investigating -> AwaitingApproval -> Mitigated -> Verified -> Resolved -> Closed
    // Status has a private setter, so these methods are the ONLY way to change it.
    // Steps that need a human decision take the person's identity; the agent must not call them.

    /// <summary>Open -> Investigating. Requires an investigation to have been started.</summary>
    public void BeginInvestigation()
    {
        EnsureStatus(IncidentStatus.Open);

        if (_investigations.Count == 0)
        {
            throw new DomainException("Cannot begin investigating before an investigation has been started.");
        }

        Status = IncidentStatus.Investigating;
    }

    public void RequestApproval()
    {
        EnsureStatus(IncidentStatus.Investigating);

        if (!_investigations.Any(i => i.Status == InvestigationStatus.Completed))
        {
            throw new DomainException("Cannot request approval without a completed investigation.");
        }

        Status = IncidentStatus.AwaitingApproval;
    }

    public void MarkMitigated(string approvedBy)
    {
        EnsureStatus(IncidentStatus.AwaitingApproval);
        EnsureHuman(approvedBy, nameof(approvedBy));
        Status = IncidentStatus.Mitigated;
    }

    public void MarkVerified(string verifiedBy)
    {
        EnsureStatus(IncidentStatus.Mitigated);
        EnsureHuman(verifiedBy, nameof(verifiedBy));
        Status = IncidentStatus.Verified;
    }

    public void Resolve(DateTimeOffset resolvedAt)
    {
        EnsureStatus(IncidentStatus.Verified);
        Status = IncidentStatus.Resolved;
        ResolvedAt = resolvedAt;
    }

    public void Close(string closedBy)
    {
        EnsureStatus(IncidentStatus.Resolved);
        EnsureHuman(closedBy, nameof(closedBy));
        Status = IncidentStatus.Closed;
    }

    private void EnsureStatus(IncidentStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException(
                $"Expected incident status {expected}, but current status is {Status}.");
        }
    }

    private static void EnsureHuman(string actor, string paramName)
    {
        if (string.IsNullOrWhiteSpace(actor))
        {
            throw new DomainException($"{paramName} must not be empty; this step requires a human.");
        }
    }
}
