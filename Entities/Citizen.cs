using System;
using System.ComponentModel.DataAnnotations;

namespace Nadra.Api.Entities
{
    public class Citizen
    {
        [Key]
        public int CitizenId { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(13)]
        public string CNIC { get; set; } = string.Empty; // Immutable

        [Required, MaxLength(150)]
        public string FatherName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, MaxLength(20)]
        public string Gender { get; set; } = string.Empty; // Male/Female/Other

        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string MaritalStatus { get; set; } = "Single"; // Single/Married

        [Required, MaxLength(50)]
        public string Nationality { get; set; } = "Pakistani";

        public bool IsAlive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
