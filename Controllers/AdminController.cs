using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nadra.Api.Data;
using Nadra.Api.DTOs;
using Nadra.Api.Entities;

namespace Nadra.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Citizens CRUD
        [HttpGet("citizens")] // list all
        public async Task<ActionResult<IEnumerable<CitizenDto>>> GetCitizens()
        {
            var citizens = await _db.Citizens.AsNoTracking().ToListAsync();
            return Ok(citizens.Select(Map));
        }

        [HttpGet("citizens/{id:int}")]
        public async Task<ActionResult<CitizenDto>> GetCitizen(int id)
        {
            var c = await _db.Citizens.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(Map(c));
        }

        [HttpPost("citizens")]
        public async Task<ActionResult<CitizenDto>> CreateCitizen([FromBody] CitizenCreateDto dto)
        {
            if (!Utils.CnicValidator.IsValid(dto.CNIC))
                return BadRequest("Invalid CNIC format (13 digits)");

            if (await _db.Citizens.AnyAsync(x => x.CNIC == dto.CNIC))
                return Conflict("CNIC already exists");

            var entity = new Citizen
            {
                FullName = dto.FullName,
                CNIC = dto.CNIC,
                FatherName = dto.FatherName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,
                MaritalStatus = dto.MaritalStatus,
                Nationality = dto.Nationality,
                IsAlive = true,
                CreatedDate = DateTime.UtcNow
            };
            _db.Citizens.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCitizen), new { id = entity.CitizenId }, Map(entity));
        }

        [HttpPut("citizens/{id:int}")]
        public async Task<IActionResult> UpdateCitizen(int id, [FromBody] CitizenUpdateDto dto)
        {
            var entity = await _db.Citizens.FindAsync(id);
            if (entity == null) return NotFound();

            // CNIC is immutable - not present in update DTO
            entity.FullName = dto.FullName;
            entity.FatherName = dto.FatherName;
            entity.DateOfBirth = dto.DateOfBirth;
            entity.Gender = dto.Gender;
            entity.Address = dto.Address;
            entity.MaritalStatus = dto.MaritalStatus;
            entity.Nationality = dto.Nationality;
            entity.IsAlive = dto.IsAlive;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("citizens/{id:int}")]
        public async Task<IActionResult> DeactivateCitizen(int id)
        {
            var entity = await _db.Citizens.FindAsync(id);
            if (entity == null) return NotFound();
            entity.IsAlive = false; // soft deactivate per requirement
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Update Requests management
        [HttpGet("update-requests")]
        public async Task<ActionResult<IEnumerable<DTOs.UpdateRequestDto>>> GetAllUpdateRequests()
        {
            var list = await _db.CitizenUpdateRequests.AsNoTracking().ToListAsync();
            return Ok(list.Select(r => new DTOs.UpdateRequestDto
            {
                RequestId = r.RequestId,
                CitizenId = r.CitizenId,
                RequestedByDepartmentId = r.RequestedByDepartmentId,
                RequestedField = r.RequestedField,
                OldValue = r.OldValue,
                NewValue = r.NewValue,
                Status = r.Status,
                RequestedDate = r.RequestedDate
            }));
        }

        [HttpPost("update-requests/{id:int}/approve")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var req = await _db.CitizenUpdateRequests.FindAsync(id);
            if (req == null) return NotFound();
            if (req.Status != "Pending") return BadRequest("Request already processed");

            var citizen = await _db.Citizens.FindAsync(req.CitizenId);
            if (citizen == null) return NotFound("Citizen not found");

            // Apply approved changes to the citizen record (except CNIC/DateOfBirth sensitive handling)
            switch (req.RequestedField)
            {
                case nameof(Citizen.FullName): citizen.FullName = req.NewValue ?? citizen.FullName; break;
                case nameof(Citizen.FatherName): citizen.FatherName = req.NewValue ?? citizen.FatherName; break;
                case nameof(Citizen.Gender): citizen.Gender = req.NewValue ?? citizen.Gender; break;
                case nameof(Citizen.Address): citizen.Address = req.NewValue ?? citizen.Address; break;
                case nameof(Citizen.MaritalStatus): citizen.MaritalStatus = req.NewValue ?? citizen.MaritalStatus; break;
                case nameof(Citizen.Nationality): citizen.Nationality = req.NewValue ?? citizen.Nationality; break;
                case nameof(Citizen.IsAlive):
                    if (bool.TryParse(req.NewValue, out var alive)) citizen.IsAlive = alive; break;
                case nameof(Citizen.DateOfBirth):
                    if (DateTime.TryParse(req.NewValue, out var dob)) citizen.DateOfBirth = dob; break;
                case nameof(Citizen.CNIC):
                    // CNIC should not be changed; reject if attempted
                    return BadRequest("CNIC cannot be updated");
                default:
                    return BadRequest("Unsupported field");
            }

            req.Status = "Approved";
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("update-requests/{id:int}/reject")]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var req = await _db.CitizenUpdateRequests.FindAsync(id);
            if (req == null) return NotFound();
            if (req.Status != "Pending") return BadRequest("Request already processed");
            req.Status = "Rejected";
            await _db.SaveChangesAsync();
            return NoContent();
        }

        private static CitizenDto Map(Citizen c) => new CitizenDto
        {
            CitizenId = c.CitizenId,
            FullName = c.FullName,
            CNIC = c.CNIC,
            FatherName = c.FatherName,
            DateOfBirth = c.DateOfBirth,
            Gender = c.Gender,
            Address = c.Address,
            MaritalStatus = c.MaritalStatus,
            Nationality = c.Nationality,
            IsAlive = c.IsAlive,
            CreatedDate = c.CreatedDate
        };
    }
}
