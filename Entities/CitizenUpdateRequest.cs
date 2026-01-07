using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nadra.Api.Entities
{
    public class CitizenUpdateRequest
    {
        [Key]
        public int RequestId { get; set; }

        [ForeignKey(nameof(Citizen))]
        public int CitizenId { get; set; }
        public Citizen? Citizen { get; set; }

        [ForeignKey(nameof(Department))]
        public int RequestedByDepartmentId { get; set; }
        public Department? Department { get; set; }

        [Required, MaxLength(100)]
        public string RequestedField { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? OldValue { get; set; }

        [MaxLength(500)]
        public string? NewValue { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending / Approved / Rejected

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
    }
}
