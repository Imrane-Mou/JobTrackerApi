namespace JobTrackerApi.Models;

// Submitted -> UnderReview -> InterviewScheduled -> InterviewDone -> OfferReceived
// Rejected can happen from any non-terminal status.
public enum AppStatus
{
    Submitted = 0,
    UnderReview = 1,
    InterviewScheduled = 2,
    InterviewDone = 3,
    OfferReceived = 4,
    Rejected = 5
}

public static class AppStatusExtensions
{
    public static bool IsTerminal(this AppStatus status) =>
        status is AppStatus.OfferReceived or AppStatus.Rejected;
}
