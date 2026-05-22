namespace apbd_cw8_git_s33988.DTOs;

public class GetAdmissionDto
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetWardDto Ward { get; set; } =  new GetWardDto();
}