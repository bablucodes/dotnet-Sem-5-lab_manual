using System.ComponentModel.DataAnnotations;

namespace Lab_11.Models;

public class ServiceRequest
{
    public int RequestId { get; set; }

    [Required]
    [Display(Name = "Student Name")]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Service Type")]
    public string ServiceType { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string Priority { get; set; } = "Medium";

    public string Status { get; set; } = "Pending";

    [Display(Name = "Request Date")]
    public DateTime RequestDate { get; set; }
}
