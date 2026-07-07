namespace SchoolIntegration.Domain.Students;

public class Student
{
    public Guid Id { get; private set; }
    public string SchoolId { get; private set; } = default!;
    public string ExternalId { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public int YearLevel { get; private set; }
    public StudentStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Student() { }

    public static Student Create(
        string schoolId,
        string externalId,
        string firstName,
        string lastName,
        int yearLevel,
        StudentStatus status,
        DateTimeOffset now)
    {
        return new Student
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            ExternalId = externalId,
            FirstName = firstName,
            LastName = lastName,
            YearLevel = yearLevel,
            Status = status,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateFrom(
        string firstName,
        string lastName,
        int yearLevel,
        StudentStatus status,
        DateTimeOffset now)
    {
        FirstName = firstName;
        LastName = lastName;
        YearLevel = yearLevel;
        Status = status;
        UpdatedAt = now;
    }
}
