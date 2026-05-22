namespace apbd_cw8_git_s33988.DTOs;

public class GetRoomDto
{
    public string Id { get; set; } = string.Empty;
    public bool HasTv { get; set; }
    public GetWardDto Ward { get; set; } = new GetWardDto();
}