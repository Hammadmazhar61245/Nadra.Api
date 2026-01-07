using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nadra.Api.Data;
using Nadra.Api.DTOs;
using Nadra.Api.Entities;
using Nadra.Api.Utils;

namespace Nadra.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "DepartmentOfficer")] 
    public class DepartmentController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public DepartmentController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Verify citizen by CNIC (limited fields)
        [HttpGet("verify/{cnic}")]
        public async Task<ActionResult<object>> VerifyByCnic(string cnic)
        {
            if (!CnicValidator.IsValid(cnic))
                return BadRequest("Invalid CNIC format (13 digits)");

            var citizen = await _db.Citizens.AsNoTracking().FirstOrDefaultAsync(c => c.CNIC == cnic);
            if (citizen == null) return NotFound();

            return Ok(new
            {
                citizen.FullName,
                citizen.CNIC,
                citizen.FatherName,
                citizen.DateOfBirth,
                citizen.Gender,
                citizen.IsAlive
            });
        }

        // Register new citizen (Union Councils only)
        [HttpPost("register")]
        public async Task<IActionResult> RegisterCitizen([FromQuery] int departmentId, [FromBody] CitizenCreateDto dto)
        {
            var dept = await _db.Departments.FindAsync(departmentId);
            if (dept == null || !dept.IsActive) return BadRequest("Invalid department");
            if (!dept.DepartmentName.Equals("Union Council", StringComparison.OrdinalIgnoreCase))
                return Forbid("Only Union Councils may register citizens");

            if (!CnicValidator.IsValid(dto.CNIC))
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
            return CreatedAtAction(null, new { id = entity.CitizenId }, new { entity.CitizenId, entity.CNIC });
        }

        // Submit update request
        [HttpPost("update-requests")]
        public async Task<IActionResult> SubmitUpdateRequest([FromBody] UpdateRequestCreateDto dto)
        {
            var citizen = await _db.Citizens.FindAsync(dto.CitizenId);
            if (citizen == null) return NotFound("Citizen not found");

            var dept = await _db.Departments.FindAsync(dto.RequestedByDepartmentId);
            if (dept == null || !dept.IsActive) return BadRequest("Invalid department");

            if (dto.RequestedField == nameof(Citizen.CNIC))
                return BadRequest("CNIC cannot be updated");

            if (dto.RequestedField == nameof(Citizen.DateOfBirth) && string.IsNullOrWhiteSpace(dto.NewValue))
                return BadRequest("New value required for DateOfBirth");

            var req = new CitizenUpdateRequest
            {
                CitizenId = dto.CitizenId,
                RequestedByDepartmentId = dto.RequestedByDepartmentId,
                RequestedField = dto.RequestedField,
                OldValue = GetOldValue(citizen, dto.RequestedField),
                NewValue = dto.NewValue,
                Status = "Pending",
                RequestedDate = DateTime.UtcNow
            };
            _db.CitizenUpdateRequests.Add(req);
            await _db.SaveChangesAsync();
            return Created($"api/department/update-requests/{req.RequestId}", new { req.RequestId });
        }

        // Track requests by department
        [HttpGet("update-requests/mine")]
        public async Task<ActionResult<IEnumerable<DTOs.UpdateRequestDto>>> MyRequests([FromQuery] int departmentId)
        {
            var list = await _db.CitizenUpdateRequests
                .Where(r => r.RequestedByDepartmentId == departmentId)
                .OrderByDescending(r => r.RequestedDate)
                .ToListAsync();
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

        private static string? GetOldValue(Citizen c, string field)
        {
            return field switch
            {
                nameof(Citizen.FullName) => c.FullName,
                nameof(Citizen.FatherName) => c.FatherName,
                nameof(Citizen.Gender) => c.Gender,
                nameof(Citizen.Address) => c.Address,
                nameof(Citizen.MaritalStatus) => c.MaritalStatus,
                nameof(Citizen.Nationality) => c.Nationality,
                nameof(Citizen.IsAlive) => c.IsAlive.ToString(),
                nameof(Citizen.DateOfBirth) => c.DateOfBirth.ToString("yyyy-MM-dd"),
                nameof(Citizen.CNIC) => c.CNIC,
                _ => null
            };
        }
    }
}
