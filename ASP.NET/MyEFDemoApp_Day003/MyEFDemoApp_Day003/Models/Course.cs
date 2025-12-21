using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace MyEFDemoApp_Day003.Models
{
    public class Course
    {
        [Key] // Explicitly sets this as the Primary Key
        public int CourseId { get; set; }

        [Required] // Makes the property non-nullable in the database
        [StringLength(200)] // Sets the max string length (e.g., nvarchar(200))

        public string? Title { get; set; }

        [Required]
        public string? CourseName { get; set; }

        // Explicitly defines the foreign key relationship
        [ForeignKey("Blog")]
        public int StudentId { get; set; }

        public Student Student { get; set; }

    }
}

