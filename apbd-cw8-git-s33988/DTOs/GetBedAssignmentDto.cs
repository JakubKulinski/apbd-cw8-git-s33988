namespace apbd_cw8_git_s33988.DTOs;

public class GetBedAssignmentDto
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public GetBedDto Bed { get; set; } = new GetBedDto();
}