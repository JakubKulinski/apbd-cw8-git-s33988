namespace apbd_cw8_git_s33988.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public bool Sex { get; set; }
    public IEnumerable<GetAdmissionDto> Admissions { get; set; } = [];
    public IEnumerable<GetBedAssignmentDto> BedAssignments { get; set; } = [];
}