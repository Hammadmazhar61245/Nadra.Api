using System;
using System.ComponentModel.DataAnnotations;

namespace Nadra.Api.DTOs
{
    public class UpdateRequestCreateDto
    {
        [Required]
        public int CitizenId { get; set; }
        [Required]
        public int RequestedByDepartmentId { get; set; }
        [Required, MaxLength(100)]
        public string RequestedField { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? NewValue { get; set; }
    }

    public class UpdateRequestDto
    {
        public int RequestId { get; set; }
        public int CitizenId { get; set; }
        public int RequestedByDepartmentId { get; set; }
        public string RequestedField { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
    }
}
