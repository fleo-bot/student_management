using System.ComponentModel.DataAnnotations;

namespace Activity_5.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Course { get; set; }

        [Required]
        public string? Year { get; set; }

        [Required]
        [Range(0, 100)]
        public double GPA { get; set; }
    }
}