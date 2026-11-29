namespace Educational_Platform.Core.Dtos.Registrations;

public class StaffSummaryDto
{
    public int PendingRequestsCount { get; set; }
    public int ApprovedStudentsCount { get; set; }
    public int RejectedStudentsCount { get; set; }
    public int SuspendedStudentsCount { get; set; }
    public int TotalGroupsCount { get; set; }
}