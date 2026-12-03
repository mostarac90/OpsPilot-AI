using OpsPilot.Domain.Common;
using OpsPilot.Domain.Enums;
using OpsPilot.Domain.Exceptions;

namespace OpsPilot.Domain.Entities;

public class Investigation : Entity
{
    private Investigation()
    {
    }

    public Investigation(Guid incidentId, DateTime startedAt)
    {
        if (incidentId == Guid.Empty)
        {
            throw new DomainException("incidentId must not be empty.");
        }

        IncidentId = incidentId;
        StartedAt = startedAt;
        Status = InvestigationStatus.Pending;
    }

    /// <summary>The incident this investigation belongs to.</summary>
    public Guid IncidentId { get; private set; }

    public InvestigationStatus Status { get; private set; }

    public string FailureReason { get; private set; } = string.Empty;

    public DateTime StartedAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public string InvestigationSummary { get; private set; } = string.Empty;


    // Start investigation transitions the status from Pending to InProgress.
    public void StartInvestigation(DateTime startedAt)
    {
        EnsureStatus(InvestigationStatus.Pending);
        StartedAt = startedAt;
        Status = InvestigationStatus.InProgress;
    }

    // Complete investigation transitions the status from InProgress to Completed.
    public void CompleteInvestigation(string summary, DateTime completedAt)
    {

        //Check that summary is not null or empty
        if(string.IsNullOrWhiteSpace(summary))
        {
            throw new DomainException("summary must not be empty.");
        }

        EnsureStatus(InvestigationStatus.InProgress);
        Status = InvestigationStatus.Completed;
        InvestigationSummary = summary;
        CompletedAt = completedAt;
    }

    public void FailInvestigation(string failureReason, DateTime failedAt)
    {
        EnsureStatus(InvestigationStatus.InProgress);
        FailureReason = failureReason;
        CompletedAt = failedAt;

        Status = InvestigationStatus.Failed;
    }

    // Cancel investigation transitions the status from Pending or InProgress to Cancelled.
    public void CancelInvestigation(DateTime cancelledAt)
    {
        if (Status is not (InvestigationStatus.Pending or InvestigationStatus.InProgress))
        {
            throw new DomainException(
                $"Cannot cancel an investigation with status {Status}.");
        }

        Status = InvestigationStatus.Cancelled;
        CompletedAt = cancelledAt;
    }

    // Ensures that the Investigation is in the expected status before allowing a transition to a new status.
    private void EnsureStatus(InvestigationStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException(
                $"Expected status {expected}, but current status is {Status}.");
        }
    }
}
