using PlacementDashboard.Models;

namespace PlacementDashboard.Data;

public sealed class StudentDataAccess
{
    public IReadOnlyList<StudentPlacement> GetAllStudents()
    {
        return
        [
            new StudentPlacement { StudentId = 1, StudentName = "Aarav Sharma", Branch = "CSE", CGPA = 8.50m, CompanyName = "TCS", JobRole = "Software Developer", PackageLPA = 4.50m, PlacementStatus = "Placed" },
            new StudentPlacement { StudentId = 2, StudentName = "Priya Singh", Branch = "IT", CGPA = 9.10m, CompanyName = "Infosys", JobRole = "System Engineer", PackageLPA = 5.00m, PlacementStatus = "Placed" },
            new StudentPlacement { StudentId = 3, StudentName = "Bablu Kumar", Branch = "CSE", CGPA = 8.72m, CompanyName = "Accenture", JobRole = "Associate Engineer", PackageLPA = 6.25m, PlacementStatus = "Placed" },
            new StudentPlacement { StudentId = 4, StudentName = "Meera Patel", Branch = "CSE", CGPA = 7.95m, CompanyName = "TCS", JobRole = "Graduate Trainee", PackageLPA = 4.00m, PlacementStatus = "Placed" },
            new StudentPlacement { StudentId = 5, StudentName = "Dhruv Shah", Branch = "EC", CGPA = 8.15m, PlacementStatus = "Not Placed" },
            new StudentPlacement { StudentId = 6, StudentName = "Riya Mehta", Branch = "IT", CGPA = 7.80m, PlacementStatus = "Not Placed" }
        ];
    }
}
