namespace ERP.Application.DTOs.HR;

public class TrainingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Hours { get; set; }
    public decimal Cost { get; set; }
    public string Status { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
}
