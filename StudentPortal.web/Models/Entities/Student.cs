using System;
using System.ComponentModel.DataAnnotations;

namespace StudentPortal.web.Models.Entities
{
    public class Student
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string School { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        public string Progress { get; set; } = string.Empty;
    }
}
