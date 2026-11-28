namespace PlacementDashboard.Models;

public sealed class PlacementDashboardViewModel
{
    public IReadOnlyList<StudentPlacement> Students { get; init; } = Array.Empty<StudentPlacement>();
    public IReadOnlyList<string> Companies { get; init; } = Array.Empty<string>();
    public string SelectedCompany { get; init; } = string.Empty;
    public int TotalStudents { get; init; }
    public int PlacedStudents { get; init; }
    public int UnplacedStudents { get; init; }
    public double PlacementPercentage { get; init; }
}
