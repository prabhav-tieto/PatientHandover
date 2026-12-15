
namespace PatientHandover.Domain.Enums;

public enum HandoverStatus
{
    Initiated,
    DataRetrievalPending,
    DataRetrieved,
    ValidationPending,
    IssuesFound,
    ReadyForReview,
    Approved,
    TransferPending,
    Transferred,
    Failed,
    Cancelled
}