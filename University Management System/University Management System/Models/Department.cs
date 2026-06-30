using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Management_System.Models
{
    public class Department
    {
        [Key]
        public int departmentId { get; set; } //system generated

        [Required]
        [MaxLength(100)]
        [Index(nameof(departmentName), IsUnique = true)]
        public string departmentName { get; set; }// user input

        [MaxLength(50)]
        public string? building { get; set; }// user input

        [Required]
        public decimal budget { get; set; }// user input

        [ForeignKey("Instructor")]//Foreign Key
        public int? headInstructorId { get; set; }//Foreign Key

        public virtual Instructor headInstructor { get; set; }// Navigation property

        public ICollection<Course> Courses { get; set; }// Navigation property
    }
}
