namespace apbd_cw8_git_s33988.DTOs;

public class GetBedDto
{
    public int Id { get; set; }
    public GetBedTypeDto BedType { get; set; } =  new GetBedTypeDto();
    public GetRoomDto Room { get; set; } = new GetRoomDto();
    
}