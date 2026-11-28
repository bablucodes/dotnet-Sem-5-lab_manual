namespace PlacementDashboard.Models;

public sealed class StudentPlacement
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public decimal CGPA { get; set; }
    public string? CompanyName { get; set; }
    public string? JobRole { get; set; }
    public decimal? PackageLPA { get; set; }
    public string PlacementStatus { get; set; } = "Not Placed";
}
