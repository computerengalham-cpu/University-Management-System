using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Management_System.Models
{
    public class Instructor
    {
        [Key]
        public int instructorId { get; set; } //system generated

        [Required]
        [MaxLength(100)]
        public string fullName { get; set; }// user input

        [Required]
        [MaxLength(150)]
        [Index(nameof(email), IsUnique = true)]
        public string email { get; set; }// user input

        [MaxLength(20)]
        public string? officeNumber { get; set; }// user input

        [Required]
        public DateTime hireDate { get; set; }// user input

        [Required]
        public decimal salary { get; set; }// user input

        [Required]
        [MaxLength(50)]
        public string academicTitle { get; set; }// user input

        public virtual Department Department { get; set; }// Navigation property

        public ICollection<Course> Courses { get; set; }// Navigation property
    }
}
