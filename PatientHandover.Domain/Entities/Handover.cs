
using PatientHandover.Domain.Enums;

namespace PatientHandover.Domain.Entities;

public class Handover
{
    public Guid Id { get; private set; }

    public string PatientId { get; private set; } = string.Empty;

    public string SourceHospital { get; private set; } = string.Empty;

    public string DestinationHospital { get; private set; } = string.Empty;

    public HandoverStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Private constructor for Entity Framework Core
    private Handover() { }

    // Constructor for creating a new handover
    public Handover(
        string patientId,
        string sourceHospital,
        string destinationHospital)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        SourceHospital = sourceHospital;
        DestinationHospital = destinationHospital;
        Status = HandoverStatus.Initiated;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
