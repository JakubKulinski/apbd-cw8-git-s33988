using apbd_cw8_git_s33988.Data;
using apbd_cw8_git_s33988.DTOs;
using apbd_cw8_git_s33988.Exceptions;
using apbd_cw8_git_s33988.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s33988.Services;

public class DbService : IDbService
{
    private readonly DbFirstContext _context;
    public  DbService(DbFirstContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetPatientDto>> GetPatientsAsync(string? search)
    {
        return await _context.Patients
            .Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%"))
            .Select(p => new GetPatientDto()
            {
                Pesel = p.Pesel,
                FirstName =  p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex,
                Admissions =  p.Admissions.Select(a => new GetAdmissionDto
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate =  a.DischargeDate,
                    Ward = new GetWardDto
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }),
                BedAssignments = p.BedAssignments.Select(ba => new GetBedAssignmentDto
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = new GetBedDto
                    {
                        Id = ba.Bed.Id,
                        BedType = new GetBedTypeDto
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new GetRoomDto()
                        {
                            Id = ba.Bed.Room.Id,
                            HasTv =  ba.Bed.Room.HasTv,
                            Ward = new GetWardDto
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                })
            })
            .ToListAsync();
    }

    public async Task<GetBedAssignmentWithPeselDto> CreateBedAssignmentAsync(CreateBedAssignmentDto dto, string pesel)
    {
        if (dto.To != null && dto.To <= dto.From)
        {
            throw new BadRequestException("From date must be earlier than To date");
        }
        var patientExists = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            throw new NotFoundException($"Patient with pesel {pesel} not found");
        }
        var wardExists = await _context.Wards.AnyAsync(w => w.Name == dto.Ward);
        if (!wardExists)
        {
            throw new NotFoundException($"Ward {dto.Ward} not found");
        }
        var bedTypeExists = await _context.BedTypes.AnyAsync(bt => bt.Name == dto.BedType);
        if (!bedTypeExists)
        {
            throw new NotFoundException($"BedType {dto.BedType} not found");
        }
        
        var requestedTo = dto.To ?? DateTime.MaxValue;
        var availableBed = await _context.Beds
            .Where(b =>
                b.BedType.Name == dto.BedType &&
                b.Room.Ward.Name == dto.Ward &&
                !b.BedAssignments.Any(ba =>
                    ba.From < requestedTo &&
                    (ba.To == null || ba.To > dto.From)))
            .OrderBy(b => b.Id)
            .FirstOrDefaultAsync();
        if (availableBed == null)
        {
            throw new NotFoundException($"No available bed found for the specified criteria and time range");
        }

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId =  availableBed.Id,
            From = dto.From,
            To = dto.To,
        };
        
        _context.BedAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return new GetBedAssignmentWithPeselDto
        {
            Id = assignment.Id,
            PatientPesel = assignment.PatientPesel,
            BedId = assignment.BedId,
            From = assignment.From,
            To = assignment.To
        };

    }
}