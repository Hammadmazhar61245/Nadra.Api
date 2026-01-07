using System;
using System.ComponentModel.DataAnnotations;

namespace Nadra.Api.DTOs
{
    public class CitizenDto
    {
        public int CitizenId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public bool IsAlive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CitizenCreateDto
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;
        [Required, MaxLength(13), MinLength(13)]
        public string CNIC { get; set; } = string.Empty;
        [Required, MaxLength(150)]
        public string FatherName { get; set; } = string.Empty;
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required, MaxLength(20)]
        public string Gender { get; set; } = string.Empty;
        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public string MaritalStatus { get; set; } = "Single";
        [Required, MaxLength(50)]
        public string Nationality { get; set; } = "Pakistani";
    }

    public class CitizenUpdateDto
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;
        [Required, MaxLength(150)]
        public string FatherName { get; set; } = string.Empty;
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required, MaxLength(20)]
        public string Gender { get; set; } = string.Empty;
        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public string MaritalStatus { get; set; } = "Single";
        [Required, MaxLength(50)]
        public string Nationality { get; set; } = "Pakistani";
        public bool IsAlive { get; set; } = true;
    }
}
