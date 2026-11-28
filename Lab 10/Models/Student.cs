using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models;

public sealed class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "Bablu Kumar";

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = "bablu.kumar@example.com";

    [Required]
    [StringLength(100)]
    public string Course { get; set; } = "B.Tech CE";
}
