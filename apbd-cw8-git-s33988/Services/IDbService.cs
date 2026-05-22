using apbd_cw8_git_s33988.DTOs;

namespace apbd_cw8_git_s33988.Services;

public interface IDbService
{
    Task<IEnumerable<GetPatientDto>> GetPatientsAsync(string? search);

    Task<GetBedAssignmentWithPeselDto> CreateBedAssignmentAsync(CreateBedAssignmentDto dto, string pesel);
}
